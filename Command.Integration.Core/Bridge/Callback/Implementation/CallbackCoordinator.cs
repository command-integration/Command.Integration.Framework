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

using System.Linq.Expressions;
using Command.Integration.Core.Extensions;

namespace Command.Integration.Core.Bridge.Callback.Implementation
{
    public class CallbackCoordinator(
        ICallbackCoordinationContext context)
        : ICallbackCoordinator, ICallbackCoordinatorInternal
    {
        public void Subscribe<TEvent, TEventDelegate, TListener, TRoutingData>(
            Expression<Func<TEvent, TEventDelegate>> eventMethod,
            Expression<Func<TListener, TEventDelegate>> callbackMethod,
            TListener? listener,
            MethodCallExpression routingMethod,
            TRoutingData route)
        where TEvent : class, IDomainElement
        where TListener : class
        where TEventDelegate : Delegate
        {

            var receptor = context.GetCallbackReceptor();
            receptor.Subscribe(
                context, eventMethod.SelectMethodExpression(), 
                callbackMethod.SelectMethodExpression(), 
                listener,
                routingMethod, route);
        }

        public void Subscribe<TEvent, TState, TTransition, TListener, TCallbackDelegate>(
            Expression<Func<TState, TTransition>> eventMethod,
            Expression<Func<TListener, TCallbackDelegate>> callbackMethod,
            TListener? listener)
        where TEvent : IDomainElement
        where TState : class, IState
        where TListener : class
        where TTransition : Delegate
        where TCallbackDelegate : Delegate
        {
            var eventMethodCall = eventMethod.SelectMethodExpression();
            var callbackMethodCall = callbackMethod.SelectMethodExpression();
            var eventAction = eventMethodCall.ToActionDelegate(out _);
            var callbackAction = callbackMethodCall.ToActionDelegate(out _);
            if(callbackAction != eventAction && callbackAction != typeof(Action))
            {
                throw new ArgumentException();
            }
            var receptor = context.GetCallbackReceptor();
            receptor.Subscribe<object>(context, eventMethodCall, 
                callbackMethodCall,listener);
        }

        public void Subscribe<TEvent, TEventDelegate, TListener>(
            Expression<Func<TEvent, TEventDelegate>> eventMethod,
            Expression<Func<TListener, TEventDelegate>> callbackMethod,
            TListener? listener)
        where TEvent : class, IDomainElement
        where TListener : class
        where TEventDelegate : Delegate
        {
            var eventMethodCall = eventMethod.SelectMethodExpression();
            var callbackMethodCall = callbackMethod.SelectMethodExpression();
            var receptor = context.GetCallbackReceptor();
            receptor.Subscribe<object>(context, eventMethodCall,
                callbackMethodCall,listener);
        }

        public void Unsubscribe(MethodCallExpression callbackMethod)
        {
            var receptor = context.GetCallbackReceptor();
            receptor.Unsubscribe(context, callbackMethod);
        }

        void ICallbackCoordinatorInternal.Dispatch(
            MethodCallExpression methodCall, object?[] arguments)
        {
            ICallbackReceptor handler = context.GetCallbackReceptor();
            handler.Dispatch(context, methodCall, arguments);
        }

        public void Unsubscribe(object? listener)
        {
            var receptor = context.GetCallbackReceptor();
            receptor.Unsubscribe(context, listener);
        }

        public bool IsCoherent(object?[] payload)
        {
            return true;
            //// payload has the expected shape
            //if (payload.Length != 2
            //    && (payload[0] is null
            //        || payload[0] is not MethodCallExpression
            //        || payload[1] is null
            //        || payload[1] is not object?[]))
            //    return false;

            //// get the subscription in the state
            //var methodCall = (MethodCallExpression)payload[0]!;
            //var subscription = context.GetSubscription(methodCall);
            //if (subscription is null) return true;

            //// check the event payload (second argument) has the expected shape
            //var eventPayload = (object?[])payload[1]!;
            //return (subscription.RoutingCall is null
            //        && eventPayload.Length == methodCall.Method.GetParameters().Length)
            //    || (subscription.RoutingCall is not null
            //        && eventPayload.Length == methodCall.Method.GetParameters().Length
            //            + subscription.RoutingCall.Method.GetParameters().Length + 1);
        }
    }
}
