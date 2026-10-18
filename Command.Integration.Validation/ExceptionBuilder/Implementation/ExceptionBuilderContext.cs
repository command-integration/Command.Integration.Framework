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
using Command.Integration.Core.Context;
using Command.Integration.Core.NameService;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class ExceptionBuilderContext(
        IServiceProvider serviceProvider,
        IServiceScopeFactory scopeFactory,
        IContext context)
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
            return serviceProvider.GetRequiredService<IOnAndHandler>();
        }

        public IOnNotHandler GetOnNotHandler()
        {
            return serviceProvider.GetRequiredService<IOnNotHandler>();
        }

        public IOnOrHandler GetOnOrHandler()
        {
            return serviceProvider.GetRequiredService<IOnOrHandler>();
        }

        public IOnThrowWhenHandler GetOnThrowWhenHandler()
        {
            return serviceProvider.GetRequiredService<IOnThrowWhenHandler>();
        }

        public IExceptionalConditionBuilderContext GetExceptionalConditionBuilderContext()
        {
            return serviceProvider.GetRequiredService<IExceptionalConditionBuilderContext>();
        }

        public IExceptionBuildHandler GetBuildHandler()
        {
            return serviceProvider.GetRequiredService<IExceptionBuildHandler>();
        }

        public IOnForParameterHandler GetOnForParameterHander()
        {
            return serviceProvider.GetRequiredService<IOnForParameterHandler>();
        }

        public IOnWithArgumentHandler GetOnWithArgumentHandler()
        {
            return serviceProvider.GetRequiredService<IOnWithArgumentHandler>();
        }

        public IDelegateSelectorInternal GetDelegateSelector()
        {
            return serviceProvider.GetRequiredService<IDelegateSelectorInternal>();
        }

        public IOnOnHandler GetOnOnHandler()
        {
            return serviceProvider.GetRequiredService<IOnOnHandler>();
        }

        public INameService GetNameService()
        {
            return serviceProvider.GetRequiredService<INameService>();
        }

        public IServiceScopeFactory GetScopeFactory()
        {
            return scopeFactory;
        }
    }
}
