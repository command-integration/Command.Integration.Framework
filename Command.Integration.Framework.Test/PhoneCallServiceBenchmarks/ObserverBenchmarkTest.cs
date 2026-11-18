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

using Command.Integration.Core.Extensions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallObserver;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Test.PhoneCallServiceBenchmarks
{
    public class ObserverBenchmarkTest
    {
        [Fact]
        public void ObserverBenchMark()
        {
            // arrange
            var scenario = new PhoneCallObserverScenario();
            scenario.Initialize();
            var clock = scenario.Clock;
            clock.Stop();
            var observer = scenario.Observer;
            var callDialedTrigger = (
                (Expression<Func<IOffHook, Func<string, IRinging>>>)
                (s => s.CallDialed)).SelectMethodExpression();
            var callConnectedTrigger = (
                (Expression<Func<IRinging, Func<IConnected>>>)
                (s => s.CallConnected)).SelectMethodExpression();
            var placeOnHoldTrigger = (
                (Expression<Func<IConnected, Func<IOnHold>>>)
                (s => s.PlaceOnHold)).SelectMethodExpression();
            var takeOffHoldTrigger = (
                (Expression<Func<IOnHold, Func<IConnected>>>)
                (s => s.TakeOffHold)).SelectMethodExpression();
            var leftMessageTrigger = (
                (Expression<Func<IConnected, Func<IOffHook>>>)
                (s => s.LeftMessage)).SelectMethodExpression();

            // run test
            scenario.Execute();

            // verify
            List<string> expected = [
                $"Callee: Callee",
                TransitionObserver.FormatTransition(callDialedTrigger),
                $"Call Started: {clock.GetTime()}",
                TransitionObserver.FormatTransition(callConnectedTrigger),
                $"Volume: 75",
                $"Speaker: Muted",
                TransitionObserver.FormatTransition(placeOnHoldTrigger),
                TransitionObserver.FormatTransition(takeOffHoldTrigger),
                $"Speaker: Unmuted",
                $"Call Ended: {clock.GetTime()}",
                TransitionObserver.FormatTransition(leftMessageTrigger)
            ];

            Assert.Equivalent(expected, observer.TransitionLog);
        }
    }
}
