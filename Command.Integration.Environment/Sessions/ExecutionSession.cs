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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.FrameworkValidationRules;
using Command.Integration.Environment.Pool;
using Command.Integration.Environment.Pool.Implementation;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Command.Integration.Validation.ExceptionBuilder;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Sessions
{
    public sealed class ExecutionSession
        : IEnvironmentContext, IDisposable
    {
        private readonly Dictionary<Type, IServicePool> _servicePools = [];
        private readonly ServiceProvider _sessionProvider;

        private readonly IReadOnlyList<Type> _transientServices = [typeof(IContext)];

        // For each stateless type resolve a single instance and keep it stored  
        // to enable the session provider provide it throughout the session
        private readonly Dictionary<Type, object> _preWarmedFacades = [];
        public ExecutionSession(
            IReadOnlyDictionary<Type, ConstructorInfo> proxyFactories,
            IReadOnlyList<Type> exceptionalConditions,
            Action<IServiceCollection> registerSessionServices,
            IReadOnlyList<PoolDescriptor> poolDescriptors)
        {
            // 1. Wrap IServiceCollection to intercept registrations and enforce
            // raw vs. proxy rules
            var sessionServices = new SessionServiceCollection(
                proxyFactories, [.. poolDescriptors.Select(d => d.ServiceInterface)]);

            // 2. register execution session as IEnvironmentContext
            sessionServices.AddSingleton<IEnvironmentContext>(this);

            // 3. Add all discovered ExceptionalConditions
            foreach (var exceptionalCondition in exceptionalConditions)
            {
                sessionServices.AddTransient(exceptionalCondition);
            }
            sessionServices.AddTransient(typeof(ExceptionalCondition<>));

            // 4. Allow the client to register ONLY the modules, contexts, and
            // handlers for this chain
            registerSessionServices(sessionServices);

            // 5. Build isolated session micro-providers
            _sessionProvider = sessionServices.BuildServiceProvider();

            // 6. Identify services required to define pool services
            Type[] servicePoolDependencies = [
                typeof(IStoredSettings<Type>), typeof(INameService),
                typeof(IConfiguration), typeof(ICallbackCoordinatorInternal),
                typeof(IBridgeBuilder), typeof(ICommandClock),
                typeof(IDataChannel<FSMInput>), typeof(IStateMachine), 
                typeof(IValidationRuleBuilder), typeof(ICallbackCoordinator),
                typeof(IDelegateSelector), typeof(IParameterSelector),
                typeof(IArgumentBuilder), typeof(IValidationAction)
            ];

            // 6. Pre-warm the minimum set of services required to define service pools
            foreach (var servicePoolDependency in servicePoolDependencies)
            {
                _preWarmedFacades[servicePoolDependency] = _sessionProvider
                .GetRequiredService(servicePoolDependency);
            }

            // 6. Setup the requested service pools
            foreach (var pool in poolDescriptors)
            {
                _servicePools.Add(pool.ServiceInterface, pool.Factory(_sessionProvider));
            }

            // 7. Build the  IExceptionalService pool automatically
            _servicePools.Add(
                typeof(IExceptionalCondition<>),
                new ExceptionalConditionPool(_sessionProvider, _preWarmedFacades));

        }

        // This operation is executed after all configuration tasks are executed and
        // associated events are received populating pools with the needed
        // configuration settings
        public void Initialize(params Type[] entryFaçadeTypes)
        {
            // 1. Pre-warm only the explicit entry facades participating in this session's boundary
            foreach (var façadeType in entryFaçadeTypes)
            {
                _preWarmedFacades[façadeType] = _sessionProvider.GetRequiredService(façadeType);
            }
        }

        public TService GetRequiredService<TService>()
            where TService : class
        {
            _preWarmedFacades.TryGetValue(typeof(TService), out object? service);
            return (TService)(service ?? throw new ArgumentException(
                $"The Service {typeof(TService).GetFullName()} " +
                "has not been registered."));
        }

        public TService GetRequiredKeyedService<TService>(object? key)
        {
            var leaseKey = new SessionLeaseKey(typeof(TService), key);
            if(_servicePools.TryGetValue(typeof(TService), out var servicePool))
            {
                return (TService)servicePool.GetService(leaseKey);
            }
            throw new ArgumentException($"No service is available for the '{key}' key.");
        }

        public void Dispose()
        {
            _sessionProvider.Dispose();
            _preWarmedFacades.Clear();
        }

        public TModule GetModule<TModule>() where TModule : class
        {
            return (TModule)GetModule(typeof(TModule));
        }

        public object GetModule(Type moduleType)
        {
            if (_preWarmedFacades.TryGetValue(moduleType, out object? instance))
            {
                return instance;
            }
            return (instance ?? throw new ArgumentException(
                    $"The Service {moduleType.GetFullName()} has not been registered."));
        }

        public TModule GetModule<TModule>(
            string clientId, string protocolId) where TModule : class
        {
            return (TModule)GetModule(
                typeof(TModule), clientId, protocolId);
        }

        public object GetModule(
            Type moduleType, string clientId, string protocolId)
        {
            var leaseKey = new SessionLeaseKey(moduleType, protocolId, clientId);
            if (_servicePools.TryGetValue(moduleType, out var servicePool))
            {
                return servicePool.GetService(leaseKey);
            }
            throw new ArgumentException($"No service is available for the '{leaseKey}' key.");
        }

        public TModule GetModule<TModule>(object key)
        {
            return (TModule)GetModule(typeof(TModule), key);
        }

        public object GetModule(Type moduleType, object key)
        {
            SessionLeaseKey leaseKey = new SessionLeaseKey(moduleType, key);
            if (_servicePools.TryGetValue(moduleType, out var servicePool))
            {
                return servicePool.GetService(leaseKey);
            }
            throw new ArgumentException($"No service is available for the '{key}' key.");
        }
        public TModule GetModule<TModule>(string protocolId)
        {
            return (TModule)GetModule(typeof(TModule),protocolId);
        }


        public object GetModule(Type moduleType, string protocolId)
        {
            string moduleTypeDisplay = CreateTypeDisplay(moduleType);
            var poolKey = moduleType;
            SessionLeaseKey leaseKey = new SessionLeaseKey(
                moduleType, protocolId);
            if (moduleType.IsGenericType
                && moduleType.GetGenericTypeDefinition() == typeof(IExceptionalCondition<>))
            {
                poolKey = moduleType.GetGenericTypeDefinition();
            }
            if (_servicePools.TryGetValue(poolKey, out var servicePool))
            {
                return servicePool.GetService(leaseKey);
            }
            throw new ArgumentException($"No service is available for the '{leaseKey}' key.");

            static string CreateTypeDisplay(Type moduleType)
            {
                var display = moduleType.Name;
                if (moduleType.IsGenericType)
                {
                    var tiltedQuotePosition = moduleType.Name.IndexOf('`');
                    var name = moduleType.Name[..tiltedQuotePosition];
                    display = moduleType.IsGenericTypeDefinition
                        ? $"{name}<{string.Join(",", moduleType.GetGenericArguments().Select(t => t.Name))}>"
                        : $"{name}<{string.Join(",", moduleType.GenericTypeArguments.Select(t => t.Name))}>";
                }
                return display;
            }
        }

        internal IEnumerable<ISessionConfigurationBuilder> ResolveAllConfigurationBuilders()
        {
            throw new NotImplementedException();
        }
    }
}
