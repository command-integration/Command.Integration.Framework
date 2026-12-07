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
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.DTO;
using System.Reflection;
using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Command.Integration.Core;

namespace Command.Integration.Environment.Configuration.ModuleValidationRules
{
    public class BridgeBuilderValidationRules
        : ModuleValidationRuleBase<IBridgeBuilder>       
    {
        public override IEnumerable<ValidationConfigurationData> Create(IConfigurationContext context)
        {
            var method =  typeof(IBridgeBuilder).GetMethod(
                nameof(IBridgeBuilder.SetMaximumSequenceLength))!;
            Func<ITarget,Func<MethodInfo, object?[], Exception>> func = (ITarget t) => 
                t.ForParameter("maximumSequenceLength")
                .WithArgument(0)
                .ThrowWhen(typeof(GreaterThan<>))
                .Build();
            var descriptor = new ValidationConfigurationData(
                typeof(IBridgeBuilder), method, func);
            return [descriptor];
        }
    }
}
