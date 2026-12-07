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
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Extensions;
using Command.Integration.Environment.Gateway.Implementation;
using Command.Integration.Environment.Pool;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.Framework.Testing.Shared.TestFixtures;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallServiceBridge
{
    public class PhoneCallServiceBridgeScenario : IDisposable
    {
        private readonly FSMInput[] _phoneCallTestData;
        private readonly ExecutionSession _session;
        private IServiceBridge? _bridge;
        public PhoneCallServiceBridgeScenario()
        {
            _phoneCallTestData = CreateTestData();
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
                    2, sp => [
                        (key: (object)ConfigurationConstants.EXCEPTION_BUILDER,
                        implementation: sp.GetRequiredService<ValidationExceptionBuilder>()),
                        (key: (object)ConfigurationConstants.PHONE_CALL,
                        implementation: sp.GetRequiredService<PhoneCallTerminal>())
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
        }

        private FSMInput[] CreateTestData()
        {
            return [
                new FSMInput(DateTime.Now, typeof(IOffHook),
                    ((Expression<Func<IOffHook, Func<string, IRinging>>>)
                        (s => s.CallDialed)).SelectMethodExpression(),
                    ["Callee"]),
                new FSMInput(DateTime.Now, typeof(IRinging),
                    ((Expression<Func<IRinging, Func<IConnected>>>)
                        (s => s.CallConnected)).SelectMethodExpression(),
                    []),
                new FSMInput(DateTime.Now, typeof(IConnected),
                    ((Expression<Func<IConnected, Func<int, IConnected>>>)
                        (s => s.SetVolume)).SelectMethodExpression(),
                    [75]),
                new FSMInput(DateTime.Now, typeof(IConnected),
                    ((Expression<Func<IConnected, Func<IConnected>>>)
                        (s => s.MuteMicrophone)).SelectMethodExpression(),
                    []),
                new FSMInput(DateTime.Now, typeof(IConnected),
                    ((Expression<Func<IConnected, Func<IOnHold>>>)
                        (s => s.PlaceOnHold)).SelectMethodExpression(),
                    []),
                new FSMInput(DateTime.Now, typeof(IOnHold),
                    ((Expression<Func<IOnHold, Func<IConnected>>>)
                        (s => s.TakeOffHold)).SelectMethodExpression(),
                    []),
                new FSMInput(DateTime.Now, typeof(IConnected),
                    ((Expression<Func<IConnected, Func<IConnected>>>)
                        (s => s.UnmuteMicrophone)).SelectMethodExpression(),
                    []),
                new FSMInput(DateTime.Now, typeof(IConnected),
                    ((Expression<Func<IConnected, Func<IOffHook>>>)
                        (s => s.LeftMessage)).SelectMethodExpression(),
                    []),
                new FSMInput(DateTime.Now, typeof(IOffHook),
                    ((Expression<Func<IOffHook, Action>>)
                        (s => s.End)).SelectMethodExpression(),
                    [])];
        }

        private void BuildBridge()
        {
            // 1.   acquire an IBridgeBuilder service
            var bridgeBuilder = _session.GetRequiredService<IBridgeBuilder>();

            // 2.   setup workflow engine to be created with start state and
            //      complete state and transitions discovery  
            bridgeBuilder.CreateModule(ConfigurationConstants.PHONE_CALL);
            bridgeBuilder.Create<IOffHook>(DiscoveryOption.Complete, 15);
            bridgeBuilder.Build();
        }

        public void Initialize()
        {
            BuildBridge();
            var nameService = _session.GetRequiredService<INameService>();
            var channel = _session.GetRequiredService<IDataChannel<FSMInput>>();
            channel.Clear();
            for (int i = 0; i < _phoneCallTestData.Length; i++)
            {
                channel.Produce(_phoneCallTestData[i], nameof(PhoneCallServiceBridgeScenario));
            }
            var protocolId = nameService.CreateName(typeof(IOffHook), (Type[])[
                typeof(IOffHook),
                typeof(IRinging),
                typeof(IConnected),
                typeof(IOnHold)
            ]);

            _bridge = _session.GetModule<IServiceBridge>(protocolId);
        }

        public void Execute()
        {
            var channel = _session.GetRequiredService<IDataChannel<FSMInput>>();
            _bridge!.Process(channel);
        }

        public void Dispose()
        {
            _session.Dispose();
        }
    }
}
