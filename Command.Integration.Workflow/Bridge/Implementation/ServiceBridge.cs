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
using Command.Integration.Core.Builder;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Utility;
using Command.Integration.Workflow.DTO;
using Command.Integration.Workflow.Utility;
using Stateless;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    public class ServiceBridge(IServiceBridgeContext context)
        : IServiceBridge, IConfigurable
 
    {        
        private readonly ManualResetEvent _resetEvent = new(false);
        private bool _isSignaled = false;
        public void TransitionCompleted(MethodCallExpression transition)
        {
            _isSignaled = true;
            _resetEvent.Set();
        }

        public FSMOutput Process(IDataChannel<FSMInput> channel)
        {

            //// check the provided channel is valid
            //ErrorManagementExtension.Create()
            //    .When(() => channel == null || channel!.Count == 0)
            //    .Notify(ERRORS.EMPTY_COLLECTION, "of FSMInput")
            //    .Throw<InvalidOperationException>();

            string? currentState = null; 
            var terminalHandler = context.GetTerminationHandler();
            
            // get the underlying state machine fired
            IStatelessDriver driver = context.GetStatelessDriver();
            
            while (channel.Count > 0)
            {
                // pull the first FSMInput from the channel and pass it to
                // the fsm input handler
                var fsmInput = channel.Consume(nameof(ServiceBridge));
                IFSMInputHandler inputHandler = context.GetFSMInputHandler();

                if (inputHandler.CreateTrigger(context, fsmInput, out string trigger))
                {
                    _isSignaled = false;

                    if (driver.CanFire(context, trigger))
                    {
                        //_resetEvent.Reset();
                        driver.Trigger(context, trigger);
                    }
                    else
                    {
                        var fsmOutput = terminalHandler.CreateInvalidSequenceTerminal(context, fsmInput!);
                        CurrentState = StartState;
                        return fsmOutput;
                    }

                    //if (!_isSignaled)
                    //{
                    //    throw new InvalidOperationException("Stateless couldn't process an input in a timely manner.");
                    //}

                    currentState = driver.GetCurrentState(context);
                }
                else
                {
                    var fsmOutput = terminalHandler.CreateInvalidTokenOutput(context, fsmInput!);
                    CurrentState = StartState;
                    return fsmOutput;
                }
            }


            // At this (only at this point) we have arrived at a terminal state
            var terminalObject = terminalHandler.CreateTerminalState(context, 
                driver.GetCurrentState(context));
            CurrentState = StartState;
            return terminalObject;
        }


        public virtual void Configure(ConfigurationSetting configSettings)
        {

            // service that provides a unique name across the framework
            var nameService = context.GetNameService();

            // extracting the workflow configuration data
            var data = (WorkflowConfigurationData)configSettings;

            // extract terminal states and store the array into the context
            // for handlers to access them
            var terminalStates = data.TerminalStates;
            context.SetResource(data.TerminalStates);

            // obtain states from state configuration data and create tuples
            // matching them with their names
            var statesAndTypes = ((Type[])[.. data.NonTerminalStates, .. data.TerminalStates])
                .Select(t =>
                {
                    (Type type, string state) = (t, nameService.CreateName(t));
                    return (type, state);
                });

            // create and store the mapping function: Func<Type,string> and
            // Func<string,Type> and store them to context
            CreateMappers(
                (statesAndTypes.Select(item=>KeyValuePair.Create(item.type,item.state)).ToDictionary(),
                statesAndTypes.Select(item=>KeyValuePair.Create(item.state,item.type)).ToDictionary()));



            // obtain MethodCallExpressions from trigger configurations and create
            // tuples matching them with their names
            var triggersAndCalls = data.Triggers.Select(c =>
            {
                (MethodCallExpression call, string trigger) =
                (c, nameService.CreateName(c));
                return (call, trigger);
            });

            // create and store the mapping functions:
            // Func<MethodCallExpression,string> and Func<string,MethodCallExpression>
            CreateMappers<MethodCallExpression>(
                (triggersAndCalls.Select(item=>KeyValuePair.Create(item.call, item.trigger))
                    .ToDictionary(new MethodCallExpressionSemanticComparer()),
                triggersAndCalls.Select(item=>KeyValuePair.Create(item.trigger, item.call)).ToDictionary()));

            // store triggers to the context
            context.SetResource(data.TriggerConfigurations);

            // load required inter fluent-interface, state-machine maps
            var stateMap = context.GetResource<Func<Type, string>>()!;
            var triggerMap = context.GetResource<Func<MethodCallExpression, string>>()!;
            var inverseTriggerMap = context.GetResource<
                Func<string, MethodCallExpression>>()!;

            // CREATING AND CONFIGUR THE STATE-MACHINE INSTANCE UNDERLYING THIS
            // BRIDGE DISTINGUISH THE STATIC STRUCTURAL AND DYNAMIC EVENT
            // CONFIGURATION SEPARATELY AND IN PARALLEL

            // Note: label A is used for static, and B is used for dynamic
            // configurations, no label is used to prepare data for configuration

            // use state map to convert startState(IState type) to its stateless
            // representation
            StartState = stateMap(data.StartState);
            //  A1. Create the state machine configured with its start state
            //  and store it to service bridge context for event configuration handler
            //  to work on it
            CurrentState = StartState;
            var machine = new StateMachine<string, string>(() => CurrentState, s => CurrentState = s);

            //  store machine for handlers to get access to it
            context.SetResource(machine);

            context.SetModuleName(data.ModuleName);
            //  B4. create transition metadata to use for event sequence management.
            //      Note: event sequence is the steps stateless undertake in response to
            //      a trigger being fired. (1) The current state is exited (firing 
            //      up the exit set of events). (2) transition is undertaken (firing
            //      up the internal transition set of events). (3) the next state is
            //      entered (firing up the enter set of events. Each of this steps could
            //      remain unobserved if no event is configured in the stage.
            //      The transition metadata represents this decision making information

            var transitionFilter = context.GetReentryTransitionFilter();

            // Set the global event callbacks
            machine.OnTransitioned(transitionFilter.OnTransitioned);
            machine.OnTransitionCompleted(transitionFilter.OnTransitionCompleted);

            // Set the transition event callbacks
            foreach (var transition in data.TriggerConfigurations)
            {
                // identify states associated with the transition
                var trigger = triggerMap(transition.Trigger);
                var departureState = stateMap(transition.Trigger.Object!.Type)!;
                var destinationState = stateMap(transition.Trigger.Method.ReturnType);


                // determine the transition type:
                var transitionType = WorkflowBridgeHelpers.ComputeTransitionType(transition);

                // configure the transition
                Action apply = transitionType switch
                {
                    TransitionType.Regular => () =>
                    {
                        machine.Configure(departureState)
                            .Permit(trigger, destinationState);
                        machine.Configure(destinationState)
                            .OnEntryFrom(trigger, transitionFilter.OnEntryFrom);
                        
                    },

                    TransitionType.Regular | TransitionType.Guarded => () =>
                    {
                        machine.Configure(departureState)
                            .PermitIf(trigger, destinationState, transition.Guard!);
                        machine.Configure(destinationState)
                            .OnEntryFrom(trigger, transitionFilter.OnEntryFrom);
                    },

                    TransitionType.Internal => () =>
                    {
                        machine.Configure(departureState).PermitReentry(trigger);
                        var subStates = data.StateConfigurations
                            .Where(c => c.SubStateOf
                                == transition.Trigger.Method.ReturnType)
                            .Select(c=>stateMap(c.State));
                        if (subStates.Any())
                        {
                            foreach(var subState in subStates)
                            {
                                machine.Configure(subState).PermitReentry(trigger);
                            }
                        }
                    },

                    TransitionType.Internal | TransitionType.Guarded => () =>
                    {
                        machine.Configure(departureState).PermitReentryIf(trigger);

                        var subStates = data.StateConfigurations
                            .Where(c => c.SubStateOf
                                == transition.Trigger.Method.ReturnType)
                            .Select(c => stateMap(c.State));
                        if (subStates.Any())
                        {
                            foreach (var subState in subStates)
                            {
                                machine.Configure(subState).PermitReentryIf(trigger);
                            }
                        }
                    },

                    _ => throw new NotSupportedException()

                };
                apply();
            }

            // configure state events
            foreach (var stateConfigurationData in data.StateConfigurations)
            {
                // convert state representation from fluent to stateless
                var state = stateMap(stateConfigurationData.State);
                machine.Configure(state)
                    .OnActivate(transitionFilter.OnActivate)
                    .OnDeactivate(transitionFilter.OnDeactivate)
                    .OnExit(transitionFilter.OnExit)
                    .OnEntry(transitionFilter.OnEntry);

                //  A2. if the subState of another state
                if (stateConfigurationData.SubStateOf != null)
                {
                    string subState = stateMap(stateConfigurationData.SubStateOf);
                    machine.Configure(state).SubstateOf(subState);
                }

            }

            //  B9. Finally some utility call backs to this workflow
            ICallbackCoordinator coordinator = context.GetCallbackCoordinator();

            //  B10. hook the transition completed callback for regular transitions
            coordinator.Subscribe<
                WorkflowDomain.OnTransitionCompleted,
                Action<MethodCallExpression>, 
                ServiceBridge>(t => t.TransitionCompleted, b=>b.TransitionCompleted, this);
        }

        private void CreateMappers<TData>(
            (Dictionary<TData,string>, Dictionary<string,TData>) dataNameTuples)
            where TData : notnull
        {
            //  1.  create the direct mapping dictionary, construct a mapping
            //      function and store it to the context
            (var directMap, var inverseMap) = dataNameTuples;
            context.SetResource(
                BridgeHelpers
                .CreateMapper(directMap));

            //  2.  create the inverse mapping dictionary, construct a mapping
            //      function and store it to the context
            context.SetResource(
                BridgeHelpers
                .CreateMapper(inverseMap));
        }

        private string StartState { get; set; }
        private string CurrentState { get; set; }
    }
}
