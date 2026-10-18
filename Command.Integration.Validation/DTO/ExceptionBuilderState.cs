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

using Command.Integration.Core.Exceptions;
using System.Reflection;

namespace Command.Integration.Validation.DTO
{
    public record ExceptionalConditionNode
    (
        Type ExceptionType,
        bool HasNot,
        bool HasOr,
        string ConditionId
    );

    public class ExceptionBuilderState
    {
        public ExceptionBuilderState(MethodInfo target)
        {
            Target = target;
        }
        public MethodInfo Target { get; private set; }
        public ParameterInfo? Parameter { get; set; }
        public Type ExceptionType { get; set; } = typeof(ArgumentException);
        public string? ConditionId { get; set; }
        public Type? OpenExceptionalConditionType { get; set; }
        public bool NotFlag { get; set; } = false;
        public BooleanOperatorType  Operator { get; set; } = BooleanOperatorType.None;
        public List<ExceptionalConditionArgument> Arguments { get; set; } = [];
        public List<ExceptionalConditionNode> ExceptionalConditions { get; } = [];
    }
}
