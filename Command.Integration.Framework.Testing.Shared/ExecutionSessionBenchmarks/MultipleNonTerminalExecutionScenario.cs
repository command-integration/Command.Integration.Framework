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
using Command.Integration.StateMachine.Extensions;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using PhoneCallSample.Extensions;
using PhoneCallSample.PhoneCall;
using PhoneCallSample.PhoneCall.Implementation;
using PhoneCallSample.PhoneSubscription;
using PhoneCallSample.Protocol;

namespace Command.Integration.Framework.Testing.Shared.ExecutionSessionBenchmarks
{
    public class MultipleNonTerminalExecutiveSessionScenario
    {
        private readonly ExecutionSession _session;
        private IClientBridge? _clientBridge;
        public MultipleNonTerminalExecutiveSessionScenario()
        {
            _session = ExecutionSessionBuilder.Create()
                .AddServicePool<IClientBridge, ClientBridge>(
                    8, (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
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
                        implementation: sp.GetRequiredService<ValidationExceptionBuilder>()),
                        (key: (object)ConfigurationConstants.PHONE_CALL,
                        implementation: sp.GetRequiredService<CallService>())
                    ])
                .RegisterSessionServices(services =>
                {
                    services.AddIntegrationCoreServices()
                        .AddCoreDataContextServices()
                        .AddCoreBridgeBuilderServices()
                        .AddCoreBridgeServices()
                        .AddCoreCallbackCoordinationServices()
                        .AddStateMachineServices()
                        .AddWorkflowServices()
                        .AddExceptionalConditionServices()
                        .AddEnvironment()
                        .AddPhoneCallDemoServices();
                }).AddSessionFacades([
                    typeof(ICallService),
                    typeof(ISubscription)
                ])

                    .ApplyConfigurationAction(s =>
                    {
                        s.GetRequiredService<IConfiguration>()
                            .Configure();
                    })
            .Build();
        }

        public void Initialize()
        {
            var builder = _session.GetRequiredService<IBridgeBuilder>();
            var nameService = _session.GetRequiredService<INameService>();

            builder.Create<IOnHook>(Core.DTO.DiscoveryOption.Complete);
            builder.CreateModule(ConfigurationConstants.PHONE_CALL);
            builder.Build();

            _session.GetRequiredService<ICallService>().Subscribe();
            var protocolId = nameService.CreateName(typeof(IOnHook),
                [typeof(IOnHook), typeof(IOffHook), typeof(IRinging), typeof(IConnected),
            typeof(IOnHold)]);
            var clientId = nameService.CreateName(typeof(EmptyExecutionSessionBenchmarkScenario));
            _clientBridge = _session.GetModule<IClientBridge>(clientId,protocolId);
        }

        public CallData Execute()
        {
            return _clientBridge!.Start<IOnHook>()
                .DialTone()
                .CallDialed("Callee")
                .CallConnected()
                .SetVolume(75)
                .MuteMicrophone()
                .PlaceOnHold()
                .TakeOffHold()
                .HungUp();
        }

        public void Dispose()
        {
            _session.Dispose();
        }
    }
}
