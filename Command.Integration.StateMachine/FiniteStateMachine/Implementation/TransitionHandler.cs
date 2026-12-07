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

using Command.Integration.Core.Bridge.Callback;
using Command.Integration.StateMachine.DTO;
using System.Linq.Expressions;

namespace Command.Integration.StateMachine.FiniteStateMachine.Implementation
{
    internal class TransitionHandler
        : ITransitionHandler
    {
        public bool CanFire(IStateMachineContext context,
            MethodCallExpression trigger, object?[] payload)
        {
            var data = context.GetMachineData()
                ?? throw new InvalidOperationException(
                "No data. Make sure Reset is called before any operations on " +
                $"{nameof(IStateMachine)}.");

            return (data.CurrentState == trigger.Object!.Type) &&
                ((data.Guard == null && !data.Transitions.ContainsKey(trigger))
                || (data.Guard != null && !data.Transitions.ContainsKey(trigger)
                    && data.Guard!())
                || (data.Guard != null && data.Transitions.ContainsKey(trigger)
                    && data.Guard!() && data.Transitions[trigger](payload))
                || (data.Guard == null && data.Transitions.ContainsKey(trigger)
                    && data.Transitions[trigger](payload)));
        }

        public void Fire(IStateMachineContext context, 
            MethodCallExpression trigger, object?[] payload)
        {
            if (!CanFire(context, trigger, payload))
            {
                throw new InvalidOperationException(
                    $"There is a guard prohibiting the transition {trigger.Method}.");
            }

            // Executing the transition cycle
            var data = context.GetMachineData()
                ?? throw new InvalidOperationException(
                "No data. Make sure Reset is called before any operations on " +
                $"{nameof(IStateMachine)}.");

            var departureState = trigger.Object!.Type;
            var destinationState = trigger.Method.ReturnType;
            ICallbackCoordinatorInternal callbackCoordinator = context.GetCallbackCoordinator();

            // if transition is internal we need to raise only OnInternal event
            // note that we rely on CanFire make sure that departure state is
            // one of the ancestor (with respect to SubState relation) of the
            // current state. An internal transition doesn't cause the current
            // state to change. If transition is not internal then currentState
            // and trigger.Object.Type are equal
            if(trigger.Object!.Type == trigger.Method.ReturnType)
            {

                // raise internal transition event
                var onInternalElement = new WorkflowDomain.OnInternal();
                callbackCoordinator.Dispatch(
                    onInternalElement.Event(TransitionEventType.OnInternal, trigger)(),
                    onInternalElement.Payload(payload)());
            } 
            else
            {
                // complete transition cycle events should be raised and  
                // current state changes to trigger.Method.ReturnType
                var onExitElement = new WorkflowDomain.OnExit();
                var onEntryFromElement = new WorkflowDomain.OnEntryFrom();
                var onEntryElement = new WorkflowDomain.OnEntry();
                var onTransitionedElement = new WorkflowDomain.OnTransitioned();
                IStateEventRouter router = context.GetStateEventRouter();

                //  1. Exit from departure state
                callbackCoordinator.Dispatch(
                    onExitElement.Event(StateEventType.OnExit)(),
                    onExitElement.Payload(router)());

                //  2. change current state
                data.CurrentState = destinationState;
                context.SetMachineData(data);

                //  3. raise OnTransitionedEvent
                callbackCoordinator.Dispatch(
                    onTransitionedElement.Event(TransitionEventType.OnTransitioned, trigger)(),
                    onTransitionedElement.Payload([trigger])());

                //  3. raise OnEntryFrom event
                callbackCoordinator.Dispatch(
                    onEntryFromElement.Event(TransitionEventType.OnEntryFrom, trigger)(),
                    onTransitionedElement.Payload(payload)());

                //  5. raise entry events
                callbackCoordinator.Dispatch(
                    onEntryElement.Event(StateEventType.OnEntry)(),
                    onEntryElement.Payload(router)());
            }

            // always raise transition completed event
            var onTransitionCompletedElement = new WorkflowDomain.OnTransitionCompleted();
            callbackCoordinator.Dispatch(
                onTransitionCompletedElement.Event(TransitionEventType.OnTransitionCompleted, trigger)(),
                onTransitionCompletedElement.Payload([trigger])());
        }
    }
}
