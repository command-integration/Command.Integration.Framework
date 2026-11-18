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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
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
            _session = new ExecutionSession(
                services =>
                {
                    services.AddIntegrationCoreServices();
                    services.AddCoreDataContextServices();
                    services.AddCoreBridgeBuilderServices();
                    services.AddCoreBridgeServices();
                    services.AddWorkflowServices();
                    services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
                    services.AddCoreCallbackCoordinationServices();
                    services.AddStateMachineServices();
                    services.AddSingleton<TransitionObserver>();
                    services.AddKeyedSingleton<
                        IServiceBridgeTerminal, PhoneCallTerminal>("PhoneCall");
                }, 2, new(typeof(IBridgeBuilder)), 
                new(typeof(INameService)), new(typeof(IServiceBridge)), 
                new(typeof(IDataChannel<FSMInput>)), new(typeof(ICommandClock)), 
                new(typeof(IStoredSettings<Type>)), new(typeof(TransitionObserver)),
                new(typeof(IStateMachine)), new(typeof(ICallbackCoordinator)), 
                new(typeof(ICallbackCoordinatorInternal)));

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
            _bridge = _session.GetModule<IClientBridge>(
                clientId, protocolId, purpose);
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
            _session.Dispose();
        }
    }
}
