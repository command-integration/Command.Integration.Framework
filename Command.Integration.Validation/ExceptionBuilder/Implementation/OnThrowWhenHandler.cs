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

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class OnThrowWhenHandler
        : IOnThrowWhenHandler
    {
        public void OnThrowWhen(IExceptionBuilderContext context,
            Type exceptionType, string conditionId)
        {
            ExceptionBuilderState state = context.GetExceptionBuilderState();
            state.ExceptionType = exceptionType;
            state.ConditionId = conditionId;
            state.ExceptionalConditions.Add(
                new ExceptionalConditionNode(state.ExceptionType, state.NotFlag,
                    state.Operator == BooleanOperatorType.Or, conditionId)
                );
            state.Arguments.Clear();
            context.SetExceptionBuilderState(state);
        }

        public void OnThrowWhen(IExceptionBuilderContext context,
            Type openImplementationType, Type exceptionType)
        {
            ExceptionBuilderState state = context.GetExceptionBuilderState();
            state.OpenExceptionalConditionType = openImplementationType;            
            var conditionId = BuildExceptionalConditionArguments(context, openImplementationType);
            context.SetExceptionBuilderState(state);
            OnThrowWhen(context, exceptionType, conditionId);
        }

        private string BuildExceptionalConditionArguments(
            IExceptionBuilderContext context, Type openImplementationType)
        {
            var state = context.GetExceptionBuilderState();
            var conditionBuilder = context.GetDelegateSelector();
            var conditionId = conditionBuilder.Build(
                state.Target, state.Parameter,
                state.Arguments, openImplementationType);
            return conditionId;
        }
    }
}
