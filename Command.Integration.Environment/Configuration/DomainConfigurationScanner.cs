// Copyright (c) Yishak T. Lemmi. 
//
// Licensed under the Apache License, Version 2.0 (the "License")
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//

using Command.Integration.Core;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Environment.Configuration
{
    public static class DomainConfigurationScanner
    {
        private static DiscoveredInterceptionCatalog? _cachedCatalog;

        /// <summary>
        /// Scans all loaded domain assemblies once at startup to discover validation rules
        /// and IInterceptionGateway strategies for wrappable service interfaces.
        /// </summary>
        public static DiscoveredInterceptionCatalog ScanAppDomain()
        {
            if (_cachedCatalog is not null)
            {
                return _cachedCatalog;
            }

            var exceptionalConditions = new List<Type>();
            var proxyTypes = new Dictionary<Type, Type>();
            var gatewayStrategies = new List<Type>();
            var validationRules = new Dictionary<Type, Type>();
            var interceptionActions = new List<Type>();
            var loadedNames = new HashSet<string>(

            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name!),
            StringComparer.OrdinalIgnoreCase);

            var queue = new Queue<Assembly>(AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && a.FullName is not null &&
                            !a.FullName.StartsWith("System") && !a.FullName.StartsWith("Microsoft")));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var refName in current.GetReferencedAssemblies())
                {
                    if (refName.Name is null || loadedNames.Contains(refName.Name)) continue;
                    if (refName.Name.StartsWith("System") || refName.Name.StartsWith("Microsoft") ||
                        refName.Name == "netstandard" || refName.Name == "mscorlib") continue;

                    try
                    {
                        var loaded = Assembly.Load(refName);
                        loadedNames.Add(refName.Name);
                        queue.Enqueue(loaded);
                    }
                    catch
                    {
                        // Ignore optional/platform-specific references that cannot be loaded
                    }
                }
            }

            var domainAssemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic &&
                a.FullName is not null &&
                !a.FullName.StartsWith("System") &&
                !a.FullName.StartsWith("Microsoft") &&
                !a.FullName.StartsWith("mscorlib") &&
                !a.FullName.StartsWith("netstandard"));

            foreach (var assembly in domainAssemblies)
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t is not null).ToArray()!;
                }
                foreach (var type in types)
                {
                    if (!type.IsClass || type.IsAbstract) continue;

                    // 1. Discover Proxy implementation of the target type;
                    if(IsProxyType(type, out Type? target))
                    {
                        if (!proxyTypes.ContainsKey(target!))
                        {
                            proxyTypes.Add(target!, type);
                        }
                    }

                    // 2. Discover IInterceptionGateway strategy implementations bound to a target interface
                    if (IsInterceptionStrategy(type))
                    {
                        gatewayStrategies.Add(type);
                    }

                    // 3. Discover Validation Rule implementations bound to a target interface or payload
                    if (IsValidationRuleType(type, out Type? validationTarget))
                    {
                        validationRules.Add(validationTarget!, type);
                    }

                    //  4. Discover IInterceptionAction implementations
                    if (IsInterceptionAction(type))
                    {
                        interceptionActions.Add(type);
                    }

                    // 5. Discover IExceptionalCondition<TException> implementations
                    if (IsExceptionalCondition(type))
                    {
                        exceptionalConditions.Add(type);
                    }
                }
            }

            _cachedCatalog = new DiscoveredInterceptionCatalog(
                exceptionalConditions,
                proxyTypes,
                gatewayStrategies,
                validationRules,
                interceptionActions);

            return _cachedCatalog;
        }

        private static bool IsExceptionalCondition(Type type)
        {
            return !type.Name.StartsWith("ExceptionalCondition")
                && type.IsGenericType 
                && type.IsGenericTypeDefinition
                && type.GetInterfaces().Any(
                    i => i.Name.StartsWith("IExceptionalCondition"));
        }

        private static bool IsInterceptionAction(Type type)
        {
            return type.GetInterfaces()
                .Any(i => i.Equals(typeof(IInterceptionAction)));
        }

        private static bool IsInterceptionStrategy(
            Type type)
        {
            // strategies are sub-classes of InterceptionGatewayStrategyBase
            return type.GetInterfaces()
                .Any(i => i.Equals(typeof(IInterceptionGatewayStrategy)));
        }

        private static bool IsValidationRuleType(Type type, out Type? validationTarget)
        {
            // Implements the generic validation rule interface IValidationRule<TTarget>
            var moduleValidationRule = type.GetInterfaces().FirstOrDefault(i => i.IsGenericType 
                    && i.GetGenericTypeDefinition().Equals(
                        typeof(IModuleValidationRule<>)));
            validationTarget = moduleValidationRule?.GenericTypeArguments[0];            
            return validationTarget != null;
        }

        private static bool IsProxyType(Type type, out Type? targetType)
        {
            bool isProxy = false;
            targetType = null;
            if (type.Name.StripMarkers().EndsWith("EnvelopeProxy")
                && type.GetInterfaces().Any(
                i => i.Name.Equals("IModule") || i.Name.Equals("IOperationHandler")))
            {
                var targetAndDepth = type.GetInterfaces()
                    .Where(i => i.GetInterfaces().Any(
                        iOfI => iOfI.Equals(typeof(IModule))
                        || iOfI.Equals(typeof(IOperationHandler))))
                    .Select(i => (target: i, depth: i.GetInterfaces().Length))
                .OrderByDescending(i => i.depth);

                isProxy = targetAndDepth.Any();
                if (isProxy)
                {
                    targetType = targetAndDepth.First().target;
                }
            }
            return isProxy;            
        }


        public static Func<object, IInterceptionGateway, object> CompileProxyConstructor(
            ConstructorInfo ctor,
            Type targetInterfaceType)
        {
            var targetParam = Expression.Parameter(typeof(object), "target");
            var gatewayParam = Expression.Parameter(typeof(IInterceptionGateway), "gateway");

            var castTarget = Expression.Convert(targetParam, targetInterfaceType);
            var newExpr = Expression.New(ctor, castTarget, gatewayParam);
            var castResult = Expression.Convert(newExpr, typeof(object));

            return Expression.Lambda<Func<object, IInterceptionGateway, object>>(
                castResult,
                targetParam,
                gatewayParam).Compile();
        }

    }
}