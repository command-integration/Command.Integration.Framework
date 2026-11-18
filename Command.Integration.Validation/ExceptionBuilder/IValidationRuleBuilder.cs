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

using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder
{
    public interface IValidationRuleBuilder
    {
        void OnOn(MethodInfo method);
        void OnForParameter(string parameterName);
        void OnWithArgument(Type argumentType, object? argument);
        void OnWithArgument(
            Type stateType, Type argumentType,
            object state, string stateDelegateName,
            string stateArgumentPath);
        void OnWithArgument(
            Func<object?[], bool> predicate,
            string[] parameterNames);
        void OnAnd();
        void OnNot();
        void OnOr();
        void OnThrowWhen(Type exception, string conditionId);
        void OnThrowWhen(string conditionId);
        void OnThrowWhen(Type openImplementationType, Type exception);
        void OnThrowWhen(Type openImplementationType);
        void OnThrowWhen(Type exception, string parameterName, string conditionId);
        void OnThrowWhen(string parameterName, string conditionId);
        void Subscribe();
    }
}