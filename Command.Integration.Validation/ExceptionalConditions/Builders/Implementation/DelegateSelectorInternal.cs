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

using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class DelegateSelectorInternal(IExceptionalConditionBuilderContext context) :
        IDelegateSelectorInternal
    {
        public string Build(
            MethodInfo target,
            ParameterInfo parameter,
            List<ExceptionalConditionArgument> arguments,
            Type openImplementationType)
        {
            IExceptionalConditionBuildHandler handler = context.GetExceptionalConditionBuildHandler();
            return handler.Build(context,target,parameter,arguments,openImplementationType);
        }
    }
}
