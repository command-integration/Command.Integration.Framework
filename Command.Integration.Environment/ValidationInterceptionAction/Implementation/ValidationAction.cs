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
using Command.Integration.Core.Extensions;
using Command.Integration.Validation;
using System.Reflection;

namespace Command.Integration.Environment.FrameworkValidationRules.Implementation
{
    internal class ValidationAction(
        IValidationEnvironmentContext context
    ) : IValidationAction
    {
        public string Name => context.GetName();

        public bool IsGate => true;

        public InterceptionOutcome Execute(
            MethodInfo interceptedMethod, 
            object?[] payload)
        {
            var rule = ValidationRulesCache.GetRule(interceptedMethod)
                ?? throw new InvalidOperationException("No rule was defined on method " +
                $"'{interceptedMethod.Name}'{interceptedMethod.DeclaringType?.GetFullName()??""}.");
            var exception = rule!(interceptedMethod, payload);
            InterceptionOutcome outcome = new(
                exception != null,
                exception != null ? () => throw exception : null);
            return outcome;
        }
    }
}
