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

using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using PhoneCallSample.PhoneSubscription;
using System.Reflection;

namespace PhoneCallSample.ValidationRules
{
    internal class SubscriptionValidationRule
        : ModuleValidationRuleBase<ISubscription>
    {
        public override IEnumerable<ConfigurationData> Create(IConfigurationContext context)
        {
            var method = typeof(ISubscription).GetMethod(
                nameof(ISubscription.Log))!;
            Func<ITarget, Func<MethodInfo, object?[], Exception>> func = (ITarget t) =>
                t.ForParameter("callData")
                .WithArgument(null)
                .Not()
                .ThrowWhen(typeof(Equal<>))
                .Build();
            var descriptor = new ValidationConfigurationData(
                typeof(ISubscription), method, func);
            return [descriptor];
        }
    }
}
