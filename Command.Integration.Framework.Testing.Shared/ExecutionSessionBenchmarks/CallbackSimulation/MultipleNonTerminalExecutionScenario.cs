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
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.ExecutionSessionBenchmarks.CallbackSimulation
{
    public class MultipleNonTerminalExecutiveSessionScenario
    {
        private readonly ExecutionSession _session;
        private IClientBridge? _clientBridge;
        public MultipleNonTerminalExecutiveSessionScenario()
        {
            //_session = new ExecutionSession(
            //    services =>
            //    {
            //        services.AddIntegrationCoreServices()
            //            .AddCoreDataContextServices()
            //            .AddCoreBridgeBuilderServices()
            //            .AddCoreBridgeServices()
            //            .AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>()
            //            .AddWorkflowServices()
            //            .AddStateMachineServices()
            //            .AddSingleton<CallbackCoordinatorSimulator>()
            //            .AddSingleton<ICallbackCoordinator>(sp =>
            //                sp.GetRequiredService<CallbackCoordinatorSimulator>())
            //            .AddSingleton<ICallbackCoordinatorInternal>(sp =>
            //                sp.GetRequiredService<CallbackCoordinatorSimulator>())
            //            .AddKeyedSingleton<IServiceBridgeTerminal,
            //                PhoneCallTerminalSimulator>("PhoneCall");
            //    },
            //    1, new(typeof(IStoredSettings<Type>)), new(typeof(IBridgeBuilder)),
            //    new(typeof(INameService)), new(typeof(ICommandClock)), 
            //    new(typeof(IDataChannel<FSMInput>)), new(typeof(IStateMachine)), 
            //    new(typeof(ICallbackCoordinatorInternal)),
            //    new SessionKeyedServiceKey(typeof(IServiceBridgeTerminal), "PhoneCall"));
        }

        public void Initialize()
        {
            //var builder = _session.GetRequiredService<IBridgeBuilder>();
            //var nameService = _session.GetRequiredService<INameService>();

            //builder.Create<IOffHook>(Core.DTO.DiscoveryOption.Complete);
            //builder.CreateModule("PhoneCall");
            //builder.Build();

            //var protocolId = nameService.CreateName(typeof(IOffHook),
            //    [typeof(IOffHook), typeof(IRinging), typeof(IConnected),
            //typeof(IOnHold)]);
            //var clientId = nameService.CreateName(typeof(EmptyExecutionSessionBenchmarkScenario));
            //_clientBridge = _session.GetModule<IClientBridge>(clientId,
            //    protocolId, "PhoneCall");
        }

        public void Execute()
        {
            //_clientBridge!.Start<IOffHook>()
            //    .CallDialed("Callee")
            //    .CallConnected()
            //    .SetVolume(75)
            //    .MuteMicrophone()
            //    .PlaceOnHold()
            //    .TakeOffHold()
            //    .LeftMessage()
            //    .End();
        }

        public void Dispose()
        {
            //_session.Dispose();
        }
    }
}
