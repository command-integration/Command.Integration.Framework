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

namespace Command.Integration.Core.Bridge.Callback
{
    public interface ICallbackCoordinator
        : IModule, IKernelService
    {
        void Subscribe<TEvent, TEventDelegate, TListener, TRoutingData>(
            Expression<Func<TEvent, TEventDelegate>> eventMethod,
            Expression<Func<TListener, TEventDelegate>> callbackMethod,
            TListener? listener, 
            MethodCallExpression routingMethod,
            TRoutingData route)
        where TEvent : class, IDomainElement
        where TListener : class
        where TEventDelegate : Delegate;

        void Subscribe<TEvent, TState, TTransition, TListener, TCallbackDelegate>(
        Expression<Func<TState, TTransition>> eventMethod,
        Expression<Func<TListener, TCallbackDelegate>> callbackMethod,
        TListener? listener)
        where TEvent : IDomainElement
        where TState : class, IState
        where TListener : class
        where TTransition : Delegate
        where TCallbackDelegate : Delegate;

        void Subscribe<TEvent, TEventDelegate, TListener>(
            Expression<Func<TEvent, TEventDelegate>> eventMethod,
            Expression<Func<TListener, TEventDelegate>> callbackMethod,
            TListener? listener)
        where TEvent : class, IDomainElement
        where TListener : class
        where TEventDelegate : Delegate;

        void Unsubscribe(
            MethodCallExpression callbackMethod);
        void Unsubscribe(object? listener);

        bool IsCompatibleRoute(object?[] payload)
        {
            return payload.Length == 5 && payload[3] is MethodCallExpression
                && (payload[3] as MethodCallExpression)!.Method
                .ReturnType == payload[4]!.GetType();
        }
    }
}
