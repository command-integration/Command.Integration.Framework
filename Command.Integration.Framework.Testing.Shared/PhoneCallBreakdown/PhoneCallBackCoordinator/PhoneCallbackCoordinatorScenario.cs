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
using Command.Integration.Core.Bridge.Callback.Implementation;
using Command.Integration.Core.Context;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.EventBase;
using Command.Integration.StateMachine.FiniteStateMachine;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallBackCoordinator
{
    public class PhoneCallbackCoordinatorScenario : IDisposable
    {
        private readonly (MethodCallExpression methodCall, object?[] payload)[] _phoneCallTestData;
        private readonly ExecutionSessionSimulator _session;
        private void WireServiceBridgeEvents()
        {
            var callbackCoordinator = _session.GetRequiredService<ICallbackCoordinator>();
            var nameService = _session.GetRequiredService<INameService>();
            var observer = _session.GetRequiredService<TransitionObserver>();
            var routerMethod = ((Expression<Func<IStateEventRouter, Func<Type>>>)
                (e => e.Route)).SelectMethodExpression();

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
                e => e.Entry,
                d => d.StartCallTimer,
                observer,
                routerMethod, typeof(IConnected));

            //  subscribe observer.StopCallTimer as IConnected state OnExit event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnExit, Action, TransitionObserver, Type>(
                e => e.Exit,
                d => d.StopCallTimer,
                observer,
                routerMethod, typeof(IConnected));

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<int, IConnected>, TransitionObserver, Action<int>>(
                state => state.SetVolume, d => d.OnSetVolume, observer);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.MuteMicrophone, d => d.OnMute, observer);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.UnmuteMicrophone, d => d.OnUnmute, observer);
        }

        public PhoneCallbackCoordinatorScenario()
        {
            _session = new ExecutionSessionSimulator(
                services =>
                {
                    services.AddIntegrationCoreServices();
                    services.AddCoreDataContextServices();
                    services.AddCoreCallbackCoordinationServices();
                    services.AddSingleton<TransitionObserver>();
                    services.AddSingleton<ICallbackCoordinator,CallbackCoordinator>();
                    services.AddSingleton<ICallbackCoordinatorInternal>(
                        sp => (ICallbackCoordinatorInternal)sp.GetRequiredService<ICallbackCoordinator>());
                }, new(typeof(ICommandClock)), new(typeof(INameService)), new(typeof(ICallbackCoordinator)), 
                new(typeof(ICallbackCoordinatorInternal)), new(typeof(TransitionObserver)), 
                new(typeof(IStoredSettings<Type>)));

            var callDialed = ((Expression<Func<IOffHook, Func<string, IRinging>>>)
                (s => s.CallDialed)).SelectMethodExpression();
            var enterConnected = typeof(StateEventHandlerBase).GetMethod(
                nameof(StateEventHandlerBase.Entry))!.ToCallExpression(
                typeof(WorkflowDomain.OnEntry));
            var connected = ((Expression<Func<IRinging, Func<IConnected>>>)
                (s => s.CallConnected)).SelectMethodExpression();
            var setVolume = ((Expression<Func<IConnected, Func<int, IConnected>>>)
                (s => s.SetVolume)).SelectMethodExpression();
            var mute = ((Expression<Func<IConnected, Func<IConnected>>>)
                (s => s.MuteMicrophone)).SelectMethodExpression();
            var hold = ((Expression<Func<IConnected, Func<IOnHold>>>)
                (s => s.PlaceOnHold)).SelectMethodExpression();
            var takeOffHold = ((Expression<Func<IOnHold, Func<IConnected>>>)
                (s => s.TakeOffHold)).SelectMethodExpression();
            var unmute = ((Expression<Func<IConnected, Func<IConnected>>>)
                (s => s.UnmuteMicrophone)).SelectMethodExpression();
            var exitConnected = typeof(StateEventHandlerBase).GetMethod(
                nameof(StateEventHandlerBase.Exit))!.ToCallExpression(
                typeof(WorkflowDomain.OnExit));
            var leftMessage = ((Expression<Func<IConnected, Func<IOffHook>>>)
                (s => s.LeftMessage)).SelectMethodExpression();
            var end = ((Expression<Func<IOffHook, Action>>)
                (s => s.End)).SelectMethodExpression();
            var router = new Router();
            _phoneCallTestData = [
                (methodCall:callDialed, payload: ["Callee"]),
                (methodCall:WorkflowDomain.TransitionCompleted, payload: [callDialed]),
                (methodCall:enterConnected, payload: [router]),
                (methodCall:WorkflowDomain.TransitionCompleted, payload: [connected]),
                (methodCall:setVolume, payload: [75]),
                (methodCall:mute, payload: []),
                (methodCall:WorkflowDomain.TransitionCompleted, payload: [hold]),
                (methodCall:WorkflowDomain.TransitionCompleted, payload: [hold]),
                (methodCall:unmute, payload: []),
                (methodCall:exitConnected, payload: [router]),
                (methodCall:WorkflowDomain.TransitionCompleted, payload: [leftMessage])
            ];

        }

        public void Initialize() 
        {
            WireServiceBridgeEvents();
        }

        public void Execute()
        {
            var callbackCoordinatorInternal = _session
                .GetRequiredService<ICallbackCoordinatorInternal>();
            for (int i = 0; i < _phoneCallTestData.Length; i++)
            {

                callbackCoordinatorInternal!.Dispatch(
                    _phoneCallTestData[i].methodCall,
                    _phoneCallTestData[i].payload
                );
            }
        }

        public void Dispose()
        {
            _session.Dispose();
        }

        public class Router : IStateEventRouter
        {
            public Type Route()
            {
                return typeof(IConnected);
            }
        }
    }
}
