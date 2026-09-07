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

using Command.Integration.Core.DTO;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Callback.Implementation
{
    internal class CallbackCoordinator(
        ICallbackCoordinationContext context)
        : ICallbackCoordinator, ICallbackCoordinatorInternal
    {
        public void Subscribe<TTargetDelegate>(
            string eventId,
            MethodCallExpression methodCall,
            Delegate callback)
        where TTargetDelegate : Delegate
        {
            var receiptor = context.GetCallbackReceiptor();
            receiptor.Subscribe<TTargetDelegate>(context, eventId, methodCall, callback);
        }

        public void Subscribe(
            string eventId,
            MethodCallExpression methodCall,
            Action callback,
            TransitionStage eventType = TransitionStage.Transition)
        {
            var receiptor = context.GetCallbackReceiptor();
            receiptor.Subscribe(context, eventId, methodCall, callback,eventType);
        }
        public void Unsubscribe(string eventId, MethodCallExpression methodCall,
            Delegate callback)
        {
            var receiptor = context.GetCallbackReceiptor();
            receiptor.Unsubscribe(context, eventId, methodCall, callback);
        }

        void ICallbackCoordinatorInternal.Dispatch(
            MethodCallExpression expression, string eventId, object?[] arguments)
        {
            ICallbackReceiptor handler = context.GetCallbackReceiptor();
            handler.Dispatch(context, expression, eventId, arguments);
        }
    }
}
