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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Extensions;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.FiniteStateMachine;
using PhoneCallSample.Protocol;
using System.Linq.Expressions;

namespace PhoneCallSample.PhoneCall.Implementation
{
    public class CallService
        : ICallService, IServiceBridgeTerminal, IDisposable
    {
        private readonly ICallServiceContext _context;
        private readonly IServiceBridgeTerminal _terminal;
        public CallService(ICallServiceContext context)
        {
            _context = context;
            _terminal = new PhoneCallTerminal(context);
        }

        public void Build()
        {
            _terminal.Build();
        }

        public TTerminal Build<TTerminal>() where TTerminal : class
        {
            return _terminal.Build<TTerminal>();
        }

        public void Connect()
        {
            ICallHandler handler = _context.GetHandler();
            handler.Connect(_context);
        }

        public TValue Create<TValue>() where TValue : struct
        {
            return _terminal.Create<TValue>();
        }

        public void Dial(string callee)
        {
            ICallHandler handler = _context.GetHandler();
            handler.Dial(_context, callee);
        }

        public void Dispose()
        {
            var callbackCoordinator = _context.GetCallbackCoordinator();
            callbackCoordinator.Unsubscribe(this);
        }

        public void HangUp()
        {
            ICallHandler handler = _context.GetHandler();
            handler.HangUp(_context);
        }

        public void Mute()
        {
            ICallHandler handler = _context.GetHandler();
            handler.Mute(_context);
        }

        public void SetVolume(int volume)
        {
            ICallHandler handler = _context.GetHandler();
            handler.SetVolume(_context, volume);
        }

        public void Subscribe()
        {
            var callbackCoordinator = _context.GetCallbackCoordinator();
            var routerMethod = ((Expression<Func<IStateEventRouter, Func<Type>>>)
                (e => e.Route)).SelectMethodExpression();

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom,
                IOffHook, Func<string, IRinging>,
                CallService, Action<string>>(
                    e => e.CallDialed, c => c.Dial, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntry, Action, CallService,
                Type> (
                    e => e.Entry, c => c.Connect, this,
                    routerMethod, typeof(IConnected));

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, IConnected, Func<int, IConnected>,
                CallService, Action<int>>(
                state => state.SetVolume, c => c.SetVolume, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, IConnected, Func<IConnected>,
                CallService, Action>(
                state => state.MuteMicrophone, c => c.Mute, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, IConnected, Func<IConnected>,
                CallService, Action>(
                state => state.UnmuteMicrophone, c => c.Unmute, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnExit, Action, CallService, Type>(
                e => e.Exit, c => c.HangUp, this, routerMethod, typeof(IConnected));
        }

        public void Unmute()
        {
            ICallHandler handler = _context.GetHandler();
            handler.Unmute(_context);
        }
    }
}
