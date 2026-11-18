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
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Core.Utility;
using Command.Integration.Environment;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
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
            _session = new ExecutionSession(
                services =>
                {
                    services.AddIntegrationCoreServices();
                    services.AddCoreDataContextServices();
                    services.AddCoreBridgeBuilderServices();
                    services.AddCoreBridgeServices();
                    services.AddWorkflowServices();
                    services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
                    services.AddSingleton<IServiceBridge, ServiceBridgeSimulator>();
                    services.AddCoreCallbackCoordinationServices();
                    services.AddStateMachineServices();
                },2,
                new(typeof(IBridgeBuilder)), new(typeof(ICommandClock)),
                new(typeof(INameService)), new(typeof(IDataChannel<FSMInput>)),
                new(typeof(IServiceBridge)), new(typeof(IStoredSettings<Type>)), new(typeof(IClientBridge)),
                new(typeof(IStateMachine)));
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
                clientId, protocolId, moduleName);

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
