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

using Command.Integration.Validation.ExceptionBuilder;
using System.Reflection;

namespace Command.Integration.Framework.Testing.Shared.ValidationTests
{
    internal class ValidationRuleBuilderSimulation
        : IValidationRuleBuilder
    {
        public void Clear()
        {
        }

        public void OnAnd()
        {
        }

        public void OnForParameter(string parameterName)
        {
        }

        public void OnNot()
        {
        }

        public void OnOn(MethodInfo method)
        {
        }

        public void OnOr()
        {
        }

        public void OnThrowWhen(Type exception, string conditionId)
        {
        }

        public void OnThrowWhen(string conditionId)
        {
        }

        public void OnThrowWhen(Type openImplementationType, Type exception)
        {
        }

        public void OnThrowWhen(Type openImplementationType)
        {
        }

        public void OnThrowWhen(Type exception, string parameterName, string conditionId)
        {
        }

        public void OnThrowWhen(string parameterName, string conditionId)
        {
        }

        public void OnWithArgument(object? argument)
        {
        }

        public void OnWithArgument(Type stateType, MethodInfo argumentMethod)
        {
        }

        public void OnWithArgument(Func<object?[], bool> predicate, string[] parameterNames)
        {
        }

        public void OnWithArgument(Type sourceModuleType, MethodInfo predicateMethod, string[] parameterNames)
        {
        }

        public void Subscribe()
        {
        }
    }
}
