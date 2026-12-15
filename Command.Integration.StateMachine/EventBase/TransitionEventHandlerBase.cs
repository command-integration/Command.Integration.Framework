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
using Command.Integration.Workflow.Bridge.EventBase;
using System.Linq.Expressions;

namespace Command.Integration.StateMachine.EventBase
{

    public abstract class TransitionEventHandlerBase(
        string name)
        : ITransitionEvent
    {
        private static readonly MethodCallExpression _onTransitionedExpr =
            ((Expression<Func<WorkflowDomain.OnTransitioned, Action<MethodCallExpression>>>)
                (e => e.Transitioned)).SelectMethodExpression();

        private static readonly MethodCallExpression _onTransitionCompletedExpr =
            ((Expression<Func<WorkflowDomain.OnTransitionCompleted, Action<MethodCallExpression>>>)
                (e => e.TransitionCompleted)).SelectMethodExpression();

        public string Name => name;

        public void Transitioned(MethodCallExpression transition)
        {
        }

        public void TransitionCompleted(MethodCallExpression transition)
        {
        }

        public Func<MethodCallExpression> Event(TransitionEventType eventType, 
            MethodCallExpression transition)
        {
            return () => eventType switch
            {
                TransitionEventType.OnInternal => transition,
                TransitionEventType.OnEntryFrom => transition,
                TransitionEventType.OnTransitioned =>_onTransitionedExpr,
                TransitionEventType.OnTransitionCompleted => _onTransitionCompletedExpr,
                _ => throw new NotSupportedException()
            };
        }

        public virtual Func<object?[]> Payload(object?[] transitionPayload)
        {
            return () => transitionPayload;
        }
    }
}
