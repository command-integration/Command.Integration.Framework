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

using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Validation
{
    public static class DelegateParameterSelector
    {
        private static readonly ConcurrentDictionary<MethodInfo, Func<string, ParameterInfo?>> _cache = new();

        public static ParameterInfo? SelectParameter(Expression<Func<MethodInfo>> innerLambda, string  parameterName)
        {
            MethodInfo methodKey = innerLambda.Compile()();

            var lookupFunc = _cache.GetOrAdd(methodKey, method =>
            {
                // _cache doesn't contain methodKey
                // invoke innerLambda to get the method to select parameter from
                InvocationExpression invokedInner = Expression.Invoke(innerLambda);

                // call GetParameters on the method
                MethodInfo getParametersMethod = typeof(MethodInfo).GetMethod(
                    nameof(MethodInfo.GetParameters))!;
                MethodCallExpression callGetParameters = Expression.Call(invokedInner, getParametersMethod);

                // executing FirstOrDefault on the returned parameters
                // create predicate lambda
                ParameterExpression parameterNameParam = Expression.Parameter(typeof(string), "paramName");
                ParameterExpression predicateParam = Expression.Parameter(typeof(ParameterInfo), "p");
                MemberExpression pNameProperty = Expression.Property(predicateParam, nameof(ParameterInfo.Name));
                BinaryExpression compareNames = Expression.Equal(pNameProperty, parameterNameParam);
                Expression<Func<ParameterInfo,bool>> predicateLambda = Expression
                    .Lambda<Func<ParameterInfo,bool>>(compareNames, predicateParam);

                // obtain the FirstOrDefault method from Enumerable
                MethodInfo firstOrDefaultMethod = typeof(Enumerable)
                    .GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .First(m => m.Name == nameof(Enumerable.FirstOrDefault)
                        && m.GetParameters().Length == 2
                        && m.GetParameters()[1].Name == "predicate")
                    .MakeGenericMethod(typeof(ParameterInfo));

                // call FirstOrDefault
                MethodCallExpression findByNameCall = Expression.Call(
                    firstOrDefaultMethod,
                    callGetParameters,
                    predicateLambda);

                // create the delegate for selecting ParameterInfo by name
                var outerLambda = Expression.Lambda<Func<string, ParameterInfo?>>(
                    findByNameCall, parameterNameParam);

                // compile and cache
                return outerLambda.Compile();
            });

            // Execute the cached delegate
            return lookupFunc(parameterName);
        }
    }
}
