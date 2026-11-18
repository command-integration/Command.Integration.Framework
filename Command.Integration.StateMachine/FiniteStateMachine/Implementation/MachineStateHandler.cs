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

using Command.Integration.StateMachine.DTO;
using System.Linq.Expressions;

namespace Command.Integration.StateMachine.FiniteStateMachine.Implementation
{
    internal class MachineStateHandler
        : IMachineStateHandler
    {
        public void Reset(IStateMachineContext context, Type startState)
        {
            var data = context.GetMachineData();
            if(data == null)
            {
                data = new StateMachineData(startState);
            } else if (data.StartState != startState) 
            {
                data.StartState = startState;
                data.Transitions.Clear();
            }
            data.CurrentState = startState;
            context.SetMachineData(data);
        }

        public void SetGuard(IStateMachineContext context, Func<bool>? guard)
        {
            StateMachineData? data = context.GetMachineData()
                ?? throw new InvalidOperationException(
                    $"No data. Make sure Reset precedes any action on StateMachine.");
            data.Guard = guard;
            context.SetMachineData(data);
        }

        public void SetGuard(IStateMachineContext context, 
            MethodCallExpression transition, Func<object?[], bool> guard)
        {
            StateMachineData? data = context.GetMachineData()
                ?? throw new InvalidOperationException(
                    $"No data. Make sure Reset precedes any action on StateMachine.");
            if (data.Transitions.ContainsKey(transition))
            {
                data.Transitions[transition] = guard;
            } 
            else
            {
                data.Transitions.Add(transition, guard);
            }
            context.SetMachineData(data);
        }
    }
}
