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
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System.Linq.Expressions;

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


    public class IntegratedPhonecallFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public IntegratedPhonecallFixture()
        {
            Services.AddCommandClock();
            Services.AddIntegrationCoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreNameStoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreBridgeServices();
            Services.AddCoreCallbackCoordinationServices();
            Services.AddCoreMappingFactoryServices();
            Services.AddWorkflowServices();
        }
    }

    public class IntegratedPhonecall
        : IClassFixture<IntegratedPhonecallFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _rootServiceProvider.Dispose();
            _testScope.Dispose();
        }

        public IntegratedPhonecall(IntegratedPhonecallFixture fixture)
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
        //----- Description - A succesful phone call is the process in which a caller
        //      holds a complete telephon conversation 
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
        //      4. call OnTransitioned method with callback Action<MethodCallExpresion>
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
        //      7. on the IOnHold state call SubstateOf with IConnected state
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
        public void TestSuccessfullCall()
        {
            // test data
            string callee = "Callee";
            int volume = 75;
            var now = DateTime.Now;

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
            var clock = Provider.GetRequiredService<ICommandClock>();

            // 2.   acquire an IBridgeBuilder service
            var bridgeBuilder = Provider.GetRequiredService<IBridgeBuilder>();

            // 3.   setup workflow engine to be created with start state and
            //      complete state and transitions discovery  
            bridgeBuilder.Create<IOffHook>(DiscoveryOption.Complete);

            // 4.  Enable  the OnTransitionCompleted() event  
            //bridgeBuilder.OnTransitionCompleted();

            // 5.   Enable the OnEntryWP event on IRinging state
            bridgeBuilder.ConfigureState<IRinging>()
                .OnEntryWP();

            // 6.   configure the IConnected state.
            bridgeBuilder.ConfigureState<IConnected>()
                .OnEntry()
                .OnExit();

            // 7.   configure the internal transitions on the IConnectedData
            bridgeBuilder.ConfigureTransition()
                .OnTransitionWP(setVolumeTrigger)
                .OnTransitionWP(muteMicrophoneTrigger)
                .OnTransitionWP(unmuteMicrophoneTrigger);

            // 7.   configure IOnHold as a substate of IConnected
            bridgeBuilder.ConfigureState<IOnHold>()
                .SubstateOf<IConnected>();

            // 8.   acquire a builder
            var builder = Provider.GetRequiredService<IBuilder>();

            // 9.   building the bridge
            IClientBridge bridge = builder.Build<IClientBridge,ClientBridge>();

            var callbackCoordinator = Provider.GetRequiredService<ICallbackCoordinator>();
            var nameService = Provider.GetRequiredService<INameService>();
            var observer = new TransitionObserver(now);

            //  subscribe observer.Log method as an OnTransitioned event handler
            callbackCoordinator
                .Subscribe<Action<StateMachine<string,string>.Transition>>(
                    WorkflowDomain.OnTransitioned.EVENT_NAME,
                    WorkflowDomain.TransitionCompleted,
                    observer.Log);

            //  subscribe observer.OnDialed as IRinging state OnEntryWP event handler
            callbackCoordinator.Subscribe<Action<string>>(
                WorkflowDomain.StateWP.OnEntryWP.EVENT_NAME,
                callDialedTrigger, observer.OnDialed);

            //  subscribe observer.StateCallTimer as IConnected state OnEntry event handler
            callbackCoordinator.Subscribe(
                WorkflowDomain.StateWNP.OnEntry.EVENT_NAME,
                callConnectedTrigger, observer.StartCallTimer);

            //  subscribe observer.StopCallTimer as IConnected state OnExit event handler
            callbackCoordinator.Subscribe(
                WorkflowDomain.StateWNP.OnExit.EVENT_NAME,
                leftMessageTrigger, observer.StopCallTimer);

            callbackCoordinator.Subscribe<Action<int>>(
                WorkflowDomain.TransitionWP.OnInternalWP.EVENT_NAME,
                setVolumeTrigger, observer.OnSetVolume);

            callbackCoordinator.Subscribe<Action>(
                WorkflowDomain.TransitionWP.OnInternalWP.EVENT_NAME,
                muteMicrophoneTrigger, observer.OnMute);

            callbackCoordinator.Subscribe<Action>(
                WorkflowDomain.TransitionWP.OnInternalWP.EVENT_NAME,
                unmuteMicrophoneTrigger, observer.OnUnmute);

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
                TransitionObserver.FormatTransition(nameService,callDialedTrigger),
                $"Callee: {callee}",
                TransitionObserver.FormatTransition(nameService,callConnectedTrigger),
                $"Call Started: {now}",
                $"Volume: {volume}",
                $"Speaker: Muted",
                TransitionObserver.FormatTransition(nameService,placeOnHoldTrigger),
                TransitionObserver.FormatTransition(nameService,takeOffHoldTrigger),
                $"Speaker: Unmuted",
                $"Call Ended: {now}",
                TransitionObserver.FormatTransition(nameService,leftMessageTrigger)];

            Assert.Equivalent(expected, observer.TransitionLog);
        }


    }
    public class TransitionObserver(DateTime now)
    {
        public static string FormatTransition(
            INameService nameService,
            MethodCallExpression methodCall)
        {
            var source = nameService.CreateName(methodCall.Object!.Type);
            var destination = nameService.CreateName(methodCall.Method.ReturnType);
            var trigger = nameService.CreateName(methodCall);
            return FormatTransition(source, trigger, destination);
        }
        public static string FormatTransition(string source, string trigger, string destination)
        {
            return $"{source}({trigger}) => {destination}";
        }
        private List<string> _transitionLog = [];
        public void Log(StateMachine<string, string>.Transition transition)
        {
            _transitionLog.Add(FormatTransition(transition.Source,transition.Trigger,transition.Destination));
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
            _transitionLog.Add($"Call Started: {now}");
        }

        public void StopCallTimer()
        {
            _transitionLog.Add($"Call Ended: {now}");
        }
        public List<string> TransitionLog => _transitionLog;
    }
}
