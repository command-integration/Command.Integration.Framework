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

using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Environment.Configuration;
using Command.Integration.Validation.ExceptionalConditions.Implementation;

namespace Command.Integration.Environment.Validation.Implementation.ModuleValidationRules
{
    public class CallbackCoordinatorValidationRules
        : ModuleValidationRuleBase<ICallbackCoordinator>
    {
        public override IEnumerable<ValidationConfigurationData> Create(IValidationEnvironmentContext context)
        {
            var ruleBuilder = context.GetValidationRuleBuilder();
            var method = typeof(ICallbackCoordinator).GetMethods()
                .Where(m => m.Name == nameof(ICallbackCoordinator.Subscribe)
                    && m.IsGenericMethod
                    && m.GetGenericArguments().Length == 4)
                .First();
            var descriptor = new ValidationConfigurationData(
                typeof(IBridgeTriggerBuilder),
                method,
                t => t.Coherent()
                    .WithArgument(
                        (object?[] data) =>
                        {
                            var routingMethod = data[3];
                            var route = data[4];
                            return !(routingMethod is null ^ route is null);
                        },
                        ["routingMethod", "route"])
                    .ThrowWhen(typeof(Coherent<>))
                    .Build()
            );
            return [descriptor];
        }
    }
}
