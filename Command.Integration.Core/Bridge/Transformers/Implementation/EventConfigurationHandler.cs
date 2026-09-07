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

using Castle.Components.DictionaryAdapter.Xml;
using Command.Integration.Core.Bridge.Transformers.DTO;
using Command.Integration.Core.Bridge.Transformers.EventBase;
using ErrorManagement;
using Stateless;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{

    // The event we are trying to configure on the stateless state machine
    // can be one of the four kinds
    //  1.  state-machine specific one of
    //      - OnTransitioned
    //      - OnTransitionCompleted
    //  2.  state specific and without transition detail one of
    //      - OnEntry or OnExit,
    //      - OnActivate of Deactivate
    //      - know that TSourceDelegate has exactly the same set of arguments
    //  3.  state specific with detail information of the transition that was
    //      taken to raise the event, one of:
    //      - OnEntry(string t) or OnExit(string t)
    //  4.  transition specific events, one of
    //      - OnEntryFrom(string t)      


    internal class EventConfigurationHandler
        : IEventConfigurationHandler
    {
        public void Configure<TTargetDelegate>(
            IServiceBridgeContext context,
            IEventSinkSource<TTargetDelegate> @event)
            where TTargetDelegate : Delegate
        {
            var stateMachine = context.GetResource<StateMachine<string,string>>();
            Action configurationAction = @event switch
            {
                WorkflowDomain.OnTransitioned entryEvent => () => 
                {
                    context
                        .GetConfigurationHandler<Action<Action<MachineTransition>>>()
                        .Select<StateMachine<string, string>>(sm => sm.OnTransitioned)
                        .Map("onTransitionAction", entryEvent)
                        .Execute(stateMachine, ("onTransitionAction", typeof(Action<MachineTransition>), entryEvent));
                },
                
                WorkflowDomain.OnTransitionCompleted entryEvent => () =>
                {
                    context
                        .GetConfigurationHandler<Action<Action<MachineTransition>>>()
                        .Select<StateMachine<string, string>>(sm => sm.OnTransitionCompleted)
                        .Map("onTransitionAction", entryEvent)
                        .Execute(stateMachine, ("onTransitionAction",
                            typeof(Action<MachineTransition>), entryEvent));
                },
                
                WorkflowDomain.StateWNP stateEvent => () => 
                    stateEvent.Configure(stateMachine!),
                
                WorkflowDomain.StateWP stateEvent => () => 
                    stateEvent.Configure(stateMachine!),
                
                WorkflowDomain.EntryFromWNP transitionEvent => () => 
                    transitionEvent.Configure(stateMachine!),
                
                WorkflowDomain.EntryFromWP transitionEvent => () => 
                    transitionEvent.Configure(stateMachine!),
                
                WorkflowDomain.TransitionWNP transitionEvent => () => 
                    transitionEvent.Configure(stateMachine!),

                WorkflowDomain.TransitionWP transitionEvent => () => 
                    transitionEvent.Configure(stateMachine!),

                _ => throw new NotSupportedException(
                    $"{@event.GetType().GetFullName()} is not supported.")
            };
            configurationAction.DynamicInvoke();
        }
    }
}
