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

using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Bridge.Callback.Implementation
{
    internal class CallbackCoordinationContext(
        IContext context,
        ICallbackReceptor receptor,
        IEnvironmentContext environmentContext
    ): ICallbackCoordinationContext
    {
        public void AddSubscription(CallbackSubscription subscription)
        {
            var settings = context.GetStoredSettings<Type>();
            var nameService = GetNameService();
            var subscriptionId = nameService.CreateName(subscription.EventMethod);

            settings.Add(context, typeof(CallbackSubscription), 
                subscriptionId, subscription);
        }

        public ICallbackReceptor GetCallbackReceptor()
        {
            return receptor;
        }

        public CallbackSubscription? GetSubscription(MethodCallExpression eventMethod)
        {
            var settings = context.GetStoredSettings<Type>();
            var nameService = GetNameService();
            var subscriptionId = nameService.CreateName(eventMethod);
            return settings.GetSetting <string, CallbackSubscription>(
                context, typeof(CallbackSubscription), subscriptionId);
        }

        public INameService GetNameService()
        {
            return environmentContext.GetModule<INameService>();
        }

        public void RemoveCallback(MethodCallExpression callbackMethod)
        {
            // fetch all subscriptions to remove delegate's subscription from all events
            var settings = context.GetStoredSettings<Type>();
            var subscriptions = settings
                .GetAllSettings<string, CallbackSubscription>(context,
                t => t.Equals(typeof(CallbackSubscription)))
                .Where(kvp => kvp.Value.Callbacks.Any(
                    cb => cb.CallbackMethod.Equals(callbackMethod)))
                .Select(s=>s.Value);
            foreach(var subscription in subscriptions)
            {
                subscription.Callbacks.RemoveAll(cb=>cb.CallbackMethod.Equals(callbackMethod));
                SetSubscription(subscription);
            }
        }

        public void RemoveCallbacks(object? listener)
        {
            // fetch all subscriptions to remove all callbacks from the listener object
            var settings = context.GetStoredSettings<Type>();
            CallbackSubscription[] subscriptions = [..settings
                .GetAllSettings<string, CallbackSubscription>(context,
                t => t.Equals(typeof(CallbackSubscription)))
                .Select(s => s.Value)];
            for(int i = 0; i< subscriptions.Length; i++)
            {
                var subscription = subscriptions[i];
                subscription.Callbacks.RemoveAll(cb =>
                    (cb.CallbackObject == null && listener == null)
                    || cb.CallbackObject != null && cb.CallbackObject.Equals(listener));
                SetSubscription(subscription);
            }
        }

        public void SetSubscription(CallbackSubscription subscription)
        {
            var settings = context.GetStoredSettings<Type>();
            var nameService = GetNameService();
            settings.Set(context, typeof(CallbackSubscription),
                nameService.CreateName(subscription.EventMethod), subscription);
        }

        public Delegate? GetCachedDelegate(MethodCallExpression methodCall, object? callbackObject)
        {
            return CachedDelegate(methodCall, callbackObject);
        }

        private static readonly ConcurrentDictionary<MethodInfo, Delegate> _delegateCache = new();

        public static Delegate CachedDelegate(MethodCallExpression methodCall, object? callbackObject)
        {
            MethodInfo methodKey = methodCall.Method;

            var @delegate = _delegateCache.GetOrAdd(methodKey, method =>
            {
                // _delegateCache doesn't contain methodKey
                // create lambda that invokes the underlying function with the payload

                // create lambda expression with the payload as input parameter
                var payloadInputParameter = Expression.Parameter(typeof(object?[]),"payload");
                var callbackObjectParameter = Expression.Parameter(typeof(object), "listener");

                // if method is on  a routing object it has a non-void return type
                if (method.ReturnType != typeof(void))
                {
                    Expression routingObjectExpression = Expression.Convert(
                        callbackObjectParameter, method.DeclaringType!);
                    InvocationExpression invocationExpression;
                    // if routing method has no parameter, then Lambda expression
                    // should have no parameter
                    if (method.GetParameters().Length == 0)
                    {
                        var innerLambdaBody = Expression.Call(
                            routingObjectExpression, method);
                        var innerLambda = Expression.Lambda<Func<object>>(
                            innerLambdaBody);
                        invocationExpression = Expression.Invoke(innerLambda);
                    }
                    else
                    {
                        var innerLambdaBody = Expression.Call(
                            routingObjectExpression, method, payloadInputParameter);
                        var innerLambda = Expression.Lambda<Func<object[], object>>(
                            innerLambdaBody, payloadInputParameter);
                        invocationExpression = Expression.Invoke(innerLambda, payloadInputParameter);
                    }
                    LambdaExpression lambda = Expression.Lambda<Func<object, object?[], object>>(
                        Expression.Convert(invocationExpression, typeof(object)),
                        callbackObjectParameter, payloadInputParameter);

                    // compile, and cache
                    return lambda.Compile();
                }
                else
                {
                    IEnumerable<ParameterExpression> innerLambdaParameters = method.GetParameters()
                        .Select(parameter => Expression.Parameter(parameter.ParameterType, parameter.Name));

                    // extract each methodCall argument from the input payload and convert
                    // it to the typed arguments methodCall expects
                    Expression[] methodArguments = new Expression[methodCall.Arguments.Count];
                    for (int i = 0; i < methodCall.Arguments.Count; i++)
                    {
                        var indexExpression = Expression.ArrayIndex(
                            payloadInputParameter,
                            Expression.Constant(i, typeof(int)));
                        methodArguments[i] = Expression.Convert(
                            indexExpression, methodCall.Arguments[i].Type);
                    }

                    // unbox the listener parameter to the type of methodCall.Object.Type
                    Expression listenerExpression = (callbackObject is null)
                        ? callbackObjectParameter
                        : Expression.Convert(callbackObjectParameter, methodCall.Object!.Type);

                    // create Call expression for the inner lambda using methodCall.Method
                    MethodCallExpression innerLambdaBody = Expression.Call(
                        listenerExpression, methodCall.Method, methodArguments);
                    
                    // create inner lambda
                    Type[] methodParameterTypes = [..methodCall.Method.GetParameters()
                        .Select(parameter => parameter.ParameterType)];
                    Type delegateType = Expression.GetActionType(methodParameterTypes);
                    var innerLambda = Expression.Lambda(delegateType, innerLambdaBody, innerLambdaParameters);

                    // invoke innerLambda with methodArguments
                    InvocationExpression invocationExpression = Expression.Invoke(innerLambda, methodArguments);

                    // create the desired lambda expression : (object,payload) => Invoke(methodCall, methodArguments)
                    LambdaExpression lambda = Expression.Lambda<Action<object, object?[]>>(
                        invocationExpression, callbackObjectParameter, payloadInputParameter);

                    // compile, and cache
                    return lambda.Compile();
                }
            });

            // return the cached delegate
            return @delegate;
        }

        public IEnumerable<CallbackSubscription> GetAllSubscriptions()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetAllSettings<string, CallbackSubscription>(
                context, type=> type.Name.StartsWith(nameof(CallbackSubscription)))
                .Select(kvp=>kvp.Value);
        }
    }
}
