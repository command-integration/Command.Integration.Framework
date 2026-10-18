using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Command.Integration.Validation.ExceptionBuilder;
using Microsoft.Extensions.DependencyInjection;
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

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    public static class ExceptionBuilderHelpers
    {

        public static IExceptionalCondition<TException> GetExceptionCondition<TException>(
            IExceptionBuilderContext exceptionBuilderContext,
            string conditionId)
            where TException : Exception
        {
            
            IExceptionalConditionBuilderContext exceptionalConditionBuilderContext =
                exceptionBuilderContext.GetExceptionalConditionBuilderContext();
            IExceptionalCondition<TException>? exceptionalCondition = exceptionalConditionBuilderContext
                .GetExceptionalCondition<TException>(conditionId);
            if(exceptionalCondition is null)
            {
                IExceptionalConditionFactory<TException> conditionFactory = exceptionalConditionBuilderContext
                    .GetExceptionalConditionFactory<TException>();
                exceptionalCondition = conditionFactory.Create(conditionId);
                exceptionalConditionBuilderContext.AddExceptionalCondition(
                    conditionId, exceptionalCondition);
            }
            return exceptionalCondition;
        }

        private static string Message<TException>(IExceptionalCondition<TException> condition)
            where TException : Exception
        {
            return condition.Message;
        }
    }
}