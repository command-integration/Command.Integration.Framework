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

using Command.Integration.StateMachine.FiniteStateMachine;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.ExecutionSessionBenchmarks.StateMachineSimulation
{
    public class StateMachineSimulation
        : IStateMachine
    {
        private Type _currentState;
        public Type? State => _currentState;

        public bool CanFire(MethodCallExpression trigger, object?[] payload)
        {
            return true;
        }

        public void Fire(MethodCallExpression trigger, object?[] payload)
        {
            _currentState = trigger.Method.ReturnType;
        }

        public void Guard(Func<bool>? guard)
        {
        }

        public void Guard(MethodCallExpression transition, Func<object?[], bool> guard)
        {
        }

        public void Reset(Type startState)
        {
            _currentState = startState;
        }
    }
}
