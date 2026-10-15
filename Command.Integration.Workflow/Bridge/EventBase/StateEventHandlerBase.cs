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
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.EventBase
{
    public abstract class StateEventHandlerBase(
        IServiceBridgeContext bridgeContext,
        string name)
        : IStateEventHandler
    {
        public string Name => name;

        public void Handle()
        {
            var transitionFilter = Context.GetReentryTransitionFilter();

            //  get the event router
            ICallbackCoordinatorInternal callbackCoordinator = bridgeContext
                .GetCallbackCoordinatorInternal();

            // get methodCall
            var methodCall = EventMethod;
            var currentTransition = Context.GetCurrentTransition();
            var triggerMapInverse = Context.GetResource<Func<string, MethodCallExpression>>();
            var stateMapInverse = bridgeContext.GetResource<Func<string, Type>>()!;
            var currentMethodCall = triggerMapInverse(currentTransition);
            var stateToEnter = currentMethodCall.Method.ReturnType;
            var stateToExcit = currentMethodCall.Object!.Type;
            var state = (this is WorkflowDomain.OnEntry) 
                ? stateToEnter
                : stateToExcit;

            //  dispatch
            callbackCoordinator.Dispatch(
                methodCall,
                [this, state]);
        }

        public abstract MethodCallExpression EventMethod { get; }

        public abstract MethodCallExpression RoutingMethod { get; }

        protected IServiceBridgeContext Context => bridgeContext;

        public Type StateEvent(object?[] routingData) { return (Type)routingData[0]!; }

        public void Activate() { }

        public void Deactivate() { }

        public void Exit() { }

        public void Enter() { }
    }
}
