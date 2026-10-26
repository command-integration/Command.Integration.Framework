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
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Command.Integration.Framework.Testing.Shared.TestServices;
using Command.Integration.Workflow.Bridge.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Numerics;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallMediation
{
    public class PhoneCallMediationScenario
    {
        private object[] _phoneCallPayload;
        private ICommandClock _clock;
        private IClientBridge _bridge;
        public void Initialize(IServiceProvider Provider) 
        {
            
            // test data
            string callee = "Callee";
            int volume = 75;
            var moduleName = "PhoneCall";

            // acquire the clock module to control flow of time
            _clock = Provider.GetRequiredService<ICommandClock>();

            // 2.   acquire an IBridgeBuilder service
            var bridgeBuilder = Provider.GetRequiredService<IBridgeBuilder>();
            // 3.   setup workflow engine to be created with start state and
            //      complete state and transitions discovery  
            bridgeBuilder.CreateModule(moduleName);
            bridgeBuilder.Create<IOffHook>(DiscoveryOption.Complete, 15);

            // 7.   configure IOnHold as a sub-state of IConnected
            bridgeBuilder.ConfigureState<IOnHold>()
                .SubStateOf<IConnected>();

            // 8.   acquire a builder
            var builder = Provider.GetRequiredService<IBuilder>();

            // 9.   building the bridge
            _bridge = builder.Build<IClientBridge, ClientBridge>();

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
                IOffHook, Func<string, IRinging>, TransitionObserver, Action<string>>(
                    e => e.CallDialed,
                    d => d.OnDialed,
                    observer);

            //  subscribe observer.StateCallTimer as IConnected state OnEntry event handler
            callbackCoordinator.Subscribe<WorkflowDomain.OnEntry, Action, TransitionObserver, Type>(
                e => e.Enter, d => d.StartCallTimer, observer, e => e.StateEvent, typeof(IConnected));

            //  subscribe observer.StopCallTimer as IConnected state OnExit event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnExit, Action, TransitionObserver, Type>(
                e => e.Exit, d => d.StopCallTimer, observer, e => e.StateEvent, typeof(IConnected));

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<int, IConnected>, TransitionObserver, Action<int>>(
                state => state.SetVolume, d => d.OnSetVolume, observer);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.MuteMicrophone, d => d.OnMute, observer);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.UnmuteMicrophone, d => d.OnUnmute, observer);

            _phoneCallPayload = [
                callee,
                volume];
        }

        public void Execute()
        {

            var callee = (string)_phoneCallPayload[0];
            var volume = (int)_phoneCallPayload[1];

            // run test
            // 9.   calling the expected input sequence
            _clock.Stop();
            var startState = _bridge.Start<IOffHook>();
            var ringing = startState.CallDialed(callee);
            _clock.Stop();
            var connected = ringing.CallConnected();
            _clock.Stop();
            connected.SetVolume(volume);
            _clock.Stop();
            connected.MuteMicrophone();
            _clock.Stop();
            var onHold = connected.PlaceOnHold();
            _clock.Stop();
            onHold.TakeOffHold();
            _clock.Stop();
            connected.UnmuteMicrophone();
            _clock.Stop();
            connected.LeftMessage();
            _clock.Stop();
            startState.End();
        }
    }
}
