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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Linq.Expressions;
using System.Reflection;

namespace MvalidationTest.Command.Integration.Core.IntegrationTests
{
    public interface IOffHook
    : IState
    {
        IRinging CallDialed(string callee);
    }

    public interface IRinging
        : IState
    {
        IConnected CallConnected();
    }

    public interface IConnected
        : IState
    {
        IConnected SetVolume(int volume);
        IConnected MuteMicrophone();
        IConnected UnmuteMicrophone();
        IOnHold PlaceOnHold();
        IOffHook LeftMessage();
    }

    public interface IOnHold
        : IState
    {
        IConnected TakeOffHold();
        void PhoneHurledAgainstWall();
    }


    public class IntegratedPhoneCallFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public IntegratedPhoneCallFixture()
        {
            Services.AddIntegrationCoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreNameStoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreBridgeServices();
            Services.AddCoreCallbackCoordinationServices();
            Services.AddWorkflowServices();
            Services.AddValidationEnvironment();
            Services.AddSingleton<TransitionObserver>();
            Services.AddKeyedSingleton<IServiceBridgeTerminal, PhonecallTerminal>("PhoneCall");
            Services.Replace(ServiceDescriptor.Singleton(
                _=> new Mock<ICommandClock>().Object));
        }
    }

    public class IntegratedPhoneCall
        : IClassFixture<IntegratedPhoneCallFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _rootServiceProvider.Dispose();
            _testScope.Dispose();
        }

        public IntegratedPhoneCall(IntegratedPhoneCallFixture fixture)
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
            // test data
            string callee = "Callee";
            int volume = 75;
            var now = DateTime.Now;
            var moduleName = "PhoneCall";

            var callDialedTrigger = ((Expression<Func<IOffHook, Func<string, IRinging>>>)
                (s => s.CallDialed)).SelectMethodExpression();
            var callConnectedTrigger = ((Expression<Func<IRinging, Func<IConnected>>>)
                (s => s.CallConnected)).SelectMethodExpression();
            var setVolumeTrigger = ((Expression<Func<IConnected, Func<int, IConnected>>>)
                (s => s.SetVolume)).SelectMethodExpression();
            var muteMicrophoneTrigger = ((Expression<Func<IConnected, Func<IConnected>>>)
                (s => s.MuteMicrophone)).SelectMethodExpression();
            var placeOnHoldTrigger = ((Expression<Func<IConnected, Func<IOnHold>>>)
                (s => s.PlaceOnHold)).SelectMethodExpression();
            var takeOffHoldTrigger = ((Expression<Func<IOnHold, Func<IConnected>>>)
                (s => s.TakeOffHold)).SelectMethodExpression();
            var unmuteMicrophoneTrigger = ((Expression<Func<IConnected, Func<IConnected>>>)
                (s => s.UnmuteMicrophone)).SelectMethodExpression();
            var leftMessageTrigger = ((Expression<Func<IConnected, Func<IOffHook>>>)
                (s => s.LeftMessage)).SelectMethodExpression();


            // test fixture
            // 1.   acquire mock clock
            var clock = Mock.Get<ICommandClock>(
                Provider.GetRequiredService<ICommandClock>())
                    .Setup(m=>m.GetTime())
                    .Returns(now);

            // 2.   acquire an IBridgeBuilder service
            var bridgeBuilder = Provider.GetRequiredService<IBridgeBuilder>();
            // 3.   setup workflow engine to be created with start state and
            //      complete state and transitions discovery  
            bridgeBuilder.CreateModule(moduleName);
            bridgeBuilder.Create<IOffHook>(DiscoveryOption.Complete,15);

            // 7.   configure IOnHold as a sub-state of IConnected
            bridgeBuilder.ConfigureState<IOnHold>()
                .SubStateOf<IConnected>();

            // 8.   acquire a builder
            var builder = Provider.GetRequiredService<IBuilder>();

            // 9.   building the bridge
            IClientBridge bridge = builder.Build<IClientBridge,ClientBridge>();

            var callbackCoordinator = Provider.GetRequiredService<ICallbackCoordinator>();
            var nameService = Provider.GetRequiredService<INameService>();
            var observer = Provider.GetRequiredService<TransitionObserver>();

            //  subscribe observer.Log method as an OnTransitionCompleted event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnTransitionCompleted,
                Action<MethodCallExpression>, TransitionObserver>(
                    e => e.TransitionCompleted,
                    d => d.Log,
                    observer);

            //  subscribe observer.OnDialed as IRinging state OnEntryFrom event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom,
                IOffHook, Func<string,IRinging>,TransitionObserver,Action<string>>(
                    e => e.CallDialed,
                    d=>d.OnDialed,
                    observer);

            //  subscribe observer.StateCallTimer as IConnected state OnEntry event handler
            callbackCoordinator.Subscribe<WorkflowDomain.OnEntry, Action, TransitionObserver, Type>(
                e => e.Enter, d=>d.StartCallTimer, observer, e => e.StateEvent, typeof(IConnected));

            //  subscribe observer.StopCallTimer as IConnected state OnExit event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnExit, Action, TransitionObserver, Type>(
                e=>e.Exit, d=>d.StopCallTimer, observer, e => e.StateEvent, typeof(IConnected));

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<int,IConnected>, TransitionObserver, Action<int>>(
                state=>state.SetVolume,d=>d.OnSetVolume, observer);

            callbackCoordinator.Subscribe< WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>,TransitionObserver,Action>(
                state=>state.MuteMicrophone, d=>d.OnMute, observer);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.UnmuteMicrophone, d=>d.OnUnmute, observer);

            // run test
            // 9.   calling the expected input sequence
            var startState = bridge.Start<IOffHook>();
            startState.CallDialed(callee)
                .CallConnected()
                .SetVolume(volume)
                .MuteMicrophone()
                .PlaceOnHold()
                .TakeOffHold()
                .UnmuteMicrophone()
                .LeftMessage()
                .End();

            // verify
            // 10.  acquire IDataStoreService
            var dataStoreService = Provider.GetRequiredService<IDataStoreService>();

            // 11.  acquiring data-channel to observe the input sequence generated
            var dataChannel = dataStoreService.GetChannel<FSMInput>()!;

            List<string> expected = [
                $"Callee: {callee}",
                TransitionObserver.FormatTransition(callDialedTrigger),
                $"Call Started: {now}",
                TransitionObserver.FormatTransition(callConnectedTrigger),
                $"Volume: {volume}",
                $"Speaker: Muted",
                TransitionObserver.FormatTransition(placeOnHoldTrigger),
                TransitionObserver.FormatTransition(takeOffHoldTrigger),
                $"Speaker: Unmuted",
                $"Call Ended: {now}",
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
    public class TransitionObserver(ICommandClock clock)
    {
        public static string FormatTransition(MethodCallExpression methodCall)
        {
            var source = methodCall.Object!.Type;
            var destination = methodCall.Method.ReturnType;
            var trigger = methodCall.Method;
            return FormatTransition(source, trigger, destination);
        }
        public static string FormatTransition(Type source, MethodInfo trigger, Type destination)
        {
            return $"{source.Name}.{trigger.Name}({string.Join(',', trigger.GetParameters().Select(p=>p.Name))}) => {destination.Name}";
        }
        private List<string> _transitionLog = [];
        public void Log(MethodCallExpression transition)
        {
            _transitionLog.Add(FormatTransition(
                transition.Object!.Type,
                transition.Method,
                transition.Method.ReturnType));
        }

        public void OnSetVolume(int volume)
        {
            _transitionLog.Add($"Volume: {volume}");
        }

        public void OnMute()
        {
            _transitionLog.Add($"Speaker: Muted");
        }

        public void OnUnmute()
        {
            _transitionLog.Add($"Speaker: Unmuted");
        }

        public void OnDialed(string callee)
        {
            _transitionLog.Add($"Callee: {callee}");
        }

        public void StartCallTimer()
        {
            _transitionLog.Add($"Call Started: {clock.GetTime()}");
        }

        public void StopCallTimer()
        {
            _transitionLog.Add($"Call Ended: {clock.GetTime()}");
        }
        public List<string> TransitionLog => _transitionLog;

        public void Build()
        {
        }
    }

    class PhonecallTerminal
        : IServiceBridgeTerminal
    {
        public void Build()
        {
        }

        public TTerminal Build<TTerminal>() where TTerminal : class
        {
            throw new NotImplementedException();
        }

        public TValue Create<TValue>() where TValue : struct
        {
            throw new NotImplementedException();
        }
    }
}
