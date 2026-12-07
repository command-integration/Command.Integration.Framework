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
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Environment.Configuration.ModuleValidationRules
{
    public class CallbackCoordinatorInternalValidationRules
        : ModuleValidationRuleBase<ICallbackCoordinatorInternal>
    {
        public override IEnumerable<ConfigurationData> Create(IConfigurationContext context)
        {
            // target: Dispatch(MethodCallExpression methodCall, object?[] arguments) method
            // check if the context has a subscription for methodCall
            // if it has routing method (routingMethodCall) then
            // payload.Length == methodCall.Method.GetParameters().Length
            // + routingMethodCall.Method.GetParameters().Length + 1
            var method = typeof(ICallbackCoordinatorInternal).GetMethod(
                nameof(ICallbackCoordinatorInternal.IsCoherent))!;
            Func<ITarget, Func<MethodInfo, object?[], Exception>> func = (ITarget t) =>
                t.Coherent()
                .WithArgument(
                    typeof(ICallbackCoordinatorInternal), 
                    method,
                    ["methodCall", "arguments"])
                .ThrowWhen(typeof(Coherent<>), typeof(InvalidOperationException))
                .Build();
            var descriptor = new ValidationConfigurationData(
                typeof(ICallbackCoordinatorInternal), method, func);
                return [descriptor];
        }
    }
}
