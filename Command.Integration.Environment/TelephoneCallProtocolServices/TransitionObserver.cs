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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.Time;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.FiniteStateMachine;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Environment.TelephoneCallProtocolServices
{
    public class TransitionObserver : IDisposable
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
        private readonly IEnvironmentContext _environment;

        public TransitionObserver(IEnvironmentContext environment)
        {
            _environment = environment;
        }
        public void Subscribe()
        { 
            var callbackCoordinator = _environment.GetModule<ICallbackCoordinator>();
            var routerMethod = ((Expression<Func<IStateEventRouter, Func<Type>>>)
                (e => e.Route)).SelectMethodExpression();

            //  subscribe observer.Log method as an OnTransitionCompleted event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnTransitionCompleted,
                Action<MethodCallExpression>, TransitionObserver>(
                    e => e.TransitionCompleted,
                    d => d.Log,
                    this);

            //  subscribe observer.OnDialed as IRinging state OnEntryFrom event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom,
                IOffHook, Func<string, IRinging>, TransitionObserver, Action<string>>(
                    e => e.CallDialed,
                    d => d.OnDialed,
                    this);

            //  subscribe observer.StateCallTimer as IConnected state OnEntry event handler
            callbackCoordinator.Subscribe<WorkflowDomain.OnEntry, Action, TransitionObserver, Type>(
                e => e.Entry,
                d => d.StartCallTimer,
                this,
                routerMethod, typeof(IConnected));

            //  subscribe observer.StopCallTimer as IConnected state OnExit event handler
            callbackCoordinator.Subscribe<
                WorkflowDomain.OnExit, Action, TransitionObserver, Type>(
                e => e.Exit,
                d => d.StopCallTimer,
                this,
                routerMethod, typeof(IConnected));

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<int, IConnected>, TransitionObserver, Action<int>>(
                state => state.SetVolume, d => d.OnSetVolume, this);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.MuteMicrophone, d => d.OnMute, this);

            callbackCoordinator.Subscribe<WorkflowDomain.OnInternal,
                IConnected, Func<IConnected>, TransitionObserver, Action>(
                state => state.UnmuteMicrophone, d => d.OnUnmute, this);

        }

        public void Log(MethodCallExpression transition)
        {
            var clock = _environment.GetModule<ICommandClock>();
            _transitionLog.Add(FormatTransition(
                transition.Object!.Type,
                transition.Method,
                transition.Method.ReturnType));
            clock.Stop();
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
            var clock = _environment.GetModule<ICommandClock>();
            _transitionLog.Add($"Call Started: {clock.GetTime()}");
        }

        public void StopCallTimer()
        {
            var clock = _environment.GetModule<ICommandClock>();
            _transitionLog.Add($"Call Ended: {clock.GetTime()}");
        }
        public List<string> TransitionLog => _transitionLog;

        public void Build()
        {
        }

        public void Dispose()
        {
            var callbackCoordinator = _environment.GetModule<ICallbackCoordinator>();
            callbackCoordinator.Unsubscribe(this);
        }
    }
}
