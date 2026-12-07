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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Extensions;
using Command.Integration.Environment.Gateway.Implementation;
using Command.Integration.Environment.Pool;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallClientBridge
{
    public class PhoneCallClientBridgeScenario : IDisposable
    {
        private readonly object[] _phoneCallTestData;
        
        private readonly ExecutionSession _session;
        
        public PhoneCallClientBridgeScenario()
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
                }).AddSessionFacades([])

                    .ApplyConfigurationAction(s =>
                    {
                        s.GetRequiredService<IConfiguration>()
                            .Configure();
                    })
                .Build();

            var nameService = _session.GetRequiredService<INameService>();

            var protocolFingerprint = (Type[])[typeof(IOffHook), typeof(IRinging),
                typeof(IConnected), typeof(IOnHold)];
            var protocolId = nameService.CreateName(typeof(IOffHook), protocolFingerprint);
            var clientId = nameService.CreateName(typeof(PhoneCallClientBridgeScenario));

            _phoneCallTestData = ["Callee", 75, "PhoneCall", protocolId, clientId];
        }

        private void BuildBridge()
        {

            // 1.   acquire an IBridgeBuilder service
            var bridgeBuilder = _session.GetRequiredService<IBridgeBuilder>();

            // 2.   setup workflow engine to be created with start state and
            //      complete state and transitions discovery  
            bridgeBuilder.CreateModule((string)_phoneCallTestData[2]);
            bridgeBuilder.Create<IOffHook>(DiscoveryOption.Complete, 15);
            bridgeBuilder.Build();
        }

        public void Initialize()
        {
            // 1.   Build the bridge
            BuildBridge();
        }

        public void Execute()
        {
            var callee = (string)_phoneCallTestData[0];
            var volume = (int)_phoneCallTestData[1];
            var moduleName = (string)_phoneCallTestData[2];
            var protocolId = (string)_phoneCallTestData[3];
            var clientId = (string)_phoneCallTestData[4];

            var bridge = ((IEnvironmentContext)_session).GetModule<IClientBridge>(
                clientId, protocolId);

            // run test
            // calling the expected input sequence
            try
            {
                bridge!.Start<IOffHook>()
                    .CallDialed(callee)
                    .CallConnected()
                    .SetVolume(volume)
                    .MuteMicrophone()
                    .PlaceOnHold()
                    .TakeOffHold()
                    .UnmuteMicrophone().LeftMessage()
                    .End();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Scenario.Execute: {e.Message}" +
                    $"{System.Environment.NewLine}{e.StackTrace}");
                throw;
            }
        }

        public void Dispose()
        {
            _session.Dispose();
        }
    }
}
