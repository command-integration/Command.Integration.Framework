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
using Command.Integration.Core.Extensions;
using Command.Integration.Workflow.Bridge.EventBase;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    public abstract class WorkflowDomain
        : Domain
    {
        public static MethodCallExpression TransitionCompleted { get; } =
            ((Expression<Func<
                OnTransitionCompleted,
                Action<MethodCallExpression>>>)(t => t.TransitionCompleted))
                    .SelectMethodExpression();

        public static MethodCallExpression Transitioned { get; } =
            ((Expression<Func<
                OnTransitioned,
                Action<MethodCallExpression>>>)(t => t.Transitioned))
                    .SelectMethodExpression();

        public sealed class OnTransitioned
            : TransitionEventHandlerBase
        {
            public const string EVENT_NAME = nameof(OnTransitioned);

            public OnTransitioned(IServiceBridgeContext bridgeContext)
                : base(bridgeContext, EVENT_NAME) { }

            protected override object?[] GetPayload()
            {
                var trigger = Context.GetCurrentTransition();
                var triggerInverseMap = Context
                    .GetResource<Func<string, MethodCallExpression>>()!;
                return [triggerInverseMap(trigger)];
            }

            public override MethodCallExpression EventMethod
                => WorkflowDomain.Transitioned;
        }

        public sealed class OnTransitionCompleted
            : TransitionEventHandlerBase
        {
            public const string EVENT_NAME = nameof(OnTransitionCompleted);

            public OnTransitionCompleted(IServiceBridgeContext bridgeContext)
                : base(bridgeContext, EVENT_NAME) { }
            protected override object?[] GetPayload()
            {
                var trigger = Context.GetCurrentTransition();
                var triggerInverseMap = Context
                    .GetResource<Func<string, MethodCallExpression>>()!;
                return [triggerInverseMap(trigger)];
            }

            public override MethodCallExpression EventMethod
                => WorkflowDomain.TransitionCompleted;  
        }

        public sealed class OnEntryFrom
            : TransitionEventHandlerBase
        {
            public const string EVENT_NAME = nameof(OnEntryFrom);

            public OnEntryFrom(IServiceBridgeContext bridgeContext)
                : base(bridgeContext, EVENT_NAME) { }
        }

        public sealed class OnInternal
            : InternalTransitionEventHandlerBase
        {
            public OnInternal(IServiceBridgeContext bridgeContext)
                : base(bridgeContext, nameof(OnInternal)) { }
        }

        public sealed class OnActivate
            : StateEventHandlerBase
        {
            public OnActivate(IServiceBridgeContext context)
                : base(context, nameof(OnActivate)) { }

            public override MethodCallExpression EventMethod
                => ((Expression<Func<OnActivate,Action>>)(e=>e.Activate))
                    .SelectMethodExpression();

            public override MethodCallExpression RoutingMethod 
                => ((Expression<Func<OnActivate, Func<object?[], Type>>>)
                (e=>e.StateEvent)).SelectMethodExpression();
        }

        public sealed class OnDeactivate
            :StateEventHandlerBase
        {
            public OnDeactivate(IServiceBridgeContext context)
                : base(context, nameof(OnDeactivate)) { }

            public override MethodCallExpression EventMethod
                => ((Expression<Func<OnDeactivate, Action>>)(e => e.Deactivate))
                    .SelectMethodExpression();

            public override MethodCallExpression RoutingMethod
                => ((Expression<Func<OnDeactivate, Func<object?[], Type>>>)
                (e => e.StateEvent)).SelectMethodExpression();
        }
        public sealed class OnExit
            : StateEventHandlerBase
        {
            public OnExit(IServiceBridgeContext context)
                :base(context, nameof(OnExit)){}

            public override MethodCallExpression EventMethod
                => ((Expression<Func<OnExit, Action>>)(e => e.Exit))
                    .SelectMethodExpression();

            public override MethodCallExpression RoutingMethod
                => ((Expression<Func<OnExit, Func<object?[], Type>>>)
                (e => e.StateEvent)).SelectMethodExpression();
        }
        public sealed class OnEntry
            : StateEventHandlerBase
        {
            public OnEntry(IServiceBridgeContext context)
                :base(context, nameof(OnEntry)){}

            public override MethodCallExpression EventMethod
                => ((Expression<Func<OnEntry, Action>>)(e => e.Enter))
                    .SelectMethodExpression();

            public override MethodCallExpression RoutingMethod
                => ((Expression<Func<OnEntry, Func<object?[],Type>>>)
                (e => e.StateEvent)).SelectMethodExpression();
        }
    }
}
