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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.Configuration;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Environment.Validation.Implementation.ModuleValidationRules
{
    public class CallbackCoordinatorInternalValidationRules( IServiceProvider serviceProvider)
        : ModuleValidationRuleBase<ICallbackCoordinatorInternal>
    {
        private bool IsCoherent(object?[] payload)
        {
            // payload has the expected shape
            if (payload.Length != 2
                && (payload[0] is null
                    || payload[0] is not MethodCallExpression
                    || payload[1] is null
                    || payload[1] is not object?[]))
                return false;

            // get the subscription in the state
            var context = serviceProvider.GetRequiredService<ICallbackCoordinationContext>();
            var methodCall = (MethodCallExpression)payload[0]!;
            var subscription = context.GetSubscription(methodCall);
            if (subscription is null) return true;

            // check the event payload (second argument) has the expected shape
            var eventPayload = (object?[])payload[1]!;
            return (subscription.RoutingCall is null
                    && eventPayload.Length == methodCall.Method.GetParameters().Length)
                || (subscription.RoutingCall is not null
                    && eventPayload.Length == methodCall.Method.GetParameters().Length
                        + subscription.RoutingCall.Method.GetParameters().Length + 1);
        }

        public override IEnumerable<ValidationConfigurationData> Create(IValidationEnvironmentContext context)
        {
            // target: Dispatch(MethodCallExpression methodCall, object?[] arguments) method
            // check if the context has a subscription for methodCall
            // if it has routing method (routingMethodCall) then
            // payload.Length == methodCall.Method.GetParameters().Length
            // + routingMethodCall.Method.GetParameters().Length + 1
            var method = typeof(ICallbackCoordinatorInternal).GetMethod(
                nameof(ICallbackCoordinatorInternal.Dispatch))!;
            Func<ITarget, Func<MethodInfo, object?[], Exception>> func = (ITarget t) =>
                t.Coherent()
                .WithArgument(IsCoherent, ["methodCall", "arguments"])
                .ThrowWhen(typeof(Coherent<>), typeof(InvalidOperationException))
                .Build();
            var descriptor = new ValidationConfigurationData(
                typeof(ICallbackCoordinatorInternal), method, func);
                return [descriptor];
        }
    }
}
