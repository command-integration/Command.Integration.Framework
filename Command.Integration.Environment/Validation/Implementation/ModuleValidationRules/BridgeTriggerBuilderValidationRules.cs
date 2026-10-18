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
using Command.Integration.Environment.Configuration;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using System.Linq.Expressions;

namespace Command.Integration.Environment.Validation.Implementation.ModuleValidationRules
{
    public class BridgeTriggerBuilderValidationRules
        : ModuleValidationRuleBase<IBridgeTriggerBuilder>
    {
        public override IEnumerable<ValidationConfigurationData> Create(IValidationEnvironmentContext context)
        {
            var ruleBuilder = context.GetValidationRuleBuilder();
            var method = typeof(IBridgeTriggerBuilder)
                .GetMethod(nameof(IBridgeTriggerBuilder.If));
            var descriptor = new ValidationConfigurationData(
                typeof(IBridgeTriggerBuilder),
                method,
                t => t.ForParameter("methodCall")
                    .WithArgument(typeof(MethodCallExpression), null)
                    .Not()
                    .ThrowWhen(typeof(Equal<,>))
                    .And()
                    .ForParameter("guard")
                    .WithArgument(typeof(Func<bool>), null)
                    .Not()
                    .ThrowWhen(typeof(Equal<,>))
                    .Build());
            return [descriptor];
        }
    }
}
