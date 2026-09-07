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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Workflow.DTO;
using ErrorManagement;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class WorkflowCallbackReceiptor<TTargetDelegate>(
        IServiceBridgeContext bridgeContext)
        : IEventSinkSource<TTargetDelegate>
        where TTargetDelegate : Delegate
    {
        public EventExecutionContext Convert(object[] delegateParameters)
        {
            //  in stateless with StateMachine<string,string> and argument less
            //  transition we could only have 2 types of target delegates:
            //  - Action when the event is neither considers the transition
            //    (like OnEntry, OnExit) or not the transition detail is not
            //    captured (like OnEntryFrom with no payload detail)
            //  - Action<string> when the event is triggered by a transition to
            //    a new state, or when the transition has completed and the event
            //    is meant to report which transition has caused the entry of this
            //    state (like OnTransitioned, .., OnEntryFrom
            //  When Action is invoked, we just forward to Action delegate
            //  When Action<string> is called we investigate which MethodCallExpression
            //  is has triggered the transition and what payload is used.

            // 1. forwarding the parameterless event
            if(delegateParameters.Length == 0) 
            {
                return new EventExecutionContext([],Domain.TransitionLess);
            }

            // 2. make sure this is the only remianing case of Action<Transition>
            ErrorManagementExtension.Create()
                .When(() => typeof(TTargetDelegate) 
                    != typeof(Action<MachineTransition>))
                .Notify(ERRORS.SHOULD_BE_OF_TYPE, "generic argument",
                    nameof(TTargetDelegate), typeof(Action).GetFullName())
                .Throw<InvalidOperationException>();

            // 3. use the triggerMapInverse to obtain the method call expression
            var trigger = (MachineTransition)delegateParameters[0];
            var triggerMapInverse = bridgeContext.GetResource<Func<string,MethodCallExpression>>();
            var methodCall = triggerMapInverse!(trigger.Trigger);

            // 4. obtain the payload associated with this methodCall
            var payload = bridgeContext.GetResource<object?[]>();

            return new EventExecutionContext(payload!, methodCall);
        }

        public void Handle(object[] rowServerArgs)
        {
            EventExecutionContext dispatcherExecutionData = this.Convert(rowServerArgs);
            ICallbackCoordinatorInternal callbackCoordinator = bridgeContext
                .GetCallbackCoordinatorInternal();
            callbackCoordinator.Dispatch(
                dispatcherExecutionData.MethodCallExpression!,
                Name,
                dispatcherExecutionData.Payload);
        }
        public string Name => nameof(WorkflowCallbackReceiptor<TTargetDelegate>);
    }
}
