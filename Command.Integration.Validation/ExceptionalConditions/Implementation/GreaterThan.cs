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

using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Validation.DTO;
using System.Collections;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionalConditions.Implementation
{
    public class GreaterThan<TException>(IExceptionalConditionContext context)
        : IExceptionalCondition<TException>, IConfigurable
        where TException : Exception
    {
        private ExceptionalConditionArgument Argument => context.GetArguments()[0];

        public string Message => context.GetMessage(typeof(GreaterThan<>));

        public string NegativeMessage => context.GetNegativeMessage(typeof(GreaterThan<>));

        public string? Protocol => context.GetConditionId();

        public void Configure(ConfigurationSetting settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            if (settings is ExceptionalConditionArgumentCollection arguments)
            {
                if (arguments.OpenImplementationType.Equals(typeof(GreaterThan<>))
                    && arguments.Arguments.Count == 1
                    && (arguments.Arguments[0] is ComparisonValueArgument
                        || arguments.Arguments[0] is ComparisonStateArgument))
                {
                    string? message = null, negativeMessage = null;
                    if (arguments.Arguments[0] is ComparisonValueArgument value)
                    {
                        message = $"{value.Parameter.Name} should be greater than " +
                            $"{value.ComparisonValue}.";
                        negativeMessage = $"{value.Parameter.Name} should be less than or equal to " +
                            $"{value.ComparisonValue}.";

                    }
                    else if (arguments.Arguments[0] is ComparisonStateArgument state)
                    {
                        message = $"{state.Parameter.Name} should be greater than " +
                            $"the returned value of {state.ComparisonValueMethod.Name}() " +
                            $"@{state.StateSourceModule.Name}";
                        negativeMessage = $"{state.Parameter.Name} should be less than or equal to " +
                            $"the returned value of {state.ComparisonValueMethod.Name}() " +
                            $"@{state.StateSourceModule.Name}";
                    }
                    var propositionState = new PropositionState(
                        arguments.ConditionId, arguments.OpenImplementationType,
                        arguments.ExceptionType, [.. arguments.Arguments],
                        message!, negativeMessage!);
                    context.SetPropositionState(propositionState);
                }
            }
            else
            {
                throw new ArgumentException(
                    $"{nameof(settings)} should be of " +
                    $"{typeof(ExceptionalConditionArgumentCollection).GetFullName()} " +
                    $"with exactly one {nameof(ComparisonValueArgument)} or " +
                    $"{nameof(ComparisonStateArgument)} argument.");
            }
        }

        bool IValidationRule.IsValid(MethodInfo method, object?[] arguments)
        {
            object? parameterValue;
            object? comparisonValue;

            if (Argument is ComparisonValueArgument valueArgument)
            {
                parameterValue = arguments[valueArgument.Parameter.Position];
                comparisonValue = valueArgument.ComparisonValue;
            }
            else if (Argument is ComparisonStateArgument stateArgument)
            {
                // 1. value of parameter to validate
                parameterValue = arguments[stateArgument.Parameter.Position];

                // 2. obtain the source module for comparison value 
                var source = context.GetStateModule(stateArgument.StateSourceModule);

                // 3. get comparison value function from cache
                Func<object, object?, object?> comparisonValueFunc =
                    SourceModuleCallCache.GetOrAdd(
                        stateArgument.StateSourceModule,
                        stateArgument.ComparisonValueMethod);

                // 4. Execute comparisonValueFunc to get the comparison value
                comparisonValue = comparisonValueFunc(source, parameterValue);
            }
            else
            {
                throw new NotSupportedException();
            }

            return parameterValue is null && comparisonValue is null ||
                ((parameterValue is not null) 
                    && Comparer.Default.Compare(parameterValue,comparisonValue) > 1);
        }

        public void Reset()
        {
            context.Reset();
        }
    }
}
