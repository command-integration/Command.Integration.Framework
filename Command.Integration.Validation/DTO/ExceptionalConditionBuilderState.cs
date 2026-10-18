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
    public record ExceptionalConditionBuilderSetting(
        MethodInfo Target,
        ParameterInfo Parameter,
        ValidationArgumentType ArgumentType,
        object? Argument,
        Type? StateDataType,
        string? StatePath,
        string? StateDelegateName
    ) : ConfigurationSetting();

    public record ValidationRuleTarget(
        MethodInfo Target) : ConfigurationSetting();
    public class ExceptionalConditionBuilderState(
        MethodInfo method)
    {
        public MethodInfo Method { get; private set; } = method;
        public ParameterInfo?  Parameter { get; set; }
        public ValidationArgumentType ArgumentType { get; set; } = ValidationArgumentType.Value;
        public List<ExceptionalConditionArgument> Arguments { get; set; } = [];
        public Type? StateDataType { get; set; }
        public string? StatePath { get; set; }
        public string? StateDelegateName { get; set; }
        public Type? OpenImplementationType { get; internal set; }
    }
}
