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

using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Microsoft.Extensions.DependencyInjection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ExceptionalConditionBuilderContext(IServiceProvider provider, IContext context)
        : IExceptionalConditionBuilderContext
    {
        public void AddExceptionalCondition(string conditionId, ExceptionalConditionArgument setting)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Add(context, typeof(ExceptionalConditionBuilderState), conditionId, setting);
        }

        public ExceptionalConditionBuilderState GetBuilderState()
        {
            var state = context.Read<Type,ExceptionalConditionBuilderState>(typeof(ExceptionalConditionBuilderState));
            if(state == null)
            {
                throw new InvalidOperationException($"{nameof(ExceptionalConditionBuilderState)} is not available.");
            }
            return state;
        }

        public IBuildHandler GetBuildHandler()
        {
            return provider.GetRequiredService<IBuildHandler>();
        }

        public ExceptionalConditionArgument GetConfigurationSetting(string conditionId)
        {
            var settings = context.GetStoredSettings<Type>();
            var setting = settings.GetSetting<string, ExceptionalConditionArgument>(
                context, typeof(ExceptionalConditionBuilderState), conditionId);
            if(setting != null)
            {
                return setting;
            }
            throw new InvalidOperationException($"No {nameof(ConfigurationSetting)} was found.");
        }

        public IOnHandler GetOnHandler()
        {
            return provider.GetRequiredService<IOnHandler>();
        }

        public IParameterSelector GetParameterSelector()
        {
            return provider.GetRequiredService<IParameterSelector>();
        }

        public IWithParameterHandler GetWithParameterHandler()
        {
            return provider.GetRequiredService<IWithParameterHandler>();
        }

        public void SetBuilderState(ExceptionalConditionBuilderState state)
        {
            if(context.HasStorage<ExceptionalConditionBuilderState>())
            {
                context.Write<Type,ExceptionalConditionBuilderState>(state);
            }
            else
            {
                context.Store(_=>typeof(ExceptionalConditionBuilderState), state);
            }    
        }

        public IExceptionalConditionFactory<TException> GetExceptionalConditionFactory<TException>()
            where TException : Exception
        {
            return provider.GetRequiredService<IExceptionalConditionFactory<TException>>();
        }

        public IArgumentHandler GetArgumentHandler()
        {
            return provider.GetRequiredService<IArgumentHandler>();
        }

        public IArgumentBuilder GetArgumentBuilder()
        {
            return provider.GetRequiredService<IArgumentBuilder>();
        }

        public IExceptionalConditionBuildHandler GetExceptionalConditionBuildHandler()
        {
            return provider.GetRequiredService<IExceptionalConditionBuildHandler>();
        }

        public IExceptionalCondition<TException>? GetExceptionalCondition<TException>(
            string conditionId) where TException : Exception
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, IExceptionalCondition<TException>>(
                context, typeof(IExceptionalCondition<TException>), conditionId);
        }

        public void AddExceptionalCondition<TException>(
            string conditionId,
            IExceptionalCondition<TException> exceptionalCondition)
            where TException : Exception
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Add(context, typeof(IExceptionalCondition<TException>), 
                conditionId, exceptionalCondition);
            ExceptionalConditionBuilderState? state = settings
                .GetSetting<string, ExceptionalConditionBuilderState>(
                    context, typeof(ExceptionalConditionBuilderState), conditionId);
            if(state is not null)
            {
                settings.Remove<string, ExceptionalConditionBuilderState>(
                    context, typeof(ExceptionalConditionBuilderState),
                    conditionId, state);
            }
        }
    }
}
