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

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class RequestPayloadValidator
        : IValidationRule
    {
        public bool IsValid(MethodInfo method, object?[] arguments)
        {
            if(arguments.Length == 0)
            {
                return true;
            }

            Func<MethodInfo,object?[], Exception>? rule = ValidationRulesCache.GetRule(method);

            if(rule is null)
            {
                return false;
            }

            var exception = rule(method, arguments);
            if(exception != null) 
            {
                throw exception;
            }

            return false;
        }
    }
}
