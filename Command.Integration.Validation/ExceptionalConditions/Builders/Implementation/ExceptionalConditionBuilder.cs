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

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ExceptionalConditionBuilder : IDelegateSelector, IParameterSelector, IArgumentBuilder
    {
        private IDelegateSelector _delegateSelector;
        private IParameterSelector _parameterSelector;
        private IArgumentBuilder _argumentBuilder;
        public ExceptionalConditionBuilder(IExceptionalConditionBuilderContext context)
        {
            _delegateSelector = new DelegateSelector(context);
            _parameterSelector = new ParameterSelector(context);
            _argumentBuilder = new ArgumentBuilder(context);
        }

        public IArgumentBuilder Argument<TParameter>(TParameter? comparisonValue)
        {
            return _argumentBuilder.Argument(comparisonValue);
        }

        public IArgumentBuilder Argument(object? comparisonValue)
        {
            return _argumentBuilder.Argument(comparisonValue);
        }

        public IArgumentBuilder Argument<TSourceModule, TParameter>(
            Expression<Func<TSourceModule, Func<TParameter?>>> stateArgumentSelector) 
            where TSourceModule : class
        {
            return _argumentBuilder.Argument(stateArgumentSelector);
        }

        public IArgumentBuilder Argument(
            Type sourceModuleType, MethodInfo comparisonValueMethod)
        {
            return _argumentBuilder.Argument(sourceModuleType,comparisonValueMethod);
        }

        public IArgumentBuilder Argument<TSourceModule>(
            Expression<Func<TSourceModule, Func<MethodInfo, object?[]>>> predicateSelector, 
            string[] parameterNames) where TSourceModule : class
        {
            return _argumentBuilder.Argument(predicateSelector, parameterNames);
        }

        public IArgumentBuilder Argument(
            Type sourceModuleType, MethodInfo predicate, string[] parameterNames)
        {
            return _argumentBuilder.Argument(sourceModuleType, predicate, parameterNames);
        }

        public string Build(Type openImplementationType, Type exceptionType)
        {
            return _argumentBuilder.Build(openImplementationType, exceptionType);
        }

        public IParameterSelector On<THost, TDelegate>(
            Expression<Func<THost, TDelegate>> delegateSelector)
            where THost : class
            where TDelegate : Delegate
        {
            return _delegateSelector.On(delegateSelector);
        }

        public IParameterSelector On(MethodInfo method)
        {
            return _delegateSelector.On(method);
        }

        public void PreCompiledProposition(string conditionId)
        {
            _argumentBuilder.PreCompiledProposition(conditionId);
        }

        public IArgumentBuilder WithParameter(string parameterName)
        {
            return _parameterSelector.WithParameter(parameterName);
        }
    }
}
