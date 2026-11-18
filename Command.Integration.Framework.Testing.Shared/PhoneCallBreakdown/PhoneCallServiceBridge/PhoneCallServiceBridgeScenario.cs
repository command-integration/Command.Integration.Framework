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
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.Framework.Testing.Shared.TestFixtures;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallServiceBridge
{
    public class PhoneCallServiceBridgeScenario : IDisposable
    {
        private readonly FSMInput[] _phoneCallTestData;
        private readonly ExecutionSessionSimulator _session;
        private IServiceBridge? _bridge;
        public PhoneCallServiceBridgeScenario()
        {
            _phoneCallTestData = CreateTestData();
            _session = new ExecutionSessionSimulator(
                services =>
                {
                    services.AddIntegrationCoreServices();
                    services.AddCoreDataContextServices();
                    services.AddSingleton<IStateMachine, StateMachineSimulator>();
                    services.AddWorkflowServices();
                    services.AddSingleton<IServiceBridge, ServiceBridge>();
                    services.AddKeyedTransient<IServiceBridgeTerminal, EmptyTerminal>(
                        "PhoneCall");
                }, new(typeof(IServiceBridge)), new(typeof(ICommandClock)), new(typeof(IStateMachine)),
                new(typeof(IDataChannel<FSMInput>)), new(typeof(IStoredSettings<Type>)), 
                new(typeof(INameService)));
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

        public void Initialize()
        {
            var channel = _session.GetRequiredService<IDataChannel<FSMInput>>();
            channel.Clear();
            for (int i = 0; i < _phoneCallTestData.Length; i++)
            {
                channel.Produce(_phoneCallTestData[i], nameof(PhoneCallServiceBridgeScenario));
            }
            _bridge = _session.GetRequiredService<IServiceBridge>();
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
