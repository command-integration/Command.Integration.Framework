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
using System.Reflection;
using System.Security.AccessControl;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ArgumentHandler
        : IArgumentHandler
    {
        public void Argument(IExceptionalConditionBuilderContext context, 
            object? argument) 
        {
            var state = context.GetBuilderState();
            ComparisonValueArgument valueArgument = new (
                state.Arguments.Count.ToString(), 
                state.Parameter!, argument)!;
            state.Arguments.Add(valueArgument);
        }

        public void Argument(IExceptionalConditionBuilderContext context, 
            Type sourceType, MethodInfo stateArgumentMethod)
        {
            var state = context.GetBuilderState();
            ComparisonStateArgument stateArgument = new(
                state.Arguments.Count.ToString(), sourceType, state.Parameter!, 
                stateArgumentMethod);

            state.Arguments.Add(stateArgument);
        }

        public void Argument(IExceptionalConditionBuilderContext context, 
            Type sourceModuleType, MethodInfo predicate, string[] parameterNames)
        {
            var state = context.GetBuilderState();
            PredicateArgument predicateArgument = new (
                state.Arguments.Count.ToString(), 
                sourceModuleType, predicate, parameterNames);
        }
    }
}
