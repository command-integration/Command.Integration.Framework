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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Validation.DTO;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionalConditions.Implementation
{
    public class Coherent<TException>(IExceptionalConditionContext context)
        : IExceptionalCondition<TException>, IConfigurable
        where TException : Exception
    {
        private PredicateArgument Argument => (PredicateArgument)context.GetArguments()[0];
        public string Message => context.GetMessage(typeof(Coherent<>));
        public string NegativeMessage => context.GetNegativeMessage(typeof(Coherent<>));

        public string? Protocol => context.GetConditionId();

        public void Configure(ConfigurationSetting settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            if (settings is ExceptionalConditionArgumentCollection arguments)
            {
                if (arguments.OpenImplementationType.Equals(typeof(Equal<>))
                    && arguments.Arguments.Count == 1
                    && (arguments.Arguments[0] is PredicateArgument))
                {
                    var propositionState = new PropositionState(
                        arguments.ConditionId, arguments.OpenImplementationType,
                        arguments.ExceptionType, [.. arguments.Arguments],
                        $"Values of {string.Join(',', Argument.argumentNames.Select(
                            a => $"'{a}'"))} are inconsistent.",
                        $"Values of {string.Join(',', Argument.argumentNames.Select(
                            a => $"'{a}'"))} are consistent.");
                    context.SetPropositionState(propositionState);
                }
            }
            else
            {
                throw new ArgumentException(
                    $"{nameof(settings)} should be of " +
                    $"{typeof(ExceptionalConditionArgumentCollection).GetFullName()} " +
                    $"with exactly one {nameof(PredicateArgument)} argument.");
            }
        }

        public bool IsValid(MethodInfo method, object?[] arguments)
        {
            var predicate = Argument.Predicate;
            var sourceModuleType = Argument.PredicateSource;
            var sourceModule = context.GetStateModule(sourceModuleType);
            var predicateFunction = SourceModuleCallCache.GetOrAdd(sourceModuleType, predicate);
            return (bool)predicateFunction(sourceModule,arguments)!;
        }

        public void Reset()
        {
            context.Reset();
        }
    }
}
