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

using Command.Integration.Core.Extensions;
using Command.Integration.Core.Utility;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using System.Linq.Expressions;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ArgumentHandler
        : IArgumentHandler
    {
        public void Argument<TParameter>(IExceptionalConditionBuilderContext context, Type type, TParameter? comparisonValue)
        {
            var state = context.GetBuilderState();
            var openImplementationType = state.OpenImplementationType;
            ComparisonValueArgument<TParameter> valueArgument = new(
                state.Parameter!, comparisonValue, openImplementationType);
            state.Arguments.Add(valueArgument);
        }

        public void Argument<TData, TParameter>(IExceptionalConditionBuilderContext context, 
            Expression<Func<TData, TParameter?>> stateArgumentSelector, TData stateData)
        {
            var state = context.GetBuilderState();
            var statePath = stateArgumentSelector.ToPath();
            
            // creating the cache key to access the compiled state delegate
            string[] stateDelegateSignature = [
                typeof(TData).AssemblyQualifiedName!,
                statePath
            ];

            // hash to suffix the delegate key, with its distinguishing features
            string stateDelegateFingerPrint = NameServiceHelpers.GetFingerPrintHash(
                stateDelegateSignature);

            // store the key
            var stateDelegateName = $"{typeof(TData).Name}_{stateDelegateFingerPrint}";

            // transform the original lambda to give the delegate uniform interface
            Func<object, object?> stateDelegate = ConvertDelegateSignature(stateArgumentSelector);
            StateArgumentsCache.Add(stateDelegateName, stateDelegate);
            ComparisonStateArgument<TData, TParameter> stateArgument = new(
                state.Parameter!, stateDelegateName, 
                stateData,statePath,
                state.OpenImplementationType);
            state.Arguments.Add(stateArgument);
        }

        private Func<object, object?> ConvertDelegateSignature<TData, TParameter>(
            Expression<Func<TData, TParameter?>> comparisonState)
        {
            ParameterExpression targetInput = Expression.Parameter(typeof(object), "state");

            // convert to TData before invoking the source lambda
            Expression convertedTargetInput = Expression.Convert(targetInput, typeof(TData));

            // invoke the source delegate
            InvocationExpression sourceInvocation = Expression.Invoke(comparisonState, convertedTargetInput);

            // box the invocation result
            UnaryExpression targetBody = Expression.Convert(sourceInvocation, typeof(object));

            // create the targetDelegate and compile
            return Expression.Lambda<Func<object, object?>>(targetBody, targetInput).Compile();
        }

    }
}
