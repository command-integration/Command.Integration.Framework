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
using Command.Integration.Environment.Validation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Configuration
{
    public abstract record ValidationConfigurationData(
        Type ModuleType,
        Func<ITarget, Func<MethodInfo, object?[], Exception>> RuleDescriptor);

    public record MethodNameValidationConfigurationData(
        Type ModuleType,
        string MethodName,
        Func<ITarget, Func<MethodInfo, object?[], Exception>> RuleDescriptor)
        : ValidationConfigurationData(ModuleType,RuleDescriptor);

    public record MethodInfoValidationConfigurationData(
        Type ModuleType,
        MethodInfo Method,
        Func<ITarget, Func<MethodInfo, object?[], Exception>> RuleDescriptor)
        : ValidationConfigurationData(ModuleType, RuleDescriptor);

    public static class ValidationConfiguration
    {
        private static readonly List<ValidationConfigurationData> _descriptors = [];
        /*
            typeof(ICallbackCoordinator),
            typeof(ICallbackCoordinatorInternal),
            typeof(IClientBridge),
            typeof(IServiceBridge),
            typeof(IServiceBridgeTerminal),
            typeof(IBuilder),
            typeof(IConfigurable),
            typeof(IConfigurationContext),
            typeof(IConfigurator<>),
            typeof(IContext),
            typeof(IDataChannel<>),
            typeof(IDataStoreService),
            typeof(IValidationRule),
            typeof(INameService),
            typeof(IPurposeProxyGenerator)
        ];
        */

        public static bool HasDescriptor(Type targetType, string methodName)
        {
            return _descriptors.FirstOrDefault(d =>
                d is MethodNameValidationConfigurationData data
                && data.ModuleType == targetType && data.MethodName == methodName) != null;
        }

        public static bool HasDescriptor(Type targetType, MethodInfo method)
        {
            return _descriptors.FirstOrDefault(d =>
                d is MethodInfoValidationConfigurationData data
                && data.ModuleType == targetType && data.Method == method) != null;
        }

        public static void AddValidation<TTarget>(
            string methodName,
            Func<ITarget, Func<MethodInfo, object?[], Exception>> descriptor
            )
            where TTarget : IModule
        {
            _descriptors.Add(
                new MethodNameValidationConfigurationData(
                    typeof(TTarget), methodName, descriptor)
                );
        }

        public static void AddValidation<TTarget>(
            MethodInfo method,
            Func<ITarget, Func<MethodInfo, object?[], Exception>> descriptor
            )
            where TTarget : IModule
        {
            _descriptors.Add(
                new MethodInfoValidationConfigurationData(
                    typeof(TTarget), method, descriptor)
                );
        }

        public static ITarget CreateRule<TService>(this IValidationFactory<TService> factory, string methodName)
            where TService : class
        {
            return factory.GetValidationRuleTarget(methodName);
        }

        public static ITarget CreateRule<TService>(this IValidationFactory<TService> factory, MethodInfo method)
            where TService : class
        {
            return factory.GetValidationRuleTarget(method);
        }

        public static void InitializeValidation<TService>(IServiceProvider provider)
            where TService : class
        {
            var targets = _descriptors.FindAll(d => d.ModuleType == typeof(TService));
            IValidationFactory<TService> validationFactory = provider
                .GetRequiredService<IValidationFactory<TService>>();
            foreach (var target in targets)
            {
                if(target is MethodNameValidationConfigurationData methodNameTarget)
                {
                    validationFactory.CreateValidationRule(
                        methodNameTarget.MethodName,
                        m => target.RuleDescriptor(validationFactory.CreateRule(m)));
                } else if(target is MethodInfoValidationConfigurationData methodInfoTarget)
                {
                    validationFactory.CreateValidationRule(
                        methodInfoTarget.Method,
                        m => target.RuleDescriptor(validationFactory.CreateRule(m)));
                }
            }                
            validationFactory.StoreValidationFilter();
        }
    }
}
