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

using System.Linq.Expressions;
using System.Reflection;
using Command.Integration.Core.Extensions;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ArgumentBuilder(IExceptionalConditionBuilderContext context)
        : IArgumentBuilder
    {
        public IArgumentBuilder Argument(object? comparisonValue)
        {
            IArgumentHandler handler = context.GetArgumentHandler();
            handler.Argument(context, comparisonValue);
            return this;
        }
        public IArgumentBuilder Argument<TParameter>(TParameter? comparisonValue)
        {
            return Argument(comparisonValue);
        }

        public IArgumentBuilder Argument(
            Type sourceModuleType, MethodInfo comparisonValueMethod)
        {
            IArgumentHandler handler = context.GetArgumentHandler();
            handler.Argument(context, sourceModuleType, comparisonValueMethod);
            return this;
        }
        public IArgumentBuilder Argument<TSourceModule, TParameter>(
            Expression<Func<TSourceModule, Func<TParameter?>>> stateArgumentSelector)
            where TSourceModule : class 
        {
            IArgumentHandler handler = context.GetArgumentHandler();
            handler.Argument(context, 
                typeof(TSourceModule),
                stateArgumentSelector.SelectMethodExpression().Method);
            return this;
        }

        public IArgumentBuilder Argument<TSourceModule>(
            Expression<Func<TSourceModule, Func<MethodInfo, object?[]>>> predicateSelector, 
            string[] parameterNames) where TSourceModule : class
        {
            return Argument(
                typeof(TSourceModule), 
                predicateSelector.SelectMethodExpression().Method, 
                parameterNames);
        }

        public IArgumentBuilder Argument(
            Type sourceModuleType, MethodInfo predicate, string[] parameterNames)
        {
            IArgumentHandler handler = context.GetArgumentHandler();
            handler.Argument(
                context, sourceModuleType, predicate, parameterNames);
            return this;
        }

        public string Build(Type openImplementationType, Type exceptionType)
        {
            IBuildHandler handler = context.GetBuildHandler();
            return handler.Build(context, openImplementationType, exceptionType);
        }

        public void PreCompiledProposition(string conditionId)
        {
            IBuildHandler handler = context.GetBuildHandler();
            handler.PreCompiledProposition(context, conditionId);
        }
    }
}
