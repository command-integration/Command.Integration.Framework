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

using Command.Integration.Core.Bridge.Transformers.DTO;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Utility;
using Stateless;
using System.Linq.Expressions;
using static Command.Integration.Core.Bridge.Transformers.Implementation.WorkflowDomain;

namespace Command.Integration.Core.Bridge.Transformers.EventBase
{

    public abstract class CompositeEventBase<TTargetDelegate>(
        IServiceBridgeContext context,
        string _name)
        : IEventComposite<TTargetDelegate>
        where TTargetDelegate : Delegate
    {
        public ComponentEventBase<TTargetDelegate> this[string componentId]
        {
            get
            {
                return context.GetEventHandler(this,componentId);
            }
        }

        public string Name => _name;

        public CompositeEventBase<TTargetDelegate> Add(string componentId, 
            ComponentEventBase<TTargetDelegate> handler)
        {
            context.AddEventHandler(this, componentId, handler);
            return this;
        }

        public virtual CompositeEventBase<TTargetDelegate> Add(
            Func<StateComponent<TTargetDelegate>> factory)
        {
            throw new NotSupportedException();
        }

        public virtual CompositeEventBase<TTargetDelegate> Add(
            Func<TransitionComponent<TTargetDelegate>>[] transitions)
        {
            throw new NotSupportedException();
        }

        public CompositeEventBase<TTargetDelegate> Configure(
            StateMachine<string,string> machine)
        {
            var eventHandlers = context.GetEventHandlers(this);            
            foreach(ComponentEventBase<TTargetDelegate> child in eventHandlers)
            {
                var handlerData = context.GetEventHandlerData(
                    child.GetType(), child.Name);
                foreach(var datum in handlerData)
                {
                    child.Data = datum;
                    child.Configure(this, machine, context);
                }
            }
            return this;
        }

        // the converter method is used  to idntify the target event handler component
        // together with the payload that goes with it
        // The heirarchical sequence of criterias (decision tree) has the following step 
        //  1.  Only components of the current composite are considered
        //  2.  events are raised according to the sequce
        //      -   departure state is exited,
        //      -   transition events are raised
        //      -   destination state is entered
        public EventExecutionContext Convert(object[] delegateParameters)
        {
            var payloadSize = delegateParameters.Length;

            // 1. identify the transition that the machine is going through.
            var transition = context.GetCurrentTransition();
            var transitionInverseMap = context
                .GetResource<Func<string, MethodCallExpression>>();
            var methodCall = transitionInverseMap!(transition);

            // 2. acquire the transition stage
            var transitionStages = context.GetTransitionStage(transition);

            // 3. identify the state based on the current transition stage
            var transitionStage = (transitionStages.Count>0)
                ? transitionStages.ElementAt(0) : TransitionStage.Completed;

            var stateType = transitionStage switch
            {
                TransitionStage.Exit => methodCall.Object!.Type,

                // note that in this stage we have an internal transition, where
                // sourced == destination
                TransitionStage.Transition => methodCall.Method.ReturnType,

                TransitionStage.Enter => methodCall.Method.ReturnType,

                // for now we assume Transition.Completed (associated with the
                // OnActivate and OnDeactivate events never arises
                TransitionStage.Completed => throw new NotImplementedException(),

                _ => throw new NotSupportedException()
            };

            //  translate into the type-methodcall representation of the machine
            var nMethodArguments = methodCall.Method.GetParameters().Length;

            var transitionType = context.GetTransitionType(transition);
            
            //  compute commponent id
            string componentId = this switch
            {
                StateWNP => StateWithNoPayloadEvents(transitionStage, transitionType),
                StateWP => (payloadSize == 0)
                    ? StateWithNoPayloadEvents(transitionStage, transitionType)
                    : StateWithPayloadEvents(transitionStage, transitionType),
                TransitionWNP => TransitionWithNoPayloadEvents(transitionType),
                TransitionWP => (payloadSize == 0)
                    ? TransitionWithNoPayloadEvents(transitionType)
                    : TransitionWithPayloadEvents(transitionType),
                EntryFromWNP => EntryFromEvents(payloadSize>0),
                EntryFromWP => EntryFromEvents(payloadSize>0),
                _ => throw new NotSupportedException()
            };

            //  recycle transition stage
            transitionStages.Dequeue();
            transitionStages.Enqueue(transitionStage);

            // determine the event payload
            // 1. event has no payload because of its nature eventhough the transition
            //    that has caused it has payload. Such events are handled by action
            //    delegates
            if (delegateParameters.Length == 0 && nMethodArguments > 0)
            {
                // this event doesn't require payload. Since there are, in principle, 2
                // type of such events (OnExit (on the departure state), and
                // OnEntry/OnInternal (on  the destination state) we pass on transition
                // state for the dispatcher to decide which delegate should handle
                // the event
                return new EventExecutionContext(
                    [transitionStage], methodCall, componentId);
            }

            // 2. acquire payload from the context. Note that event may or maynot have
            //    payload depending on the transition. but then the payload obtained
            //    will reflect this.
            var payload = context.GetResource<object?[]>();

            // 3. return to handler the metadata requested
            return new EventExecutionContext(payload!, methodCall, componentId);
        }

        public void Handle(object[] rawArgs)
        {
            //runconver to obtain essential metadata to (1) determine the
            //appropriate component to carryout the dispatch
            var executionContext = Convert(rawArgs);
            var component = context.GetEventHandler(this, executionContext.EventComponentId!);
            component.Handle(context,
                executionContext.MethodCallExpression!,
                executionContext.Payload);
        }

        private string StateWithNoPayloadEvents(TransitionStage transitionStage,
            TransitionType transitionType) 
        {
            return nameof(StateWNP) + transitionStage switch
            {
                TransitionStage.Exit => $".{nameof(StateWNP.OnExit)}",
                TransitionStage.Enter => $".{nameof(StateWNP.OnEntry)}",
                _ => throw new NotSupportedException()
            };
        }
        private string StateWithPayloadEvents(TransitionStage transitionStage,
            TransitionType transitionType)
        {
            return nameof(StateWP) + transitionStage switch
            {
                TransitionStage.Exit => $".{nameof(StateWP.OnExitWP)}",
                TransitionStage.Enter => $".{nameof(StateWP.OnEntryWP)}",
                _ => throw new NotSupportedException()
            };
        }
        private string EntryFromEvents(bool hasPayload)
        {
            return hasPayload switch
            {
                true => $"{nameof(EntryFromWP)}.{nameof(EntryFromWP.OnEntryFromWP)}",
                false => $"{nameof(EntryFromWNP)}.{nameof(EntryFromWNP.OnEntryFrom)}"
            };
        }

        private string TransitionWithNoPayloadEvents(TransitionType transitionType)
        {
            return nameof(TransitionWNP) + transitionType switch
            {
                TransitionType.Internal => $".{nameof(TransitionWNP.OnInternal)}",
                TransitionType.Internal | TransitionType.Guarded 
                    => $".{nameof(TransitionWNP.OnInternalIf)}",
                _ => throw new NotSupportedException()
            };
        }
        private string TransitionWithPayloadEvents(TransitionType transitionType)
        {
            return nameof(TransitionWP) + transitionType switch
            {
                TransitionType.Internal | TransitionType.Payload => 
                    $".{nameof(TransitionWP.OnInternalWP)}",

                TransitionType.Internal | TransitionType.Payload | TransitionType.Guarded
                    => $".{nameof(TransitionWP.OnInternalWPIf)}",
                _ => throw new NotSupportedException()
            };
        }
    }
}
