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
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.EventBase
{
    public abstract class InternalTransitionEventHandlerBase 
        : TransitionEventHandlerBase
    {
        public InternalTransitionEventHandlerBase(
            IServiceBridgeContext bridgeContext,
            string name) : base(bridgeContext, name){}

        public override void Handle(MethodCallExpression transition)
        {
            ICallbackCoordinatorInternal callbackCoordinator = Context
                .GetCallbackCoordinatorInternal();

            // get payload
            var payload = GetPayload();

            // get event method to send to the router
            var methodCall = EventMethod;

            //  dispatch
            callbackCoordinator.Dispatch(
                methodCall,
                payload);
        }
    }

    public abstract class TransitionEventHandlerBase(
        IServiceBridgeContext bridgeContext,
        string name)
        : ITransitionEventHandler
    {
        public string Name => name;

        public virtual void Handle(MethodCallExpression transition)
        {
            // make sure that only OnTransitionCompleted and OnInternal
            // are emitted when reentry is in progress
            ICallbackCoordinatorInternal callbackCoordinator = bridgeContext
                .GetCallbackCoordinatorInternal();

            // get payload
            var payload = GetPayload();

            // get event method to send to the router
            var methodCall = EventMethod;
                
            //  dispatch
            callbackCoordinator.Dispatch(
                methodCall,
                payload);
        }

        public virtual MethodCallExpression EventMethod
        {
            get
            {
                var triggerInverseMap = bridgeContext
                    .GetResource<Func<string, MethodCallExpression>>()!;
                var transition = Context.GetCurrentTransition();
                return triggerInverseMap(transition);
            }
        }
        protected virtual object?[] GetPayload()
        {
            return bridgeContext.GetResource<object?[]>()!;
        }

        public virtual MethodCallExpression? RoutingMethod { get; }

        protected IServiceBridgeContext Context => bridgeContext;


        public void Transitioned(MethodCallExpression transition)
        {
        }

        public void TransitionCompleted(MethodCallExpression transition)
        {
        }
    }
}
