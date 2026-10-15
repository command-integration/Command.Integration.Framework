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
using ErrorManagement.ExceptionalConditions.Implementation;
using System.Linq.Expressions;
using System.Reflection;

namespace ErrorManagement.DTO
{
    public record ExceptionalConditionArgument(
        string Identifier,
        ValidationArgumentType ArgumentType,
        Type OpenImplementationType) : ConfigurationSetting();
    public record PredicateArgument
    (
        string MethodCallName,
        MethodInfo Method,
        Func<object?[], bool> Predicate,
        string[] argumentNames
    ) : ExceptionalConditionArgument(
        MethodCallName,
        ValidationArgumentType.Predicate,
        typeof(Coherent<>));
    public record ComparisonArgument(
        string Identifier,
        ParameterInfo Parameter,
        ValidationArgumentType ArgumentType,
        Type OpenImplementationType) : ExceptionalConditionArgument(
            Identifier,
            ArgumentType,
            OpenImplementationType);

    public record ComparisonValueArgument<TParameter>
    (
        ParameterInfo Parameter,
        TParameter? ComparisonValue,
        Type OpenImplementationType
    ): ComparisonArgument(
        $"{ComparisonValue}", 
        Parameter, 
        ValidationArgumentType.Value,
        OpenImplementationType);

    public record ComparisonStateArgument<TData, TParameter>
    (
        ParameterInfo Parameter,
        string StateDelegateName,
        TData ComparisonState,
        string StatePath,
        Type OpenImplementationType
    ) : ComparisonArgument(
        StateDelegateName, Parameter, 
        ValidationArgumentType.State, OpenImplementationType);
}
