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
using Command.Integration.Core.Builder;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.ExecutionSessionBenchmarks.CallbackSimulation
{
    public class CallbackCoordinatorSimulator
        : ICallbackCoordinator, ICallbackCoordinatorInternal
    {
        private object? _target = null;
        private Delegate? _targetDelegate;
        public void Dispatch(MethodCallExpression methodCall, object?[] payload)
        {
            if (_target != null 
                && methodCall.Object!.Type == typeof(ConfigurationDomain.OnConfigSettingReady))
            {
                var callback = _targetDelegate!.DynamicInvoke(_target);
                ((Delegate)callback!).DynamicInvoke(payload);
            }
        }

        public bool IsCoherent(object?[] payload)
        {
            return true;
        }

        public void Unsubscribe(MethodCallExpression callbackMethod)
        {
            _target = null;
        }

        public void Unsubscribe(object? listener)
        {
        }

        void ICallbackCoordinator.Subscribe<TEvent, TEventDelegate, TListener, TRoutingData>(Expression<Func<TEvent, TEventDelegate>> eventMethod, Expression<Func<TListener, TEventDelegate>> callbackMethod, TListener? listener, MethodCallExpression routingMethod, TRoutingData route) where TListener : class
        {
        }

        void ICallbackCoordinator.Subscribe<TEvent, TState, TTransition, TListener, TCallbackDelegate>(Expression<Func<TState, TTransition>> eventMethod, Expression<Func<TListener, TCallbackDelegate>> callbackMethod, TListener? listener) where TListener : class
        {
        }

        void ICallbackCoordinator.Subscribe<TEvent, TEventDelegate, TListener>(Expression<Func<TEvent, TEventDelegate>> eventMethod, Expression<Func<TListener, TEventDelegate>> callbackMethod, TListener? listener) where TListener : class
        {
            _target = listener;
            _targetDelegate = callbackMethod.Compile();
        }
    }
}
