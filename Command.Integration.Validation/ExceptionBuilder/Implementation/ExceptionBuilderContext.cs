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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Context;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.NameService;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class ExceptionBuilderContext(
        IOnAndHandler andHandler,
        IOnNotHandler notHandler,
        IOnOrHandler orHandler,
        IOnThrowWhenHandler throwWhenHandler,
        IServiceScopeFactory scopeFactory,
        IExceptionBuildHandler exceptionBuildHandler,
        IOnForParameterHandler forParameterHandler,
        IOnWithArgumentHandler withArgumentHandler,
        IOnOnHandler onHandler,
        IContext context,
        IEnvironmentContext environmentContext)
        : IExceptionBuilderContext
    {
        public void SetExceptionBuilderState(ExceptionBuilderState state)
        {
            if (context.HasStorage<ExceptionBuilderState>())
            {
                context.Write<Type, ExceptionBuilderState>(state);
            }
            else
            {
                context.Store(_ => typeof(ExceptionBuilderState),state);
            }
        }

        public ExceptionBuilderState GetExceptionBuilderState()
        {
            var state = context.Read<Type, ExceptionBuilderState>(
                    typeof(ExceptionBuilderState))
            ?? throw new InvalidOperationException(
                $"No {nameof(ExceptionBuilderState)} is found!.");
            return state;
        }

        public IOnAndHandler GetOnAndHandler()
        {
            return andHandler;
        }

        public IOnNotHandler GetOnNotHandler()
        {
            return notHandler;
        }

        public IOnOrHandler GetOnOrHandler()
        {
            return orHandler;
        }

        public IOnThrowWhenHandler GetOnThrowWhenHandler()
        {
            return throwWhenHandler;
        }

        public IExceptionalCondition<TException> GetExceptionalCondition<TException>(
            string conditionId) 
            where TException : Exception
        {
            return environmentContext.GetModule<IExceptionalCondition<TException>>(
                conditionId);
        }

        public IExceptionBuildHandler GetBuildHandler()
        {
            return exceptionBuildHandler;
        }

        public IOnForParameterHandler GetOnForParameterHander()
        {
            return forParameterHandler;
        }

        public IOnWithArgumentHandler GetOnWithArgumentHandler()
        {
            return withArgumentHandler;
        }

        public IDelegateSelector GetDelegateSelector()
        {
            return environmentContext.GetModule<IDelegateSelector>();
        }

        public IParameterSelector GetParameterSelector()
        {
            return environmentContext.GetModule<IParameterSelector>();
        }

        public IArgumentBuilder GetArgumentBuilder()
        {
            return environmentContext.GetModule<IArgumentBuilder>();
        }

        public IOnOnHandler GetOnOnHandler()
        {
            return onHandler;
        }

        public INameService GetNameService()
        {
            return environmentContext.GetModule<INameService>();
        }

        public IServiceScopeFactory GetScopeFactory()
        {
            return scopeFactory;
        }

        public ICallbackCoordinator GetCallbackCoordinator()
        {
            return environmentContext.GetModule<ICallbackCoordinator>();
        }

        public string GetName()
        {
            var nameService = GetNameService();
            return nameService.CreateName(typeof(IValidationRuleBuilder));
        }

        public void Clear()
        {
            context.Reset();
        }
    }
}
