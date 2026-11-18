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

using Command.Integration.Core;
using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.EnvironmentTests
{
    public class CallbackCoordinatorInternalValidationScenario
    {
        private object[] _eventDispatchPayload;
        private ICallbackCoordinatorInternal _callbackCoordinator;

        private readonly Expression<Func<TestEventHost, Action<int, string>>> _testEvent;
        public CallbackCoordinatorInternalValidationScenario(
            object[] dispatchPayload)
        {
            // test data
            _testEvent = (Expression<Func<TestEventHost, Action<int, string>>>)
                (s => s.TestEvent);
            _eventDispatchPayload = [
                _testEvent.SelectMethodExpression(), dispatchPayload];
        }
        public void Initialize(IServiceProvider Provider)
        {
            var testEventHandler = (Expression<Func<CallbackCoordinatorInternalValidationScenario, Action<int, string>>>)
                (s => EventHandler);
            var eConfiguration = Provider.GetRequiredService<IEnvironmentConfiguration>();
            eConfiguration.ConfigureValidation();
            var callBackCoordinator = Provider.GetRequiredService<ICallbackCoordinator>();
            callBackCoordinator.Subscribe<
                TestEventHost,
                Action<int, string>,
                CallbackCoordinatorInternalValidationScenario>(
                _testEvent, testEventHandler, this);
            var eContext = Provider.GetRequiredService<IEnvironmentContext>();
            _callbackCoordinator = eContext.GetModule<ICallbackCoordinatorInternal>();            
        }

        public void Execute()
        {
            _callbackCoordinator.Dispatch(
                (MethodCallExpression)_eventDispatchPayload[0],
                (object?[])_eventDispatchPayload[1]);
        }
        public class TestEventHost
            : IDomainElement
        {
            public string Name => "TestEvent";

            public MethodCallExpression? RoutingMethod => null;

            public MethodCallExpression EventMethod => ((Expression<Func<TestEventHost, Action<int, string>>>)
                (s => s.TestEvent)).SelectMethodExpression();
            public void TestEvent(int first, string second)
            {
            }
        }

        private void EventHandler(int number, string name)
        {

        }
    }
}
