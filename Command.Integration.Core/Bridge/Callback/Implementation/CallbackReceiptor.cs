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
    internal class CallbackReceptor :
        ICallbackReceptor
    {
        public void Dispatch(
            ICallbackCoordinationContext context, 
            MethodCallExpression methodCall,
            object?[] payload)
        {
                // get all subscriptions for the event specified with methodCall
                var subscription = context.GetSubscription(methodCall)!;

                // if subscription is null there is no subscription for the specified event
                if (subscription is not null)
                {
                    // payload is structured as routing payload object?[] and event data
                    // object?[] merged into single array [..routingPayload, ..eventPayload].
                    // methodCall represents the eventPayload so that:
                    //  payload.Length == eventMethod.Method.GetParameters().Length 
                    //      + routingPayload.Method.GetParameters().Length + 1
                    // where routingPayload constitutes the object to call the routingMethod
                    // on as well as its parameters
                    var eventPayloadSize = methodCall.Method.GetParameters().Length;
                    var routingPayloadSize = subscription.RoutingCall?
                        .Method.GetParameters().Length + 1 ?? 0;
                    if (payload.Length < eventPayloadSize + routingPayloadSize)
                    {
                        throw new ArgumentException();
                    }
                    var routingObjectAndPayload = payload[..routingPayloadSize];
                    var routingObject = (routingPayloadSize > 0)
                        ? payload[0] : null;
                    var routingPayload = (routingPayloadSize > 0)
                        ? routingObjectAndPayload[1..] : routingObjectAndPayload;
                    var eventPayload = payload[routingPayloadSize..];

                    // use the delegate cache to access the compiled routing function
                    Delegate? routingFunction = (subscription.RoutingCall is null)
                        ? null : context.GetCachedDelegate(subscription.RoutingCall!, routingObject);
                    var eventRoutingData = (routingFunction is null)
                        ? subscription.globalRoutingData
                        : routingFunction!.DynamicInvoke(routingObject, routingPayload);

                    // get all callbacks associated to the event being dispatched
                    var callbackActions = subscription.Callbacks
                        .Where(cb => cb.RoutingData == eventRoutingData)
                        .Select(c => (
                            target: c.CallbackObject,
                            methodCall: c.CallbackMethod,
                            routing: (c.RoutingData as Type)?.Name,
                            callback: context.GetCachedDelegate(c.CallbackMethod, c.CallbackObject)!));

                    // now invoke the identified delegates
                    foreach (var action in callbackActions)
                    {
                        ((Action<object, object?[]>)action.callback)(action.target!, eventPayload);
                    }
                }
        }

        //  explicitly state the event the action delegate responds to. An action
        //  delegate can be hooked to any event. Delegates with payload need to have a
        //  matching argument list with the event triggering them
        //  subscription data: eventMethod will be used to categorize callbacks that
        //  should respond to an event received from the publisher. In cases when
        //  the same event (eventMethod) but with different context (like a state event
        //  enter, exit, ... in finite state machine) routing data will be used to identify
        //  the exact callback which should respond to an event.
        //  The routing mechanism is driven by the routing method which would be executed
        //  with the routing payload received as part of payload received from the publisher
        //  The overall structure (callback coordination state) will be:
        //  (eventMethodCall, routingMethodCall, List(routingData, callbackMethodCall))
        //  Additionally state maintains compiled delegates cache for all method call
        //  expressions where MethodInfo keys will be used as keys to the delegates
        public void Subscribe<TRoutingData>(
            ICallbackCoordinationContext context,
            MethodCallExpression eventMethod,
            MethodCallExpression callbackMethod,
            object? callbackObject = null,
            MethodCallExpression? routingMethod = null,
            TRoutingData? routingData = default)
        {
            //  1.  validate that methodCall and eventType are compatible
            //int nArgs = methodCall.Method.GetParameters().Length;
            //bool compatible = (eventType == TransitionStage.Transition
            //        && nArgs == 0)
            //    || (eventType == TransitionStage.Exit
            //        && methodCall.Object!.Type != methodCall.Method.ReturnType)
            //    || (eventType == TransitionStage.Enter
            //        && methodCall.Object!.Type != methodCall.Method.ReturnType);

            //ErrorManagementExtension.Create()
            //    .When(() => !compatible)
            //    .Notify(ERRORS.SHOULD_BE, $"{eventType} of {nameof(eventType)}",
            //        $" compatible with the transition {methodCall.Object.Type.Name}(" +
            //        $"{nArgs} args) => {methodCall.Method.ReturnType.Name}")
            //    .Throw<ArgumentException>();

            //  2.  store callback            
            //check if event has already been subscribed to

            var subscription = context.GetSubscription(eventMethod);
            if (subscription == null)
            {
                // if routing method is null, we shall use a dummy routing
                // data to be used as a global context for this event
                object? globalRoutingData = new object();
                object? oRoutingData = (routingMethod is null)
                    ? globalRoutingData : routingData;
                subscription = new CallbackSubscription(
                    eventMethod, routingMethod,
                    (routingMethod is null) ? globalRoutingData : null,
                    new([new(oRoutingData, callbackObject, callbackMethod)]));
                context.AddSubscription(subscription);
            }
            else
            {
                object? oRoutingData = (routingMethod is null)
                    ? subscription.globalRoutingData : routingData;
                subscription.Callbacks.Add(new(oRoutingData, callbackObject, callbackMethod));

                context.SetSubscription(subscription);
            }
        }

        public void Unsubscribe(
            ICallbackCoordinationContext context,
            MethodCallExpression callbackMethod)
        {
            // when callback is unsubscribed it should be removed from all
            // events it might have subscribed for
            context.RemoveCallback(callbackMethod);
        }

        public void Unsubscribe(
            ICallbackCoordinationContext context, 
            object? listener)
        {
            context.RemoveCallbacks(listener);
        }
    }
}
