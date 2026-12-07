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

using Command.Integration.Core;
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class OnThrowWhenHandler
        : IOnThrowWhenHandler
    {
        public void OnThrowWhen(IExceptionBuilderContext context,
            Type exceptionType, string conditionId)
        {
            // since we are using previously compiled proposition, any propositional
            // arguments or predicates we have specified with respect to the current
            // proposition is discarded,
            var argumentBuilder = context.GetArgumentBuilder();
            argumentBuilder.PreCompiledProposition(conditionId);
            CreateTerm(context, exceptionType, conditionId);
        }

        public void OnThrowWhen(IExceptionBuilderContext context,
            Type openImplementationType, Type exceptionType)
        {
            var conditionBuilder = context.GetArgumentBuilder();
            var conditionId = conditionBuilder.Build(
                openImplementationType, exceptionType);

            // Add one more ExceptionalConditionNode
            CreateTerm(context, exceptionType, conditionId);
        }

        static void CreateTerm(
            IExceptionBuilderContext context, Type exceptionType, string conditionId)
        {

            // Add one more ExceptionalConditionNode
            ExceptionBuilderState state = context.GetExceptionBuilderState();
            var newTerm =
                new ExceptionalConditionNode(exceptionType, state.NotFlag,
                    state.Operator == BooleanOperatorType.Or, conditionId);
            state.ExceptionalConditions.Add(newTerm);
            context.SetExceptionBuilderState(state);
        }
    }
}
