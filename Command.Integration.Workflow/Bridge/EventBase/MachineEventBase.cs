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
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.DTO;
using ErrorManagement;

namespace Command.Integration.Workflow.Bridge.EventBase
{
    public abstract class MachineEventBase<TTargetDelegate>(
        IServiceBridgeContext bridgeContext,
        IEventSinkSource<TTargetDelegate> @event)
        : IEventSinkSource<TTargetDelegate>
        where TTargetDelegate: Delegate
    {
        public virtual string Name => @event.Name;

        public virtual EventExecutionContext Convert(object[] argumentList)
        {
            // we know this represents one of the OnTransitioned and
            // OnTransitionCompleted in accordance to the general schema the
            // MethodCallExpression varies with what transition is at work.
            // We need this events to be presented as by any callback with
            // string payload (string being the name of the MethodCallExpression.
            // to attain the desired result we shall substitute MethodCall with
            // GetTrigger

            // 2. make sure this is state machine event call
            ErrorManagementExtension.Create()
                .When(() => typeof(TTargetDelegate)
                    != typeof(Action<MachineTransition>))
                .Notify(ERRORS.SHOULD_BE_OF_TYPE, "generic argument",
                    nameof(TTargetDelegate), typeof(Action).GetFullName())
                .Throw<InvalidOperationException>();

            // 3. create the expected payload
            var transition = (MachineTransition)argumentList[0];
            object?[] payload = [transition];
            
            // 4. create the expected methodcall
            var methodCall = WorkflowDomain.TransitionCompleted;
            return new EventExecutionContext(payload!, methodCall);
        }

        public void Handle(object[] rawArgs)
        {
            //  extract dispatcher metadata and payload
            EventExecutionContext dispatcherExecutionData = Convert(rawArgs);
            ICallbackCoordinatorInternal callbackCoordinator = bridgeContext
                .GetCallbackCoordinatorInternal();

            //  dispatch
            callbackCoordinator.Dispatch(
                dispatcherExecutionData.MethodCallExpression,
                Name,
                dispatcherExecutionData.Payload);
        }

        public string GetTrigger(MachineTransition transition)
        {
            return transition.Trigger;
        }
    }
}
