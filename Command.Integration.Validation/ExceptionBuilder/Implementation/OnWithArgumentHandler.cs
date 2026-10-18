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
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class OnWithArgumentHandler
        : IOnWithArgumentHandler
    {
        public void Argument(IExceptionBuilderContext context, Type argumentType, 
            object? argument)
        {
            var state = context.GetExceptionBuilderState();
            state.Arguments.Add(
                (ExceptionalConditionArgument)Activator.CreateInstance(
                    typeof(ComparisonValueArgument<>).MakeGenericType(argumentType),
                    state.Parameter,
                    argument,
                    null // Note this is for the OpenImplementationType property of ComparisonValueArgument
                )!
            );
            context.SetExceptionBuilderState( state );
        }

        public void Argument(
            IExceptionBuilderContext context, Type stateType, Type argumentType, 
            object stateArgument, string stateDelegateName, 
            string stateArgumentPath)
        {
            var state = context.GetExceptionBuilderState();
            state.Arguments.Add(
                (ExceptionalConditionArgument)Activator.CreateInstance(
                    typeof(ComparisonStateArgument<,>).MakeGenericType(
                        argumentType,stateType),
                    state.Parameter,
                    stateDelegateName,
                    stateArgumentPath,
                    null // Note this is for the OpenImplementationType property of ComparisonStateArgument
                )!
            );
            context.SetExceptionBuilderState ( state );
        }

        public void Argument(IExceptionBuilderContext context, 
            Func<object?[], bool> predicate,
            string[] parameterNames)
        {
            var state = context.GetExceptionBuilderState();
            INameService nameService = context.GetNameService();

            state.Arguments.Add(
                new PredicateArgument(
                    nameService.CreateName(state.Target),
                    state.Target,
                    predicate,parameterNames));
            context.SetExceptionBuilderState( state );
        }
    }
}
