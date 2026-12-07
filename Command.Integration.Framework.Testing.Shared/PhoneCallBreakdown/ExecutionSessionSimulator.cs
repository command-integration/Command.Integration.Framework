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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.DTO;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown
{
    internal class ExecutionSessionSimulator
        : IEnvironmentContext, IDisposable
    {
        private readonly ServiceProvider _sessionProvider;

        // 1. Registered blueprints emitted once by BridgeBuilder per protocol/purpose
        private readonly Dictionary<ProtocolBlueprintKey, WorkflowConfigurationData> _registeredBlueprints = new();

        // 2. Pre-resolved root entry points (Facades) with their entire internal trees already wired
        private readonly Dictionary<Type, object> _preWarmedFacades = new();

        public ExecutionSessionSimulator(
            Action<IServiceCollection> configureSessionModules,
            params Type[] entryFaçadeTypes)
        {
            var services = new ServiceCollection();

            services.AddSingleton<IEnvironmentContext>(this);

            // 1. Allow the client/test to register ONLY the modules, contexts, and
            // handlers for this chain
            configureSessionModules(services);

            // 2. Build the isolated micro-container
            _sessionProvider = services.BuildServiceProvider();

            // 3. PRE-WARM: For the remaining services instantiate the entire execution
            // tree and store them to the facades cache instantiate event mediation
            // system first
            foreach (var façadeType in entryFaçadeTypes)
            {
                var instance = _sessionProvider.GetRequiredService(façadeType);
                _preWarmedFacades[façadeType] = instance;
            }
        }

        public void Dispose()
        {
            // Cleanly disposes all scoped/transient module resources when
            // the session ends
            _sessionProvider.Dispose();
            _preWarmedFacades.Clear();
        }

        public TModule GetModule<TModule>() where TModule : class
        {
            return (TModule)GetModule(typeof(TModule));
        }

        public object GetModule(Type moduleType)
        {
            _preWarmedFacades.TryGetValue(moduleType, out object? module);
            return (module ?? throw new ArgumentException(
                    $"The Service {moduleType.GetFullName()} has not been registered."));
        }

        public TService GetRequiredService<TService>()
            where TService : class
        {
            _preWarmedFacades.TryGetValue(typeof(TService), out object? service);
            return (TService)(service ?? throw new ArgumentException(
                $"The Service {typeof(TService).GetFullName()} " +
                "has not been registered."));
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
            return GetModule(moduleType);
        }

        public TModule GetModule<TModule>(object key)
        {
            return (TModule)GetModule(typeof(TModule), key);
        }

        public object GetModule(Type objectType, object key)
        {
            return _preWarmedFacades[objectType];
        }

        public TModule GetModule<TModule>(string protocolId)
        {
            throw new NotImplementedException();
        }

        public TModule GetModule<TModule>(string clientId, string protocolId) where TModule : class
        {
            throw new NotImplementedException();
        }

        public object GetModule(Type moduleType, string protocolId)
        {
            throw new NotImplementedException();
        }

        public object GetModule(Type moduleType, string clientId, string protocolId)
        {
            throw new NotImplementedException();
        }
    }
}
