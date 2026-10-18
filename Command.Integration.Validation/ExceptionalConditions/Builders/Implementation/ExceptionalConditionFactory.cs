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
using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.DTO;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ExceptionalConditionFactory<TException>(
        IServiceProvider serviceProvider)
        : IExceptionalConditionFactory<TException>
        where TException : Exception
    {
        public IExceptionalCondition<TException> Create(string conditionId)
        {
            // resolve the context in which conditionId is mapped to the appropriate
            // ConfigurationSetting
            IExceptionalConditionBuilderContext context = serviceProvider
                .GetRequiredService<IExceptionalConditionBuilderContext>();

            // Fetch of the implementation class registered with conditionId
            ExceptionalConditionArgument argument = context.GetConfigurationSetting(conditionId);

            var implementationType = argument.ArgumentType switch
            {
                ValidationArgumentType.Value => argument.OpenImplementationType
                    .MakeGenericType(argument.GetType().GetGenericArguments()[0],
                        typeof(TException)),
                ValidationArgumentType.State => argument.OpenImplementationType
                    .MakeGenericType(argument.GetType().GetGenericArguments()[0],
                        argument.GetType().GetGenericArguments()[1],
                        typeof(TException)),
                ValidationArgumentType.Predicate => argument.OpenImplementationType
                    .MakeGenericType(typeof(TException)),
                _ => throw new NotImplementedException()
            };


            // Resolve exceptional condition and cast it to IConfigurable
            var implementation = (IConfigurable)serviceProvider.GetRequiredService(implementationType);

            // configure it
            implementation.Configure(argument);

            // and return it as IExceptionCondition<TException
            return (IExceptionalCondition<TException>)implementation;
        }
    }
}
