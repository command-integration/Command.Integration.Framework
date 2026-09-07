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

using Command.Integration.Core.Bridge.Transformers.EventBase;
using Command.Integration.Core.Extensions;
using Stateless;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{
    public abstract class WorkflowDomain
        : Domain
    {
        public static MethodCallExpression TransitionCompleted { get; } =
            ((Expression<Func<
                OnTransitionCompleted,
                Func<MachineTransition, string>>>)(t => t.GetTrigger))
                    .SelectMethodExpression();

        public sealed class OnTransitioned
            : MachineEventBase<Action<MachineTransition>>
        {
            public const string EVENT_NAME = nameof(OnTransitioned);

            public OnTransitioned(
                IServiceBridgeContext bridgeContext,
                IEventSinkSource<Action<MachineTransition>> @event)
                : base(bridgeContext, @event) { }

            public override string Name => EVENT_NAME;
        }

        public sealed class OnTransitionCompleted
            : MachineEventBase<Action<MachineTransition>>
        {
            public const string EVENT_NAME = nameof(OnTransitionCompleted);

            public OnTransitionCompleted(
                IServiceBridgeContext bridgeContext,
                IEventSinkSource<Action<MachineTransition>> @event)
                : base(bridgeContext, @event) { }

            public override string Name => EVENT_NAME;
        }

        public sealed class StateWNP : CompositeEventBase<Action>
        {
            private readonly IEventSinkSource<Action> @event;

            public StateWNP(
                IServiceBridgeContext context,
                IEventSinkSource<Action> @event)
                : base(context, nameof(StateWNP))
            {
                this.@event = @event;
            }

            public override StateWNP Add(
                Func<StateComponent<Action>> factory)
            {
                var component = factory();
                Add(component.Name, component);
                return this;
            }
            public sealed class OnActivate
                : StateComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(StateWNP)}.{nameof(OnActivate)}";

                public OnActivate(string state)
                    : base(state, EVENT_NAME) { }

                public override void Configure(
                    IEventComposite<Action> composite,
                    StateMachine<string, string> machine,
                    IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        Action, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnActivate)
                        .Map("activateAction", composite)
                        .Create(stateConfiguration,
                            ("activateAction", typeof(Action), composite));
                }
            }

            public sealed class OnDeactivate
                : StateComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(StateWNP)}.{nameof(OnDeactivate)}";

                public OnDeactivate(string state)
                    : base(state, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action> composite,
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        Action, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnDeactivate)
                        .Map("deactivateAction", composite)
                        .Create(stateConfiguration,
                            ("deactivateAction", typeof(Action), composite));
                }
            }

            public sealed class OnEntry
                : StateComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(StateWNP)}.{nameof(OnEntry)}";

                public OnEntry(string state)
                    : base(state, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action> composite,
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        Action, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnEntry)
                        .Map("entryAction", composite)
                        .Create(stateConfiguration,
                            ("entryAction", typeof(Action), composite));
                }
            }

            public sealed class OnExit
                : StateComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(StateWNP)}.{nameof(OnExit)}";

                public OnExit(string state)
                : base(state, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action> composite,
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        Action, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnExit)
                        .Map("exitAction", composite)
                        .Create(stateConfiguration,
                            ("exitAction", typeof(Action), composite));
                }
            }
        }
        public sealed class StateWP : CompositeEventBase<Action<MachineTransition>>
        {
            private readonly IEventSinkSource<Action<MachineTransition>> @event;

            public StateWP(
                IServiceBridgeContext context,
                IEventSinkSource<Action<MachineTransition>> @event)
                :base(context, $"{nameof(StateWP)}.{nameof(StateWP)}")
            {
                this.@event = @event;
            }

            public override StateWP Add(
                Func<StateComponent<Action<MachineTransition>>> factory)
            {
                var component = factory();
                Add(component.Name, component);
                return this;
            }

            public sealed class OnEntryWP
                : StateComponent<Action<MachineTransition>>
            {
                public const string EVENT_NAME = $"{nameof(StateWP)}.{nameof(OnEntryWP)}";

                public OnEntryWP(string state)
                    : base(state, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action<MachineTransition>> composite, 
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        Action<MachineTransition>, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnEntry)
                        .Map("entryAction", composite)
                        .Create(stateConfiguration,
                            ("entryAction", typeof(Action<MachineTransition>), composite));
                }
            }

            public sealed class OnExitWP
                : StateComponent<Action<MachineTransition>>
            {
                public const string EVENT_NAME = $"{nameof(StateWP)}.{nameof(OnExitWP)}";

                public OnExitWP(string state)
                    : base(state, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action<MachineTransition>> composite, 
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        Action<MachineTransition>, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnExit)
                        .Map("exitAction", composite)
                        .Create(stateConfiguration,
                            ("exitAction", typeof(Action<MachineTransition>), composite));
                }
            }
        }

        public sealed class EntryFromWNP(IServiceBridgeContext context)
            : CompositeEventBase<Action>(context, nameof(EntryFromWNP))
        {
            public override EntryFromWNP Add(Func<TransitionComponent<Action>>[] transitions)
            {
                for (int i = 0; i < transitions.Length; i++)
                {
                    var factory = transitions[i];
                    var component = factory();
                    Add(component.Name, component);
                }
                return this;
            }

            public sealed class OnEntryFrom
                : TransitionComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(EntryFromWNP)}.{nameof(OnEntryFrom)}";

                public OnEntryFrom(string state, string transition)
                    : base(state, transition, EVENT_NAME)
                { }

                public override void Configure(
                    IEventComposite<Action> composite,
                    StateMachine<string, string> machine,
                    IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        string, Action, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnEntryFrom)
                        .Map<string, EntryFromWNP.OnEntryFrom>(
                            "trigger", e => e.Transition)
                        .Map("entryAction", composite)
                        .Create(stateConfiguration,
                            ("trigger", typeof(string), this),
                            ("entryAction", typeof(Action), composite));
                }
            }
        }

        public sealed class EntryFromWP(IServiceBridgeContext context)
            : CompositeEventBase<Action<MachineTransition>>(context, nameof(EntryFromWP))
        {
            public override EntryFromWP Add(
                Func<TransitionComponent<Action<MachineTransition>>>[] factories)
            {
                for(int i=0; i<factories.Length;i++)
                {
                    var factory = factories[i];
                    var component = factory();
                    Add(component.Name, component);
                }
                return this;
            }

            public sealed class OnEntryFromWP
                : TransitionComponent<Action<MachineTransition>>
            {
                public const string EVENT_NAME = $"{nameof(EntryFromWP)}.{nameof(OnEntryFromWP)}";

                public OnEntryFromWP(string state, string transition)
                    : base(state, transition, EVENT_NAME)
                { }

                public override void Configure(
                    IEventComposite<Action<MachineTransition>> composite,
                    StateMachine<string, string> machine,
                    IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        string, Action<MachineTransition>, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.OnEntryFrom)
                        .Map<string, EntryFromWP.OnEntryFromWP>(
                            "trigger", e => e.Transition)
                        .Map("entryAction", composite)
                        .Create(stateConfiguration,
                            ("trigger", typeof(string), this),
                            ("entryAction", typeof(Action<MachineTransition>), composite));
                }
            }
        }

        public sealed class TransitionWNP(IServiceBridgeContext context)
            : CompositeEventBase<Action>(context,nameof(TransitionWNP))
        {
            public override TransitionWNP Add(
                Func<TransitionComponent<Action>>[] transitions)
            {
                for (int i = 0; i < transitions.Length; i++)
                {
                    var component = transitions[i]();
                    Add(component.Name, component);
                }
                return this;
            }

            public sealed class OnInternal
                : TransitionComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(TransitionWNP)}.{nameof(OnInternal)}";

                public OnInternal(string state, string transition)
                    : base(state, transition, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action> composite, 
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        string, Action, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.InternalTransition)
                        .Map<string, WorkflowDomain.TransitionWNP.OnInternal>(
                            "trigger", e => e.Transition)
                        .Map("internalAction", composite)
                        .Create(stateConfiguration,
                            ("trigger", typeof(string), this),
                            ("internalAction", typeof(Action), composite));
                }
            }

            public sealed class OnInternalIf
                : GuardedTransitionComponent<Action>
            {
                public const string EVENT_NAME = $"{nameof(TransitionWNP)}.{nameof(OnInternalIf)}";

                public OnInternalIf(string state, string transition, 
                    Func<object[],bool> guard)
                    : base(state, transition, guard, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action> composite, 
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        string, Func<object[],bool>, Action, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.InternalTransitionIf)
                        .Map<string, WorkflowDomain.TransitionWNP.OnInternalIf>(
                            "trigger", e => e.Transition)
                        .Map<Func<object[], bool>, WorkflowDomain.TransitionWNP.OnInternalIf>(
                            "guard", e => e.Guard)
                        .Map("internalAction", composite)
                        .Create(stateConfiguration,
                            ("trigger", typeof(string), this),
                            ("guard", typeof(Func<object[],bool>),this),
                            ("internalAction", typeof(Action), composite));
                }
            }
        }

        public sealed class TransitionWP 
            : CompositeEventBase<Action<MachineTransition>>
        {
            public TransitionWP(
                IServiceBridgeContext context)
                : base(context, nameof(TransitionWP)){ }

            public override TransitionWP Add(Func<
                TransitionComponent<Action<MachineTransition>>>[] transitions)
            {
                for (int i = 0; i < transitions.Length; i++)
                {
                    var component = transitions[i]();
                    Add(component.Name, component);
                }
                return this;
            }

            public sealed class OnInternalWP
                : TransitionComponent<Action<MachineTransition>>
            {
                public const string EVENT_NAME = $"{nameof(TransitionWP)}.{nameof(OnInternalWP)}";

                public OnInternalWP(string state, string transition)
                    : base(state, transition, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action<MachineTransition>> composite, 
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        string, Action<MachineTransition>, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.InternalTransition)
                        .Map<string, WorkflowDomain.TransitionWP.OnInternalWP>(
                            "trigger", e => e.Transition)
                        .Map("entryAction", composite)
                        .Create(stateConfiguration,
                            ("trigger", typeof(string), this),
                            ("entryAction", typeof(Action<MachineTransition>), composite));
                }
            }

            public sealed class OnInternalWPIf
                : GuardedTransitionComponent<Action<MachineTransition>>
            {
                public const string EVENT_NAME = $"{nameof(TransitionWP)}.{nameof(OnInternalWPIf)}";

                public OnInternalWPIf(
                    string state, string transition, Func<object[],bool> guard)
                    : base(state, transition, guard, EVENT_NAME) { }

                public override void Configure(IEventComposite<Action<MachineTransition>> composite, 
                    StateMachine<string, string> machine, IServiceBridgeContext context)
                {
                    StateConfiguration stateConfiguration = machine.Configure(State);
                    context.GetConfigurationHandler<Func<
                        string, Func<object[],bool>, Action<MachineTransition>, string?, StateConfiguration>>()
                        .Select<StateConfiguration>(sc => sc.InternalTransitionIf)
                        .Map<string, WorkflowDomain.TransitionWP.OnInternalWPIf>(
                            "trigger", e => e.Transition)
                        .Map<Func<object[],bool>, WorkflowDomain.TransitionWP.OnInternalWPIf>(
                            "guard", e => e.Guard)
                        .Map("entryAction", composite)
                        .Create(stateConfiguration,
                            ("trigger", typeof(string), this),
                            ("guard", typeof(Func<object[],bool>), this),
                            ("entryAction", typeof(Action<MachineTransition>), composite));
                }
            }
        }
    }
}
