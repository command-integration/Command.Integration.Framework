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
using Command.Integration.Validation.DTO;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionalConditions.Implementation
{
    public class ExceptionalCondition<TException>(
        IExceptionalConditionContext context)
        : IExceptionalCondition<TException>, IConfigurable
        where TException : Exception
    {
        private IExceptionalCondition<TException>? _specificExceptionalCondition;
        public string Message => _specificExceptionalCondition!.Message;

        public string NegativeMessage => _specificExceptionalCondition!.NegativeMessage;

        public string? Protocol => context.GetConditionId();

        public void Configure(ConfigurationSetting settings)
        {
            if (settings is ExceptionalConditionArgumentCollection arguments)
            {
                _specificExceptionalCondition = context
                    .GetSpecificExceptionalCondition<TException>(
                    arguments.OpenImplementationType);
                ((IConfigurable)_specificExceptionalCondition!).Configure(settings);
            }
            else
            {
                throw new ArgumentException($"{nameof(settings)} shall be of " +
                    $"{nameof(ExceptionalConditionArgumentCollection)} type.");
            }
        }

        public bool IsValid(MethodInfo method, object?[] arguments)
        {
            return _specificExceptionalCondition!.IsValid(method, arguments);
        }

        public void Reset()
        {
            ((IConfigurable)_specificExceptionalCondition!).Reset();
        }
    }
}
