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

using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using ErrorManagement;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Callback.Implementation
{
    internal class CallbackReceiptor :
        ICallbackReceiptor
    {
        public void Dispatch(
            ICallbackCoordinationContext context, 
            MethodCallExpression methodCall,
            string eventId,
            object?[] payload)
        {

            var nameService = context.GetNameService();
            IEnumerable<Delegate>? delegates = null;
            var state = nameService.CreateName(ComputeState(eventId, methodCall));
            var payloadSignature = nameService.CreateName(methodCall.Method);
            var transition = $"{methodCall.Method.Name}:{payloadSignature}";
            
            // Note: if payload is empty and method underlying method call is not the
            // source puts the eventType metadata as payload we determine what exactly
            // the payload is by analyzing it and the methodCall

            // the original payload
            Type[] argumentList = [..methodCall.Method.GetParameters()
                .Select(p=>p.ParameterType)];

             //only payload of length one is ambigous
             var regularPayload = payload.Length != 1
                || payload.Length == 1 && payload[0] == null
                || (argumentList.Length == 1 && !payload[0]!.GetType().IsValueType)
                || (argumentList.Length == 1 && payload[0]!.GetType().IsValueType 
                    && payload[0]!.GetType() != typeof(TransitionStage));
            if (regularPayload)
            {
                //  this is a regular transition with payload event that should be
                //  dispatched to any call back with a matching argument list

                //  1.  identify the responsive delegate type frem method call
                var delegateType = methodCall.ToActionDelegate(out _);
                var delegateName = nameService.CreateName(delegateType);

                //  2.  use name service to pass the delegate name as parameter
                //  Note: multiple callbacks with the same signature will be semoned 
                delegates = context.GetCallbacks(
                    eventId, $"{state}.{transition}",
                    delegateName);
            }
            else
            {
                // this is the case when the server has raised an action event with payload
                // carrying the eventType information
                var delegateName = nameService.CreateName(typeof(Action));
                delegates = context.GetCallbacks(eventId,$"{state}.{transition}",
                    (TransitionStage)payload[0]!, delegateName);

                //remove the metadata from payload
                payload = [];
            }

            var delegateMetadata = delegates.Select(d => $"Type: {d.GetType().GetFullName()}, Name: " +
            $"{d.Method.Name}, Arguments: {string.Join(",", d.Method.GetParameters().Select(p => $"{p.ParameterType} {p.Name}"))}, " +
            $"Payload: {string.Join(",", payload)}");
            Console.WriteLine($"{nameof(CallbackReceiptor).ToUpper()} - EventId: {eventId}, State: {state}, Transition: {transition}" +
                $"{Environment.NewLine}Delegates:{string.Join(Environment.NewLine, delegateMetadata)}");

            // now invoke the identified delegates
            foreach (var @delegate in delegates)
            {
                @delegate.DynamicInvoke(payload);
            }
        }

        public void Subscribe<TTargetDelegate>(
            ICallbackCoordinationContext context,
            string eventId,
            MethodCallExpression methodCall,
            Delegate callback)
            where TTargetDelegate : Delegate
        {
            //  1.  determine the type of the delegate. It could be either an Action
            //      or Action<MethodCallExpression>, i.e, it suffices the check wheter
            //      it is generic type or not

            Type expectedDelegate = methodCall.ToActionDelegate(out _);
            Type callbackType = callback.GetType();
            //  2.  make sure that source delegate matches the action delegate
            //      forwarded to the dispatcher
            ErrorManagementExtension.Create()
                .When(() => typeof(TTargetDelegate) != expectedDelegate)
                .Notify(ERRORS.SHOULD_BE_OF_TYPE, $"delegate {nameof(TTargetDelegate)}", 
                    typeof(TTargetDelegate).GetFullName(),
                    $"of the same argument list as {nameof(methodCall)}. " +
                    $"Use the non-generic overload to override {nameof(methodCall)} " +
                    "with Action delegate.")
                .When(() => callbackType != expectedDelegate
                    && callbackType != typeof(Action))
                .Notify(ERRORS.SHOULD_BE_OF_TYPE, "Delegate",
                    nameof(callback), expectedDelegate.GetFullName())
                .Throw<ArgumentException>();

            //  3.  store subscription 
            var nameService = context.GetNameService();
            var state = nameService.CreateName(ComputeState(eventId, methodCall));
            var transition = $"{methodCall.Method.Name}:{nameService.CreateName(methodCall.Method)}";
            var delegateName = nameService.CreateName(callback.GetType());
            context.AddCallback(eventId, $"{state}.{transition}",
                delegateName, callback);

            //  DEBUGGING - check callback is properly added
            var delegates = context.GetCallbacks(eventId, $"{state}.{transition}", delegateName)
                .Where(d=>d.GetType()==callback.GetType());
            Console.WriteLine($"{nameof(CallbackReceiptor.Subscribe).ToUpper()} EventId: {eventId}" +
                $"{Environment.NewLine}State: {state}, Transition: {$"{methodCall.Method.Name}:{nameService.CreateName(methodCall.Method)}"}" +
                $"{Environment.NewLine}{string.Join(Environment.NewLine, delegates.Select(d => d.GetType().GetFullName()))}");

        }

        //  explicitly state the event the action delegate responds to remove. The
        //  ambiguity that stems out of our desire to monitor transition agnostic events
        //  (enter,exit, activated, deactivated) and transitions with no payload
        //  (the transiton signature matches with the delegate signature). Taking into
        //  account the fact that the event source can only provide the transition
        //  signature associated with the event, this ambiguity requires resolution
        //  mechanism based on the intent of the client hooking the delegate 
        public void Subscribe(ICallbackCoordinationContext context,
            string eventId,
            MethodCallExpression methodCall,
            Action callback,
            TransitionStage eventType)
        {
            //  1.  validate that methodCall and eventType are compatble
            int nArgs = methodCall.Method.GetParameters().Length;
            bool compatible = (eventType == TransitionStage.Transition
                    && nArgs == 0)
                || (eventType == TransitionStage.Exit
                    && methodCall.Object!.Type != methodCall.Method.ReturnType)
                || (eventType == TransitionStage.Enter
                    && methodCall.Object!.Type != methodCall.Method.ReturnType);

            ErrorManagementExtension.Create()
                .When(() => !compatible)
                .Notify(ERRORS.SHOULD_BE, $"{eventType} of {nameof(eventType)}",
                    $" compatible with the transition {methodCall.Object.Type.Name}(" +
                    $"{nArgs} args) => {methodCall.Method.ReturnType.Name}")
                .Throw<ArgumentException>();

            //  2.  store callback
            var nameService = context.GetNameService();
            var state = nameService.CreateName(ComputeState(eventId, methodCall));
            var transition = $"{methodCall.Method.Name}:{nameService.CreateName(methodCall.Method)}";
            var delegateName = nameService.CreateName(callback.GetType());
            context.AddCallback(eventId, $"{state}.{transition}", eventType,
                delegateName, callback);

            //  DEBUGGING - check callback is properly added
            var delegates = context.GetCallbacks(eventId, $"{state}.{transition}", delegateName)
                .Where(d => d.GetType() == callback.GetType());
            Console.WriteLine($"{nameof(CallbackReceiptor.Subscribe).ToUpper()} EventId: {eventId}" +
                $"{Environment.NewLine}State: {state}, Transition: {$"{methodCall.Method.Name}:{nameService.CreateName(methodCall.Method)}"}" +
                $"{Environment.NewLine}{string.Join(Environment.NewLine, delegates.Select(d => d.GetType().GetFullName()))}");

        }

        public void Unsubscribe(
            ICallbackCoordinationContext context, 
            string eventId,
            MethodCallExpression methodCall,
            Delegate callback)
        {
            var nameService = context.GetNameService();
            var state = nameService.CreateName(ComputeState(eventId, methodCall));
            var transition = $"{methodCall.Method.Name}:{nameService.CreateName(methodCall.Method)}";
            context.RemoveCallbacks(eventId, $"{state}.{transition}",
                nameService.CreateName(callback.GetType()), callback);
        }

        private Type ComputeState(string eventId, MethodCallExpression call)
        {
            var dotIndex = eventId.IndexOf('.');
            var componentName = eventId[(dotIndex + 1)..];
            if (componentName.StartsWith("Entry"))
            {
                return call.Method.ReturnType;
            }
            
            return call.Object!.Type;
        }
    }
}
