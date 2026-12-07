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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Extensions;
using Command.Integration.Environment.Gateway.Implementation;
using Command.Integration.Environment.Pool;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown
{
    public class PhoneCallMediationScenario : IDisposable
    {
        private readonly object[] _phoneCallPayload;

        private readonly ExecutionSession _session;

        private IClientBridge _bridge;
        
        public PhoneCallMediationScenario()
        {
            _session = ExecutionSessionBuilder.Create()
                .AddServicePool<IClientBridge, ClientBridge>(
                    5, (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
                            ConfigurationDomain.OnConfigSettingReady,
                            Action<string, ConfigurationSetting>,
                            IServicePool>
                        (
                            e => e.ConfigSettingReady,
                            p => p.ConfigSettingReadyHandler,
                            servicePool
                        ),
                    (ConfigurationSetting setting) => setting is ClientBridgeConfiguration)
                .AddServicePool<IServiceBridge, ServiceBridge>(
                    (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
                            ConfigurationDomain.OnConfigSettingReady,
                            Action<string, ConfigurationSetting>,
                            IServicePool>
                        (
                            e => e.ConfigSettingReady,
                            p => p.ConfigSettingReadyHandler,
                            servicePool
                        ),
                    (ConfigurationSetting setting) => setting is WorkflowConfigurationData)
                .AddServicePool<IInterceptionGateway, InterceptionGateway>(
                    5,
                    (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
                            ConfigurationDomain.OnInterceptionGatewayDiscovered,
                            Action<string, ConfigurationSetting>,
                            IServicePool>
                        (
                            e => e.InterceptionGatewayDiscovered,
                            p => p.ConfigSettingReadyHandler,
                            servicePool
                        ),
                    (ConfigurationSetting setting) => setting is InterceptionGatewaySetting)
                .AddServicePool<IServiceBridgeTerminal>(
                    1, sp => [
                        (key: (object)ConfigurationConstants.EXCEPTION_BUILDER,
                        implementation: sp.GetRequiredService<ValidationExceptionBuilder>())
                    ])
                .RegisterSessionServices(services =>
                {
                    services.AddIntegrationCoreServices()
                        .AddCoreDataContextServices()
                        .AddCoreBridgeBuilderServices()
                        .AddCoreBridgeServices()
                        .AddTransient<ClientBridge>()
                        .AddCoreCallbackCoordinationServices()
                        .AddStateMachineServices()
                        .AddWorkflowServices()
                        .AddSingleton<ServiceBridge>()
                        .AddExceptionalConditionServices()
                        .AddEnvironment()
                        .AddTransient<InterceptionGateway>();
                }).AddSessionFacades([typeof(TransitionObserver)])

                    .ApplyConfigurationAction(s =>
                    {
                        s.GetRequiredService<IConfiguration>()
                            .Configure();
                    })
            .Build();

            // computing protocolId
            var nameService = _session.GetRequiredService<INameService>();
            Type[] protocolFingerPrint = [
                typeof(IOffHook), typeof(IRinging), typeof(IConnected), typeof(IOnHold)
            ];
            var protocolId = nameService.CreateName(
                typeof(IOffHook), protocolFingerPrint);
            var clientId = nameService.CreateName(typeof(PhoneCallMediationScenario));

            _phoneCallPayload = ["Callee", 75, "PhoneCall", protocolId, clientId];
        }

        public ICommandClock Clock => _session.GetRequiredService<ICommandClock>();
        public TransitionObserver Observer => _session.GetRequiredService<TransitionObserver>();
        private void BuildBridge()
        {
            // 1.   acquire an IBridgeBuilder service
            var bridgeBuilder = _session.GetRequiredService<IBridgeBuilder>();

            // 2.   setup workflow engine to be created with start state and
            //      complete state and transitions discovery  
            bridgeBuilder.CreateModule((string)_phoneCallPayload[2]);
            bridgeBuilder.Create<IOffHook>(DiscoveryOption.Complete, 15);
            bridgeBuilder.Build();
        }

        public void Initialize()
        {
            BuildBridge();
            _session.GetRequiredService<TransitionObserver>().Subscribe();
            var purpose = (string)_phoneCallPayload[2];
            var protocolId = (string)_phoneCallPayload[3];
            var clientId = (string)_phoneCallPayload[4];
            _bridge = _session.GetModule<IClientBridge>(clientId, protocolId);
        }

        public void Execute()
        {

            var callee = (string)_phoneCallPayload[0];
            var volume = (int)_phoneCallPayload[1];

            // run test
            // calling the expected input sequence
            try
            {

                _bridge.Start<IOffHook>()
                    .CallDialed(callee)
                    .CallConnected()
                    .SetVolume(volume)
                    .MuteMicrophone()
                    .PlaceOnHold()
                    .TakeOffHold()
                    .UnmuteMicrophone()
                    .LeftMessage()
                    .End();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Scenario.Execute: {e.Message}");
            }
        }

        public void Dispose()
        {
            //_session.Dispose();
        }
    }
}
