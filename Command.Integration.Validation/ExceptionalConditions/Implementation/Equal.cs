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
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionalConditions.Implementation
{
    public class Equal<TParameter,TException>
        : IComparison<TParameter, TException>, IConfigurable
        where TException: Exception
    {
        private ComparisonValueArgument<TParameter> Argument { get; set; }
        public string Message => $"{Argument.Parameter.Name} should be equal to " +
                $"{Argument.ComparisonValue}.";

        public string NegativeMessage => $"{Argument.Parameter.Name} should not be equal to " +
                $"{Argument.ComparisonValue}.";

        public void Configure(ConfigurationSetting settings)
        {
            if(settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            if (settings is ComparisonValueArgument<TParameter> argument)
            {
                Argument = argument;
            }
            else
            {
                throw new ArgumentException(
                    $"{nameof(settings)} should be of {typeof(ComparisonValueArgument<TParameter?>).GetFullName()}");
            }
        }

        bool IValidationRule.IsValid(MethodInfo method, object?[] arguments)
        {
            var argument = arguments[Argument.Parameter.Position];

            return argument is null && Argument.ComparisonValue is null
                || argument is TParameter parameterArgument
                && parameterArgument.Equals(Argument.ComparisonValue);
        }
    }

    public class Equal<TData, TParameter, TException>
        : IComparison<TData,TParameter, TException>, IConfigurable
        where TException : Exception
    {
        private ComparisonStateArgument<TData, TParameter> Argument { get; set; }
        public void Configure(ConfigurationSetting settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            if (settings is ComparisonStateArgument<TData,TParameter> argument)
            {
                Argument = argument;
            }
            else
            {
                throw new ArgumentException(
                    $"{nameof(settings)} should be of {typeof(ExceptionalConditionArgument).GetFullName()}");
            }
        }

        bool IValidationRule.IsValid(MethodInfo method, object?[] arguments)
        {
            var stateDelegate = StateArgumentsCache.GetStateArgument<TData, TParameter>(
                Argument.StateDelegateName)!;
            var comparisonArgument = Argument.ComparisonState;
            var callArgument = arguments[Argument.Parameter.Position];
            return callArgument is null && comparisonArgument is null
                || callArgument is TParameter parameterArgument && parameterArgument.Equals(comparisonArgument);
        }
        public string Message => $"{Argument.Parameter.Name} should be equal to " +
                $"the value @{Argument.StatePath}.";

        public string NegativeMessage => $"{Argument.Parameter.Name} should not be equal to " +
                $"the value @{Argument.StatePath}.";
    }
}
