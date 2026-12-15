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

using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.StateMachine.FiniteStateMachine;
using Microsoft.Extensions.DependencyInjection;
using PhoneCallSample.Protocol;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Test.Command.Integration.StateMachine.Configuration
{
    public class StateMachineConfigurationTest
        : IClassFixture<StateMachineConfigurationTestFixture>,
        IDisposable
    {
        private ServiceProvider Provider;

        public StateMachineConfigurationTest(
            StateMachineConfigurationTestFixture fixture)
        {
            Provider = fixture.Services.BuildServiceProvider();
        }

        public void Dispose()
        {
            Provider.Dispose();
        }

        [Fact]
        public void TestPhoneCallReplayEngine()
        {
            var nameService = Provider.GetRequiredService<INameService>();
            var machine = Provider.GetRequiredService<IStateMachine>();
            StateConfigurationData[] nonTerminalStates = [
                    new(typeof(IOnHook)),
                    new(typeof(IOffHook)),
                    new(typeof(IRinging)),
                    new(typeof(IConnected)),
                    new(typeof(IOnHold),typeof(IConnected))];
            TriggerConfigurationData[] triggers = [
                    new(((Expression<Func<IOnHook,Func<IOffHook>>>)
                    (s=>s.DialTone)).SelectMethodExpression()),
                    new(((Expression<Func<IOffHook,Func<string,IRinging>>>)
                    (s=>s.CallDialed)).SelectMethodExpression()),
                    new(((Expression<Func<IOffHook,Action>>)
                    (s=>s.End)).SelectMethodExpression()),
                    new(((Expression<Func<IRinging,Func<IConnected>>>)
                    (s=>s.CallConnected)).SelectMethodExpression()),
                    new(((Expression<Func<IRinging,Action>>)
                    (s=>s.End)).SelectMethodExpression()),
                    new(((Expression<Func<IConnected,Func<int,IConnected>>>)
                    (s=>s.SetVolume)).SelectMethodExpression()),
                    new(((Expression<Func<IConnected,Func<IConnected>>>)
                    (s=>s.MuteMicrophone)).SelectMethodExpression()),
                    new(((Expression<Func<IConnected,Func<IConnected>>>)
                    (s=>s.UnmuteMicrophone)).SelectMethodExpression()),
                    new(((Expression<Func<IConnected,Func<IOnHold>>>)
                    (s=>s.PlaceOnHold)).SelectMethodExpression()),
                    new(((Expression<Func<IConnected,Func<CallData>>>)
                    (s=>s.HungUp)).SelectMethodExpression()),
                    new(((Expression<Func<IConnected,Action>>)
                    (s=>s.End)).SelectMethodExpression()),
                    new(((Expression<Func<IOnHold,Func<IConnected>>>)
                    (s=>s.TakeOffHold)).SelectMethodExpression()),
                    new(((Expression<Func<IOnHold,Action>>)
                    (s=>s.PhoneHurledAgainstWall)).SelectMethodExpression()),
                    new(((Expression<Func<IOnHold,Action>>)
                    (s=>s.End)).SelectMethodExpression())];
            var protocol = nameService.CreateName(
                typeof(IOffHook),
                [
                    typeof(IOffHook),
                    typeof(IRinging),
                    typeof(IConnected),
                    typeof(IOnHold)
                ]);

            var data = new WorkflowConfigurationData(
                protocol,"PhoneCall", typeof(IOffHook),
                [.. nonTerminalStates.Select(s => s.State)],
                [typeof(void)],
                [.. triggers.Select(t => t.Trigger)],
                [.. nonTerminalStates, new(typeof(void))],
                triggers, 10);

            machine.Guard(data.Guard); 

            foreach(var transition in data.TriggerConfigurations)
            {
                var trigger = transition.Trigger;
                var departureState = trigger.Object!.Type;
                var destinationState = trigger.Method.ReturnType;
                if(transition.Guard is not null)
                {
                    machine.Guard(transition.Trigger, transition.Guard);
                }
            }

            var triggerToFire = triggers[0].Trigger;
            Type? actualDepartureState = null;
            Type? actualDestinationState = null;

            // trigger
            // 
            object?[] payload = ["Callee"];
            if (machine.CanFire(triggerToFire,payload))
            {
                actualDepartureState = machine.State;
                machine.Fire(triggerToFire,payload);
                actualDestinationState = machine.State;
            }

            //verify
            var expectedDepartureState = triggerToFire.Object!.Type;
            var expectedDestinationState = triggerToFire.Method.ReturnType;

            Assert.NotNull(actualDepartureState);
            Assert.NotNull(actualDestinationState);
            Assert.Equal(expectedDepartureState, actualDepartureState);
            Assert.Equal(expectedDestinationState, actualDestinationState);
        }
    }
}
