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
using Command.Integration.Workflow.Utility;
using Command.Integration.Workflow.DTO;
using ErrorManagement;
using Stateless;
using System.Linq.Expressions;
using static Command.Integration.Workflow.Bridge.Implementation.WorkflowDomain;
using Command.Integration.Core.Utility;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    public class ServiceBridge(IServiceBridgeContext context)
        : IServiceBridge, IConfigurable
 
    {        
        private readonly ManualResetEvent _resetEvent = new(false);
        private bool _isSignaled = false;
        public void TransitionCompleted(MachineTransition transition)
        {
            _isSignaled = true;
            _resetEvent.Set();
        }
        
        public void InternalTransition()
        {
            _isSignaled = true;
            _resetEvent.Set();
        }
        public FSMOutput Process(IDataChannel<FSMInput> channel)
        {

            // check the provided channel is valid
            ErrorManagementExtension.Create()
                .When(() => channel == null || channel!.Count == 0)
                .Notify(ERRORS.EMPTY_COLLECTION, "of FSMInput")
                .Throw<InvalidOperationException>();

            string? currentState = null; 
            var terminalHandler = context.GetTerminationHandler();
            
            while (channel.Count > 0)
            {
                // pull the first FSMInput from the channel and pass it to
                // the fsm input handler
                var fsmInput = channel.Consume(nameof(ServiceBridge));
                IFSMInputHandler inputHandler = context.GetFSMInputHandler();

                if (inputHandler.CreateTrigger(context, fsmInput, out string trigger))
                {
                    _isSignaled = false;

                    // get the underlying state machine fired
                    IStatelessDriver driver = context.GetStatelessDriver();
                    if (driver.CanFire(context, trigger))
                    {
                        //_resetEvent.Reset();
                        driver.Trigger(context, trigger);
                    }
                    else
                    {
                        return terminalHandler.CreateInvalidSequenceTerminal(context, fsmInput!);
                    }

                    //if (!_isSignaled)
                    //{
                    //    throw new InvalidOperationException("Stateless couldn't process an input in a timely manner.");
                    //}

                    currentState = driver.GetCurrentState(context);
                }
                else
                {
                    return terminalHandler.CreateInvalidTokenOutput(context, fsmInput!);
                }
            }

            
            // At this (only at this point) we have arived at a terminal state
            return terminalHandler.CreateTerminalState(context, currentState);
        }


        public virtual void Configure(ConfigurationSetting configSettings)
        {

            // service that provides a unique name accross the frameowrk
            var nameService = context.GetNameService();

            // extracting the workflow configuration data
            var data = (WorkflowConfigurationData)configSettings;

            // exteract terminal states and store the array into the context
            // for handlers to access them
            var terminalStates = data.TerminalStates;
            context.SetResource(data.TerminalStates);

            // obtain states from stateconfiguration data and create tuples
            // matching them with their names
            var statesAndTypes = ((Type[])[.. data.NonTerminalStates, .. data.TerminalStates])
                .Select(t =>
                {
                    (Type type, string state) = (t, nameService.CreateName(t));
                    return (type, state);
                });

            // create and store the mapping function: Func<Type,string> and
            // Func<string,Type> and store them to context
            CreateMappers(statesAndTypes);

            // obtain MethodCallExpressions from triggerconfigurations and create
            // tuples matching them with their names
            var triggersAndCalls = data.Triggers.Select(c =>
            {
                (MethodCallExpression call, string trigger) =
                (c, nameService.CreateName(c));
                return (call, trigger);
            });

            // create and store the mapping functions:
            // Func<MethodCallExpression,string> and Func<string,MethodCallExpression>
            CreateMappers(triggersAndCalls);

            // store triggers to the context
            context.SetResource(data.TriggerConfigurations);

            // load required inter fluent-interface, state-machine maps
            var stateMap = context.GetResource<Func<Type, string>>()!;
            var triggerMap = context.GetResource<Func<MethodCallExpression, string>>();
            var inverseTriggerMap = context.GetResource<
                Func<string, MethodCallExpression>>()!;

            // CREATING AND CONFIGUR THE STATE-MACHINE INSTANCE UNDERLYING THIS
            // BRIDGE DISTINGUISH THE STATIC STRUCTURAL AND DYNAMIC EVENT
            // CONFIGURATION SEPARATELY AND IN PARALLEL

            // Note: label A is used for static, and B is used for dynamic
            // configurations, no label is used to prepare data for configuration

            // use state map to convert startState(IState type) to its stateless
            // representation
            var startState = stateMap(data.StartState);

            //  A1. Create the state machine configured with its start statestore
            //  to state for event configuration handler to work on it
            var machine = new StateMachine<string, string>(startState);

            //  store machine for handlers to get access to it
            context.SetResource(machine);

            //  B1. acquire the event configuration handler responsible for dynamic
            //  wiring up client defined callbacks to stateless events
            var eventConfigurationHandler = context.GetEventConfigurationHandler();

            //  B2. configure OnTransitioned callback, 
            if (data.OnTransitioned != null)
            {
                var sink = context.GetConfigurationEvent<OnTransitioned>();
                eventConfigurationHandler.Configure(context, sink);
            }

            //  B3. configure OnTransitionCompleted callback, since the service bridge
            //      is hooking a callback we always need the callback to be available
            var transitionCompletedSink = context
                .GetConfigurationEvent<OnTransitionCompleted>();
            eventConfigurationHandler.Configure(context, transitionCompletedSink);

            //  B4. create transition metadata to use for event sequence management.
            //      Note: event sequence is the steps stateless undertake in response to
            //      a trigger being fired. (1) The current state is exited (firing 
            //      up the exit set of events). (2) transition is undertaken (firing
            //      up the internal tranision set of events). (3) the next state is
            //      entered (firing up the enter set of events. Each of this steps could
            //      remain unobserved if no event is configured in the stage.
            //      The transition metadata represents this decision making information

            //  remember states that have been statically configured (events common for
            //  all transitions should be configured once
            var visitedDepartureStates = new List<Type>();
            var visitedDestinationStates = new List<Type>();
            foreach(var trigger in data.TriggerConfigurations)
            {
                // identify states associated with the transition
                var departureConfig = data.StateConfigurations.SingleOrDefault(
                    s => s.State == trigger.Trigger.Object!.Type)!;

                // identify substates of the departure state
                Type[] substates = [..data.StateConfigurations
                    .Where(config => config.SubstateOf == departureConfig.State)
                    .Select(config => config.State)];

                // identify the destination of the transition
                var destinationConfig = data.StateConfigurations.SingleOrDefault(
                    s => s.State == trigger.Trigger.Method.ReturnType)!;

                // determine the transition type:
                var transitionType = WorkflowBridgeHelpers.ComputeTransitionType(trigger);

                /// TODO: elaborate on a guard evaluation mechanism

                //  determine if tranistion is regular and there are exit events
                //  configured for the departure state exit
                var hasExitStage = (transitionType & TransitionType.Regular)
                    == TransitionType.Regular
                    && (!substates.Contains(destinationConfig.State))
                    && (departureConfig.OnExit  || departureConfig.OnExitWP);

                //  determine if transition is internal and there are internal events
                //  configured for the transition
                var hasTransitionStage = (transitionType & TransitionType.Internal)
                    == TransitionType.Internal
                    && (trigger.OnTransition || trigger.OnTransitionWP);


                //  determine if transition is regular and there are entry events
                //  configured for the destination state
                var hasEnterStage = (transitionType & TransitionType.Regular)
                    == TransitionType.Regular

                    ///TODO: the exclusion should also contain ansestors of substate relation
                    && departureConfig.SubstateOf != destinationConfig.State
                    && (destinationConfig.OnEntry || destinationConfig.OnEntryWP
                        || destinationConfig.OnEntryFrom.Any() 
                        || destinationConfig.OnEntryFromWP.Any());

                var hasPayload = (transitionType & TransitionType.Payload)
                    == TransitionType.Payload;

                //  use a queue to represent the current transition stage:
                //  The composite Converter move to next stage
                //  by dequeueing the current stage and enqueueing it
                Queue<TransitionStage> transitionStageQueue = [];
                if (hasExitStage)
                {
                    transitionStageQueue.Enqueue(TransitionStage.Exit);
                    if(!visitedDepartureStates.Contains(departureConfig.State))
                    {
                        ConfigureDepartureState(
                        eventConfigurationHandler,
                            departureConfig,
                            stateMap(departureConfig.State),
                            hasPayload);
                        visitedDepartureStates.Add(departureConfig.State);
                    }
                }
                if (hasTransitionStage)
                {
                    transitionStageQueue.Enqueue(TransitionStage.Transition);
                    ConfigureTransition(stateMap!(destinationConfig.State), 
                        triggerMap!(trigger.Trigger), trigger, 
                        destinationConfig, transitionType);
                }
                if (hasEnterStage)
                {
                    transitionStageQueue.Enqueue(TransitionStage.Enter);
                    if(!visitedDestinationStates.Contains(destinationConfig.State))
                    {
                        ConfigureDestinationStates(
                            eventConfigurationHandler,
                            destinationConfig, stateMap(destinationConfig.State));
                        visitedDestinationStates.Add(destinationConfig.State);
                    }
                }

                //  store the metadata to context
                var transition = triggerMap!(trigger.Trigger);
                context.SetTransitionMetadata(transition, transitionType, transitionStageQueue);

                //  configure the state machine with the trigger
                var machineStateConfiguration = machine.Configure(stateMap(departureConfig.State));

                if(transitionType == (TransitionType.Regular | TransitionType.Guarded))
                {
                    machineStateConfiguration.PermitIf(
                        triggerMap(trigger.Trigger),
                        stateMap(destinationConfig.State),
                        new Tuple<Func<bool>, string>(trigger.Guard,string.Empty));
                }
                else if(transitionType == TransitionType.Regular)
                {
                    machineStateConfiguration.Permit(
                        triggerMap(trigger.Trigger),
                        stateMap(destinationConfig.State));
                }
            }
            foreach (var stateConfigurationData in data.StateConfigurations)
            {
                // convert state representation from fluent to stateless
                var state = stateMap(stateConfigurationData.State);

                //  A2. if the substate of another state
                if (stateConfigurationData.SubstateOf != null)
                {
                    string substate = stateMap(stateConfigurationData.SubstateOf);
                    machine.Configure(state).SubstateOf(substate);
                }

            }

            //  B8. all posiible events are accounted for. Time to actually configure them
            eventConfigurationHandler.Configure(context, context.GetStateWNPComposite());
            eventConfigurationHandler.Configure(context, context.GetStateWPComposite());
            eventConfigurationHandler.Configure(context, context.GetTransitionWNPComposite());
            eventConfigurationHandler.Configure(context, context.GetTransitionWPComposite());
            eventConfigurationHandler.Configure(context, context.GetEntryFromWNPComposite());
            eventConfigurationHandler.Configure(context, context.GetEntryFromWPComposite());

            //  B9. Finally some utility call backs to this workflow
            ICallbackCoordinator coordinator = context.GetCallbackCoordinator();

            //  B10. hook the transition completed callback for regular transitions
            coordinator.Subscribe<Action<MachineTransition>>(
                WorkflowDomain.OnTransitionCompleted.EVENT_NAME,
                WorkflowDomain.TransitionCompleted, 
                this.TransitionCompleted);

            ////  B11. hook the respective internal transitions for reentrant transitions
            //List<MethodCallExpression> reentrantTransitions = [..data.TriggerConfigurations
            //    .Where(t=>t.Trigger.Object!.Type == t.Trigger.Method.ReturnType)
            //    .Select(t=>t.Trigger)];
            //coordinator.Subscribe<Action>(
            //    WorkflowDomain.TransitionWNP.OnInternal.EVENT_NAME,
            //    WorkflowDomain.TransitionLess,
            //    this.InternalTransition);
            //reentrantTransitions.ForEach(t=>coordinator.Subscribe(t,InternalTransition));
        }

        private void ConfigureTransition(string state, string transition, 
            TriggerConfigurationData trigger, 
            StateConfigurationData destinationConfig, TransitionType transitionType)
        {
            Action apply = transitionType switch
            {
                TransitionType.Regular => () => context.GetEntryFromWNPComposite()
                    .Add([() => new EntryFromWNP.OnEntryFrom(state, transition)]),

                TransitionType.Regular | TransitionType.Payload => () =>
                    context.GetEntryFromWPComposite().Add([()=>
                        new EntryFromWP.OnEntryFromWP(state,transition)]),

                TransitionType.Internal => () => context.GetTransitionWNPComposite()
                    .Add([() => new TransitionWNP.OnInternal(state,transition)]),

                TransitionType.Internal | TransitionType.Payload => () =>
                    context.GetTransitionWPComposite().Add([()=>
                        new TransitionWP.OnInternalWP(state,transition)]),

                TransitionType.Internal | TransitionType.Guarded  => () =>
                {
                    if(trigger.GuardWP != null)
                    {
                        context.GetStateWNPComposite().Add([() => new TransitionWNP
                            .OnInternalIf(state,transition,trigger.GuardWP!)]);
                    }
                },

                TransitionType.Internal | TransitionType.Guarded 
                    | TransitionType.Payload => () =>
                {
                    if (trigger.GuardWP != null)
                    {
                        context.GetTransitionWPComposite().Add([
                            ()=>new TransitionWP.OnInternalWPIf(
                                state,transition, trigger.GuardWP!)]); 
                    }
                },

                _ => throw new NotSupportedException()
            };
            apply();
        }

        private void ConfigureDepartureState(
            IEventConfigurationHandler eventConfigurationHandler,
            StateConfigurationData stateConfigurationData,
            string state, bool hasPayload)
        {
            var stateWNP = context.GetStateWNPComposite();
            var stateWP = context.GetStateWPComposite();

            if (stateConfigurationData.OnActivate)
            {
                stateWNP.Add(() => new StateWNP.OnActivate(state));
            }
            if (stateConfigurationData.OnDeactivate)
            {
                stateWNP.Add(() => new StateWNP.OnDeactivate(state));
            }
            if (stateConfigurationData.OnExit)
            {
                if (hasPayload)
                {
                    stateWP.Add(() => new StateWP.OnExitWP(state));
                }
                else
                {
                    stateWNP.Add(() => new StateWNP.OnExit(state));
                }
            }
        }

        private void ConfigureDestinationStates(
            IEventConfigurationHandler eventConfigurationHandler,
            StateConfigurationData stateConfigurationData,
            string state)
        {
            var stateWNP = context.GetStateWNPComposite();
            var stateWP = context.GetStateWPComposite();
            if (stateConfigurationData.OnEntry)
            {
                stateWNP.Add(() => new StateWNP.OnEntry(state));
            }
            if (stateConfigurationData.OnEntryWP)
            {
                stateWP.Add(() => new StateWP.OnEntryWP(state));
            }
        }

        private void CreateMappers<TData>(
            IEnumerable<(TData data, string name)> dataNameTuples)
            where TData : notnull
        {
            //  1.  create the direct mapping dictionary, construct a mapping
            //      function and store it to the context
            var directMap = dataNameTuples.
                Select(s => KeyValuePair.Create(s.data, s.name))
                .ToDictionary();
            context.SetResource(
                BridgeHelpers
                .CreateMapper(directMap));

            //  2.  create the inverse mapping dictionary, construct a mapping
            //      function and store it to the context
            Dictionary<string, TData> inverseMap = dataNameTuples.
                Select(s => KeyValuePair.Create(s.name, s.data))
                .ToDictionary();
            context.SetResource(
                BridgeHelpers
                .CreateMapper(inverseMap));
        }
    }
}
