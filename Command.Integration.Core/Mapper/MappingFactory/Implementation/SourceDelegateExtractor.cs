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

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class SourceDelegateExtractor
        : ISourceDelegateExtractor
    {
        public Func<object, object> CreateSourceDelegateFactory<
            TDelegateParameter, TSource, TSourceParameter>(
                Expression sourceMapBody)
            where TSource : class, IDelegateSource<TDelegateParameter, TSourceParameter>
        {
            // 1. Identify the structural interface methods directly
            MethodInfo convertMethod = typeof(IDelegateSource<TDelegateParameter, TSourceParameter>)
                .GetMethod(nameof(IDelegateSource<TDelegateParameter, TSourceParameter>.Convert))!;

            MethodInfo handleMethod = typeof(IDelegateSource<TDelegateParameter, TSourceParameter>)
                .GetMethod(nameof(IDelegateSource<TDelegateParameter, TSourceParameter>.Handle))!;

            // 2. Build the exact ActionFactory pipeline block: Func<TSource, Action<TDelegateParameter>>
            // This accepts a typed TSource instance parameter
            ParameterExpression sourceParam = Expression.Parameter(typeof(TSource), "source");

            // Inside the action runner: (TDelegateParameter delParam) => { source.Handle(source.Convert(delParam)); }
            ParameterExpression delegateParam = Expression.Parameter(typeof(TDelegateParameter), "delParam");

            // source.Convert(delParam)
            MethodCallExpression convertCall = Expression.Call(sourceParam, convertMethod, delegateParam);

            // source.Handle(...)
            MethodCallExpression handleCall = Expression.Call(sourceParam, handleMethod, convertCall);

            // Turn this into the target runner delegate definition: Action<TDelegateParameter>
            Type targetActionType = typeof(Action<TDelegateParameter>);
            LambdaExpression actionInnerLambda = Expression.Lambda(targetActionType, handleCall, delegateParam);

            // 3. Wrap it into a factory lambda: (TSource source) => (Action<TDelegateParameter>)innerLambda
            // This safely binds the 'source' reference across the compilation boundary correctly
            Expression<Func<TSource, Action<TDelegateParameter>>> factoryLambda =
                Expression.Lambda<Func<TSource, Action<TDelegateParameter>>>(actionInnerLambda, sourceParam);

            // Compile the safe factory once
            Func<TSource, Action<TDelegateParameter>> stronglyTypedFactory = factoryLambda.Compile();

            // 4. Adapt to your framework's required untyped pipeline signature: Func<object, object>
            return (object runtimeSourceInstance) =>
            {
                var typedSource = (TSource)runtimeSourceInstance;
                // Evaluates safely without losing variable reference scope contexts
                Action<TDelegateParameter> generatedAction = stronglyTypedFactory(typedSource);
                return generatedAction;
            };
        }
    }
}
