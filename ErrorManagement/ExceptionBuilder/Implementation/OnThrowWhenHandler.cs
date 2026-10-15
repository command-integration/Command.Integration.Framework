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

using ErrorManagement.DTO;

namespace ErrorManagement.ExceptionBuilder.Implementation
{
    internal class OnThrowWhenHandler
        : IOnThrowWhenHandler
    {
        public void OnThrowWhen(IExceptionBuilderContext context,
            Type exceptionType, string conditionId)
        {
            ExceptionBuilderState state = context.GetExceptionBuilderState();
            var exceptionalCondition = state.ExceptionalConditions.Last();
            exceptionalCondition.ExceptionType = exceptionType;
            exceptionalCondition.ConditionId = conditionId;
            state.Arguments.Clear();
        }

        public void OnThrowWhen(IExceptionBuilderContext context,
            Type openImplementationType, Type exceptionType)
        {
            var conditionId = BuildExceptionalConditionArguments(context, openImplementationType);
            OnThrowWhen(context, exceptionType, conditionId);
        }

        private string BuildExceptionalConditionArguments(
            IExceptionBuilderContext context, Type openImplementationType)
        {
            var state = context.GetExceptionBuilderState();
            var condition = state.ExceptionalConditions.Last();
            var conditionBuilder = context.GetDelegateSelector();
            var conditionId = conditionBuilder.Build(
                state.Target, condition.Parameter,
                state.Arguments, openImplementationType);
            state.Arguments.Clear();
            return conditionId;
        }
    }
}
