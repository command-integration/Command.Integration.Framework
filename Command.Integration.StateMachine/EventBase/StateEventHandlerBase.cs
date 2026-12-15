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

using Command.Integration.Core.Extensions;
using Command.Integration.StateMachine.DTO;
using System.Linq.Expressions;

namespace Command.Integration.StateMachine.EventBase
{
    public abstract class StateEventHandlerBase(
        string name)
        : IStateEvent
    {
        private static readonly MethodCallExpression _onActivateExpr =
            ((Expression<Func<WorkflowDomain.OnActivate, Action>>)(e => e.Activate)).SelectMethodExpression();

        private static readonly MethodCallExpression _onDeactivateExpr =
            ((Expression<Func<WorkflowDomain.OnDeactivate, Action>>)(e => e.Deactivate)).SelectMethodExpression();

        private static readonly MethodCallExpression _onExitExpr =
            ((Expression<Func<WorkflowDomain.OnExit, Action>>)(e => e.Exit)).SelectMethodExpression();

        private static readonly MethodCallExpression _onEntryExpr =
            ((Expression<Func<WorkflowDomain.OnEntry, Action>>)(e => e.Entry)).SelectMethodExpression();

        public string Name => name;

        public void Activate() { }

        public void Deactivate() { }

        public void Exit() { }

        public void Entry() { }


        public Func<object?[]> Payload(object router)
        {
            return () => [router];
        }

        public Func<MethodCallExpression> Event(StateEventType eventType)
        {
            return () => eventType switch
            {
                StateEventType.OnActivate => _onActivateExpr,
                StateEventType.OnDeactivate => _onDeactivateExpr,
                StateEventType.OnExit => _onExitExpr,
                StateEventType.OnEntry => _onEntryExpr,
                _ => throw new NotSupportedException()
            };
        }

        public Type Route() => throw new NotImplementedException();
    }
}
