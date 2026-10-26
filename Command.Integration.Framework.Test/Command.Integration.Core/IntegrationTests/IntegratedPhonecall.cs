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
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Framework.Testing.Shared.PhoneCallMediation;
using Command.Integration.Framework.Testing.Shared.TestFixtures;
using Command.Integration.Framework.Testing.Shared.TestServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Test.Command.Integration.Core.IntegrationTests
{
    public class IntegratedPhoneCall
        : IClassFixture<SharedWorkflowFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _rootServiceProvider.Dispose();
            _testScope.Dispose();
        }

        public IntegratedPhoneCall(SharedWorkflowFixture fixture)
        {
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions()
                {
                    ValidateScopes = true
                }
            );
            _testScope = _rootServiceProvider.CreateScope();
        }

        private IServiceProvider Provider => _testScope.ServiceProvider;

        //-----------------------------------------------------------------------------
        //----- Description - A successful phone call is the process in which a caller
        //      holds a complete telephone conversation 
        //-----------------------------------------------------------------------------
        //      Preconditions
        //      - a callee (name/phoneNo) to dial to
        //      - callee answers the call
        //      - the caller doesn't hurl the phone on the  wall
        //-----------------------------------------------------------------------------
        //      Postconditions
        //      - call lasts for a certain amount of time (not zero)
        //      - phone is OffHook
        //------------------------------------------------------------------------------
        //      Test Steps
        //      1. setup mockCommandTime with test time signatures
        //      2. acquire an IBridgeBuilder service
        //      3. call CreateWithStartState method with DiscoveryOption.Complete option 
        //      4. call OnTransitioned method with callback Action<MethodCallExpression>
        //      5. on the IRinging state call OnEntryFrom with callback Action<string>
        //      6. on the IConnected state
        //         - call OnEntry with callback Action<MethodCallExpression>
        //         _ call OnExit with callback Action<MethodCallExpression>
        //         - call OnEntryFrom with MuteMicrophone and callback
        //           Action<MethodCallExpression>
        //         - call OnEntryFrom with UnmuteMicrophone and callback
        //           Action<MethodCallExpression>
        //         - call OnEntryFrom with SetVolume and callback
        //           Action<int,MethodCallExpression>
        //      7. on the IOnHold state call SubStateOf with IConnected state
        //      8. call BuildClient to acquire the IClientBridge sut
        //      9. on sut call the sequence 
        //          - CallDialed(callee)
        //          - CallConnected
        //          - SetVolume(volume)
        //          - MuteMicrophone()
        //          - PlaceOnHold()
        //          - TakeOffHold()
        //          - UnmuteMicrophone()
        //          - LeftMessage()
        //      10.  acquire IDataStoreService
        //      11. acquire the input sequence channel by calling the GetChannel method
        //          on data-store-service
        //      12  call Consume on the channel to populate an input sequence list
        //      13  create Queue<FMSInput> with inputSequence ordered by
        //            FMSInput.TimeStamp
        //      14  verify the result from 13 is equal to expected
        //______________________________________________________________________________

        [Fact]
        public void TestSuccessfulCall()
        {
            // arrange
            var scenario = new PhoneCallMediationScenario();
            scenario.Initialize(Provider);
            var clock = Provider.GetRequiredService<ICommandClock>();
            var observer = Provider.GetRequiredService<TransitionObserver>();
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

            // act
            scenario.Execute();
            // verify
            // 10.  acquire IDataStoreService
            var dataStoreService = Provider.GetRequiredService<IDataStoreService>();

            // 11.  acquiring data-channel to observe the input sequence generated
            var dataChannel = dataStoreService.GetChannel<FSMInput>()!;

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

        [Fact]
        public void RunMethodCall()
        {
            var methodCall = ((Expression<Func<TransitionObserver, Action<int>>>)
                (t => t.OnSetVolume)).SelectMethodExpression();

            ParameterExpression observerParameter = Expression.Parameter(typeof(TransitionObserver),"observer");
            ParameterExpression intParameter = Expression.Parameter(typeof(int), "volume");
            Expression<Action<int>> innerLambda =
                Expression.Lambda<Action<int>>(
                    Expression.Call(observerParameter,methodCall.Method,intParameter),intParameter);
            var outerLambda = Expression.Lambda<Action<TransitionObserver, int>>(
                Expression.Invoke(innerLambda, intParameter), observerParameter, intParameter);
            var action = outerLambda.Compile();
            var observer = Provider.GetRequiredService<TransitionObserver>();
            action(observer,2);
            Assert.Equal([$"Volume: 2"], observer.TransitionLog);
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public void TestLogic(bool onlyTerminal, bool onlyNonTerminal)
        {
            Type[] types = [typeof(IConnected), typeof(IState)];

            Type[] expected = types;
            if (onlyTerminal && !onlyNonTerminal)
                expected = [typeof(IState)];
            else if (!onlyTerminal && onlyNonTerminal)
                expected = [typeof(IConnected)];
            Type[] actual = [..types.Where(t =>
            {
                var interfaces = t.GetInterfaces();
                return !(onlyNonTerminal ^ onlyTerminal)
                || (onlyTerminal && interfaces.Length == 0)
                || (onlyTerminal && interfaces.All(i => i != typeof(IState)))
                || (onlyNonTerminal && interfaces.Any(i => i == typeof(IState)));
            })];
            Assert.Equal(expected, actual);
        }
    }
}
