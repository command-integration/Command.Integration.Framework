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

using System.Linq.Expressions;

namespace Command.Integration.StateMachine.FiniteStateMachine.Implementation
{
    internal class Machine : IStateMachine, IStateEventRouter
    {
        private readonly IStateMachineContext _context;
        private readonly IStateEventRouter _router;
        public Machine(IStateMachineContext context)
        {
            _context = context;
            _router = new StateEventRouter(context);
        }

        public Type? State
        {  
            get
            {
                var data = _context.GetMachineData()
                    ?? throw new InvalidOperationException(
                        "No data. Make sure Reset is called before any operations on " +
                        $"{nameof(IStateMachine)}.");
                return data.CurrentState;
            }
        }

        public bool CanFire(MethodCallExpression trigger, object?[] payload)
        {
            ITransitionHandler handler = _context.GetTransitionHandler();
            return handler.CanFire(_context, trigger, payload);
        }

        public void Fire(MethodCallExpression trigger, object?[] payload)
        {
            ITransitionHandler handler = _context.GetTransitionHandler();
            handler.Fire(_context, trigger, payload);
        }

        public void Guard(Func<bool>? guard)
        {
            IMachineStateHandler handler = _context.GetMachineSettingsHandler();
            handler.SetGuard(_context, guard);
        }

        public void Guard(MethodCallExpression transition, Func<object?[], bool> guard)
        {
            IMachineStateHandler handler = _context.GetMachineSettingsHandler();
            handler.SetGuard(_context, transition, guard);
        }

        public void Reset(Type startState)
        {
            var handler = _context.GetMachineSettingsHandler();
            handler.Reset(_context,startState);
        }

        public Type Route()
        {
            return _router.Route();
        }
    }
}
