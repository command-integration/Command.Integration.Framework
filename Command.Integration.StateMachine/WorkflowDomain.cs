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
using Command.Integration.StateMachine.EventBase;
using System.Linq.Expressions;

namespace Command.Integration.StateMachine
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

            public OnTransitioned()
                : base(EVENT_NAME) { }
        }

        public sealed class OnTransitionCompleted
            : TransitionEventHandlerBase
        {
            public const string EVENT_NAME = nameof(OnTransitionCompleted);

            public OnTransitionCompleted(): base(EVENT_NAME) { }
        }

        public sealed class OnEntryFrom
            : TransitionEventHandlerBase
        {
            public const string EVENT_NAME = nameof(OnEntryFrom);

            public OnEntryFrom(): base(EVENT_NAME) { }
        }

        public sealed class OnInternal
            : TransitionEventHandlerBase
        {
            public OnInternal(): base(nameof(OnInternal)) { }
        }

        public sealed class OnActivate
            : StateEventHandlerBase
        {
            public OnActivate(): base(nameof(OnActivate)) { }
        }

        public sealed class OnDeactivate
            :StateEventHandlerBase
        {
            public OnDeactivate() : base(nameof(OnDeactivate)) { }
        }
        public sealed class OnExit
            : StateEventHandlerBase
        {
            public OnExit():base(nameof(OnExit)){}
        }
        public sealed class OnEntry
            : StateEventHandlerBase
        {
            public OnEntry():base(nameof(OnEntry)){}
        }
    }
}
