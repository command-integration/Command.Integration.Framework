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

using Command.Integration.Core.DTO;
using System.Reflection;

namespace Command.Integration.Validation.DTO
{
    public record struct ExceptionalConditionKey(
        string ConditionId,
        Type ExceptionType
    );

    public record ExceptionalConditionArgumentCollection
    (
        string ConditionId,
        Type ExceptionType,
        Type OpenImplementationType,
        IReadOnlyList<ExceptionalConditionArgument> Arguments
    ) : ConfigurationSetting(ConditionId);

    public abstract record ExceptionalConditionArgument(
        string ArgumentId,
        ValidationArgumentType ArgumentType);

    public record PredicateArgument
    (
        string ArgumentId,
        Type PredicateSource,
        MethodInfo Predicate,
        string[] argumentNames
    ) : ExceptionalConditionArgument(
        ArgumentId,
        ValidationArgumentType.Predicate);
    public record ComparisonValueArgument
    (
        string ArgumentId,
        ParameterInfo Parameter,
        object? ComparisonValue
    ): ExceptionalConditionArgument(
        ArgumentId, 
        ValidationArgumentType.Value);

    public record ComparisonStateArgument
    (
        string ArgumentId,
        Type StateSourceModule,
        ParameterInfo Parameter,
        MethodInfo ComparisonValueMethod
    ) : ExceptionalConditionArgument(
        ArgumentId,
        ValidationArgumentType.State);
}
