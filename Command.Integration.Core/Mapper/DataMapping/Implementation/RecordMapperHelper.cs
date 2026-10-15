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

namespace Command.Integration.Core.Mapper.DataMapping.Implementation
{
    public static class RecordMapperHelper
    {
        private static readonly ConcurrentDictionary<(Type, Type), Func<object, object>> _mapperCache = new();

        public static object Map(object source, Type targetType)
        {
            //ErrorManagementExtension.Create()
            //    .When(()=>source == null)
            //    .Notify(ERRORS.IS_REQUIRED, nameof(source))
            //    .Throw<ArgumentException>();

            var sourceType = source.GetType();
            var cacheKey = (sourceType,targetType);

            var mapper = _mapperCache.GetOrAdd(cacheKey, key => CompileMapper(key.Item1, key.Item2));
            return mapper(source);
        }

        public static TTarget Map<TSource,TTarget>(
            TSource source, Expression<Func<TSource,TTarget>> lamda)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => source == null)
            //    .Notify(ERRORS.IS_REQUIRED, nameof(source))
            //    .When(() => lamda == null)
            //    .Notify(ERRORS.IS_REQUIRED, nameof(lamda))
            //    .Throw<ArgumentException>();

            var cacheKey = (typeof(TSource),typeof(TTarget));
            var compiledMapper = lamda.Compile();
            var mapper = _mapperCache.GetOrAdd(cacheKey, (object src) => compiledMapper((TSource)src)!);

            return (TTarget)mapper(source!);
        }
        private static Func<object,object> CompileMapper(Type source, Type target) 
        {
            // input parameter
            var sourceParameter = Expression.Parameter(typeof(object), "src");

            // cast input to concrete type
            var castedSource = Expression.Convert(sourceParameter, source);

            // find primary constructor of target
            var targetConstructor = target.GetConstructors()
                .OrderByDescending(c => c.GetParameters().Length)
                .FirstOrDefault();

            //ErrorManagementExtension.Create()
            //    .When(() => targetConstructor == null)
            //    .Notify(ERRORS.NOT_FOUND, "Constructor",
            //        $"in {target.GetFullName()}")
            //    .Throw<InvalidOperationException>();
            
            var constructorParameters = targetConstructor!.GetParameters();
            var constructorArguments = new Expression[constructorParameters.Length];

            // Match constructor parameters to source properties by name (case-insensitive)
            for (int i = 0; i < constructorParameters.Length; i++)
            {
                var param = constructorParameters[i];

                var sourceProperty = source.GetProperty(param.Name!,
                    BindingFlags.Public | BindingFlags.Instance 
                    | BindingFlags.IgnoreCase);
                //ErrorManagementExtension.Create()
                //    .When(() => sourceProperty == null)
                //    .Notify(ERRORS.NOT_FOUND, 
                //        $"property {param.Name} in {source.GetFullName()}",
                //        $"required to map to {target.GetFullName()}")
                //    .Throw<InvalidOperationException>();

                // read the property from source
                Expression propertyAccess = Expression.Property(
                    castedSource, sourceProperty!);

                // in case the properties don't match exactly
                if(propertyAccess.Type != param.ParameterType)
                {
                    propertyAccess = Expression.Convert(propertyAccess, param.ParameterType);
                }

                constructorArguments[i] = propertyAccess;
            }

            //bbuild an expression for construction of the target
            var newExpression = Expression.New(targetConstructor, constructorArguments);

            // box back to object
            var boxedResult = Expression.Convert(newExpression, typeof(object));

            // compile for reuse
            var lambda = Expression.Lambda<Func<object, object>>(boxedResult, sourceParameter);
            return lambda.Compile();
        }
    }
}
