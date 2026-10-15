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
using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using ErrorManagement.DTO;
using System.Reflection;

namespace ErrorManagement.ExceptionalConditions.Implementation
{
    public class Coherent<TException>()
        : IExceptionalCondition<TException>, IConfigurable
        where TException : Exception
    {
        private PredicateArgument Argument { get; set; }
        public string Message => $" Values of {string.Join(',', Argument.argumentNames.Select(a => $"'{a}'"))} " +
                $"are inconsistent.";
        public string NegativeMessage => $" Values of {string.Join(',', Argument.argumentNames.Select(a => $"'{a}'"))} " +
                $"are consistent.";

        public void Configure(ConfigurationSetting settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            if (settings is PredicateArgument argument)
            {
                Argument = argument;
            }
            else
            {
                throw new ArgumentException(
                    $"{nameof(settings)} should be of {typeof(PredicateArgument).GetFullName()}");
            }
        }

        public bool IsValid(MethodInfo method, object?[] arguments)
        {
            var predicate = Argument.Predicate;
            return predicate is not null && predicate(arguments);
        }
    }
}
