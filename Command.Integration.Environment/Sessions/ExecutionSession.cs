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
using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.Callback.Implementation;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.DTO;
using Command.Integration.Workflow.Bridge.Implementation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Linq.Expressions;

namespace Command.Integration.Environment.Sessions
{
    public sealed class ExecutionSession 
        : IEnvironmentContext, IDisposable
    {
        private readonly ServiceProvider _sessionProvider;
        
        // 1. The single service bridge object that could be reconfigured to service
        // different protocols
        private readonly IServiceBridge _serviceBridge;
        
        // 2. Registered blueprints emitted once by BridgeBuilder per protocol/purpose
        private readonly Dictionary<ProtocolBlueprintKey, WorkflowConfigurationData> _registeredBlueprints = new();
        
        // 3. Pool of unconfigured, pre-warmed ClientBridges
        private readonly Stack<IClientBridge> _blankClientBridgePool;

        // 4. Configured ClientBridges bound to specific (Agent + Protocol + Purpose) combinations
        private readonly Dictionary<BridgeBindingKey, IClientBridge> _configuredClientBridges = new();

        // 5. Pre-resolved root entry points (Facades) with their entire internal trees already wired
        private readonly Dictionary<SessionServiceKey, object> _preWarmedFacades = new();

        public ExecutionSession(
            Action<IServiceCollection> configureSessionModules,
            int blankBridgePoolSize = 0, 
            params SessionServiceKey[] entryFaçadeTypes)
        {
            var services = new ServiceCollection();

            services.AddSingleton<IEnvironmentContext>(this);

            services.AddCoreCallbackCoordinationServices();
            
            // 1. Allow the client/test to register ONLY the modules, contexts, and
            // handlers for this chain
            configureSessionModules(services);

            // 2. Make sure core services are registered with the appropriate lifetime
            if(services.FirstOrDefault(
                d=>d.ServiceType == typeof(IServiceBridge)
                && d.Lifetime == ServiceLifetime.Singleton) == null)
            {
                services.RemoveAll<IServiceBridge>()
                    .AddSingleton<IServiceBridge, ServiceBridge>();
            }

            if (services.FirstOrDefault(
                d => d.ServiceType == typeof(IClientBridge)
                && d.Lifetime == ServiceLifetime.Transient) == null)
            {
                services
                    .RemoveAll<IClientBridge>()
                    .AddTransient<IClientBridge, ClientBridge>();
            }

            if (services.FirstOrDefault(
                    d => d.ServiceType == typeof(ICallbackCoordinator)
                    && d.Lifetime == ServiceLifetime.Singleton) == null)
            {
                services
                    .RemoveAll<ICallbackCoordinator>()
                    .RemoveAll<ICallbackCoordinatorInternal>()
                    .AddSingleton<ICallbackCoordinator,CallbackCoordinator>()
                    .AddSingleton(typeof(ICallbackCoordinatorInternal), sp =>
                        sp.GetRequiredService<ICallbackCoordinator>());
            }

            // 3. Build the isolated micro-container
            _sessionProvider = services.BuildServiceProvider();

            // 4. instantiate the single service bridge and a pool of client bridges
            _serviceBridge = _sessionProvider.GetRequiredService<IServiceBridge>();
            _blankClientBridgePool = new Stack<IClientBridge>(blankBridgePoolSize);
            for (int i = 0; i < blankBridgePoolSize; i++)
            {
                _blankClientBridgePool.Push(
                    _sessionProvider.GetRequiredService<IClientBridge>());
            }

            // 5. PRE-WARM: For the remaining services instantiate the entire execution
            // tree and store them to the facades cache instantiate event mediation
            // system first
            _preWarmedFacades[new SessionServiceKey(
                typeof(ICallbackCoordinator))] = _sessionProvider
                .GetRequiredService<ICallbackCoordinator>();
            _preWarmedFacades[new SessionServiceKey( 
                typeof(ICallbackCoordinatorInternal))] = _sessionProvider
                .GetRequiredService<ICallbackCoordinatorInternal>();

            // 6. Instantiate client registered façades 
            Type[] coreServices = [
                typeof(IClientBridge),
                typeof(IServiceBridge),
                typeof(ICallbackCoordinator),
                typeof(ICallbackCoordinatorInternal)
            ];

            //BuildNoneCoreServices(entryFaçadeTypes, coreServices);
            foreach(var serviceKey in entryFaçadeTypes
                .Where(t => !coreServices.Contains(t.ServiceType)))
            {
                object instance;
                if(serviceKey is SessionKeyedServiceKey serviceAndKey)
                {
                    instance = _sessionProvider.GetRequiredKeyedService(
                        serviceAndKey.ServiceType, serviceAndKey.Key);
                }
                else
                {
                    instance = _sessionProvider.GetRequiredService(serviceKey.ServiceType);
                }
                _preWarmedFacades[serviceKey] = instance;
            }

            // 7. Subscribe this to the callback coordinator
            var callbackCoordinator = (ICallbackCoordinator)
                _preWarmedFacades[new(typeof(ICallbackCoordinator))];
            callbackCoordinator.Subscribe<
                ConfigurationDomain.OnConfigSettingReady,
                Action<string, ConfigurationSetting>,
                ExecutionSession>(
                e => e.ConfigSettingReady,
                s => s.RegisterProtocolBlueprint,
                this);
        }

        public TService GetRequiredService<TService>()
            where TService : class
        {
            _preWarmedFacades.TryGetValue(
                new(typeof(TService)), 
                out object? service);
            return (TService)(service ?? throw new ArgumentException(
                $"The Service {typeof(TService).GetFullName()} " +
                "has not been registered."));
        }

        public TService GetRequiredKeyedService<TService>(object? key)
        {
            _preWarmedFacades.TryGetValue(new SessionKeyedServiceKey(
                typeof(TService), key),
                out object? service);
            return (TService)(service ?? throw new ArgumentException(
                $"The Service {typeof(TService).GetFullName()} " +
                "has not been registered."));
        }
        public void RegisterProtocolBlueprint(
            string protocolId, ConfigurationSetting setting)
        {
            //Make sure the event payload contains WorkflowConfigurationData 
            if(setting is WorkflowConfigurationData data)
            {
                var blueprintKey = new ProtocolBlueprintKey(
                    protocolId, data.ModuleName);
                _registeredBlueprints[blueprintKey] = data;
            }
        }

        public void Dispose()
        {
            // Cleanly disposes all scoped/transient module resources when
            // the session ends
            _sessionProvider.Dispose();
            ((ICallbackCoordinator)_preWarmedFacades[new (typeof(ICallbackCoordinator))])
                .Unsubscribe(((Expression<Func<ExecutionSession, 
                    Action<string, ConfigurationSetting>>>)
                   (s => s.RegisterProtocolBlueprint)).SelectMethodExpression());
            _preWarmedFacades.Clear();
        }

        public TModule GetModule<TModule>() where TModule : class
        {
            return (TModule)GetModule(typeof(TModule));
        }

        public object GetModule(Type moduleType)
        {
            _preWarmedFacades.TryGetValue(
                new(moduleType), 
                out object? module);
            return (module ?? throw new ArgumentException(
                    $"The Service {moduleType.GetFullName()} has not been registered."));
        }

        public TModule GetModule<TModule>(
            string clientId, string protocolId, string purpose) where TModule : class
        {
            return (TModule)GetModule(typeof(TModule),
                clientId, protocolId, purpose);
        }

        public object GetModule(
            Type moduleType, string clientId, string protocolId, string purpose)
        {
            var key = new ProtocolBlueprintKey(protocolId, purpose);
            var data = _registeredBlueprints[key];
            if (moduleType == typeof(IServiceBridge))
            {
                if (_serviceBridge.CurrentProtocol != protocolId)
                {
                    ((IConfigurable)_serviceBridge).Configure(data);
                }
                return _serviceBridge;
            }
            else if (moduleType == typeof(IClientBridge))
            {
                if (!_registeredBlueprints.TryGetValue(key, out var clientSetting))
                {
                    throw new InvalidOperationException(
                        $"No {nameof(ClientBridgeConfiguration)} was registered for " +
                        $"protocol '{protocolId}' with purpose '{purpose}'.");
                }
                var bindingKey = new BridgeBindingKey(
                    clientId, protocolId, purpose);

                // Fast Path: Return the matching configured bridge if this agent
                // already holds one
                if (_configuredClientBridges
                    .TryGetValue(bindingKey, out var existingBridge))
                {
                    return existingBridge;
                }

                // Cold Lease Path: Pop a blank bridge, configure it, and retain it for
                // future runs
                if (_blankClientBridgePool.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Blank ClientBridge pool exhausted. Increase " +
                        "blankBridgePoolSize during session initialization.");
                }

                var blankBridge = _blankClientBridgePool.Pop();
                ClientBridgeConfiguration clientData = new(
                    data.ModuleName, data.TerminalStates, data.NonTerminalStates,
                    data.StartState, data.Triggers, data.MaximumSequenceLength);
                ((IConfigurable)blankBridge).Configure(clientData);

                _configuredClientBridges[bindingKey] = blankBridge;
                return blankBridge;
            }

            throw new NotSupportedException($"Currently only {nameof(IClientBridge)} and " +
                $"{nameof(IServiceBridge)} are supported for configuration.");
        }

        public TModule GetModule<TModule>(object key)
        {
            return (TModule)GetModule(typeof(TModule), key);
        }

        public object GetModule(Type moduleType, object key)
        {
            _preWarmedFacades.TryGetValue(
                new SessionKeyedServiceKey(moduleType, key),
                out object? module);
            return (module ?? throw new ArgumentException(
                    $"The Service {moduleType.GetFullName()} has not been registered."));
        }
    }
}
