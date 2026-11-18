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

using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallObserver
{
    internal class ObserverClientBridgeSimulator
        : IClientBridge
    {
        private readonly TransitionObserver transitionObserver;
        private readonly IClientBridgeContext context;
        public ObserverClientBridgeSimulator(
            IClientBridgeContext context,
            TransitionObserver transitionObserver)
        {
            this.context = context;
            this.transitionObserver = transitionObserver;
            var proxyHandler = context.GetNonTerminalProxyHandler();
            proxyHandler.RegisterFluentInterfaces(
                context,
                [
                    typeof(IOffHook),
                    typeof(IRinging),
                    typeof(IConnected),
                    typeof(IOnHold)
                ],
                this);
        }

        public string Protocol => string.Empty;

        public object? CaptureTerminalTransition(
            MethodInfo method, 
            object?[] arguments)
        {
            return null;
        }

        public object? CaptureTransition(MethodInfo method, object?[] arguments)
        {
            Func<(Delegate[]?, object?[][]?, Type)> result = method.Name switch
            {
                "Start" => () =>
                {
                    return (null, null, typeof(IOffHook));
                }
                ,
                "CallDialed" => () =>
                {
                    Delegate action = transitionObserver.OnDialed;
                    object?[] payload = ["Callee"];
                    Delegate logTransactionAction = transitionObserver.Log;
                    object?[] logPayload = [
                        ((Expression<Func<IOffHook,Func<string,IRinging>>>)
                            (s=>s.CallDialed)).SelectMethodExpression()];
                    return ([action, logTransactionAction], 
                        [payload, logPayload], typeof(IRinging));
                }
                ,
                "CallConnected" => () =>
                {
                    Delegate action = (Action)transitionObserver.StartCallTimer;
                    object?[] payload = [];
                    Delegate logTransactionAction = transitionObserver.Log;
                    object?[] logPayload = [
                        ((Expression<Func<IRinging,Func<IConnected>>>)
                            (s=>s.CallConnected)).SelectMethodExpression()];
                    return ([action, logTransactionAction],
                        [payload, logPayload], typeof(IConnected));
                }
                ,
                "SetVolume" => () =>
                {
                    Delegate action = (Action<int>)transitionObserver.OnSetVolume;
                    object?[] payload = [75];
                    return ([action], [payload], typeof(IConnected));
                }
                ,
                "MuteMicrophone" => () =>
                {
                    Delegate action = (Action)transitionObserver.OnMute;
                    object?[] payload = [];                    
                    return ([action], [payload], typeof(IConnected));
                }
                ,
                "PlaceOnHold" => () =>
                {
                    Delegate logTransactionAction = transitionObserver.Log;
                    object?[] logPayload = [
                        ((Expression<Func<IConnected,Func<IOnHold>>>)
                            (s=>s.PlaceOnHold)).SelectMethodExpression()];
                    return ([logTransactionAction], [logPayload], typeof(IOnHold));
                }
                ,
                "TakeOffHold" => () =>
                {
                    Delegate logTransactionAction = transitionObserver.Log;
                    object?[] logPayload = [
                        ((Expression<Func<IOnHold,Func<IConnected>>>)
                            (s=>s.TakeOffHold)).SelectMethodExpression()];
                    return ([logTransactionAction], 
                        [logPayload], typeof(IConnected));
                }
                ,
                "UnmuteMicrophone" => () =>
                {
                    Delegate action = (Action)transitionObserver.OnUnmute;
                    object?[] payload = [];
                    return ([action], 
                        [payload], typeof(IConnected));
                }
                ,
                "LeftMessage" => () =>
                {
                    Delegate action = (Action)transitionObserver.StopCallTimer;
                    object?[] payload = [];
                    Delegate logTransactionAction = transitionObserver.Log;
                    object?[] logPayload = [
                        ((Expression<Func<IConnected,Func<IOffHook>>>)
                            (s=>s.LeftMessage)).SelectMethodExpression()];
                    return ([action, logTransactionAction], 
                    [payload, logPayload], typeof(IOffHook));
                }
                ,
                _ => throw new NotSupportedException()
            };
            (var actions, var payloads, var proxyType) = result();
            if (actions != null || payloads != null)
            {
                foreach (var actionPayload in actions!.Zip(payloads!))
                {
                    actionPayload.First.DynamicInvoke(actionPayload.Second);
                }
            }
            var handler = context.GetNonTerminalProxyHandler();
            return handler.GetProxy(context, proxyType);
        }

        TStartState IClientBridge.Start<TStartState>()
        {
            var handler = context.GetNonTerminalProxyHandler();
            return (TStartState)handler.GetProxy(context,typeof(TStartState));
        }
    }
}
