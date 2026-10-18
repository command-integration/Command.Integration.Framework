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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;

namespace Command.Integration.Core.Data.Implementation
{
    internal class MappableTypeFinder
        : IDataTypeFactoryFinder
    {
        public bool FindDataTypeFactory(IDataStoreContext context, 
            MethodInfo source, out MethodToDataFactoryMapping? dataFactoryMap)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => source == null)
            //    .Notify(ERRORS.IS_REQUIRED, nameof(source))
            //    .Throw<ArgumentException>();

            var nameService = context.GetNameService();
            var dataTypeName = nameService.CreateArgumentPermutationClassName(source);

            var methodParams = source.GetParameters()
                .Select((p, idx) => new { p.ParameterType, p.Name, OriginalIndex = idx })
                .ToList();

            // scan registered records 
            var dataTypes = context.GetDataTypes(
                (int ctorParamsCount) => ctorParamsCount == source.GetParameters().Length);

            if (!dataTypes.Any())
            {
                dataFactoryMap = null;
                return false;
            }

            Type? matchingType = null;
            ConstructorInfo? matchingCtor = null;
            ParameterInfo[]? matchingCtorParameters = null;
            int[]? permutationMap = null;

            foreach (var mappableType in dataTypes)
            {
                var ctorAndParameters = mappableType.GetConstructors()
                    .Select(c => (c, c.GetParameters()))
                    .OrderByDescending(c => c.Item2.Length)
                    .FirstOrDefault();
                var availableMethodParams = methodParams.ToList();
                (var ctor, var ctorParams) = ctorAndParameters;
                var currentMap = new int[ctorParams.Length];
                bool isMatch = true;

                for (int i = 0; i < ctorParams.Length; i++)
                {
                    var ctorParam = ctorParams[i];

                    //match by type
                    var match = availableMethodParams.FirstOrDefault(mp => mp.ParameterType == ctorParam.ParameterType);

                    if (match != null)
                    {
                        // Map constructor slot i to method arg index
                        currentMap[i] = match.OriginalIndex;
                        availableMethodParams.Remove(match);
                    }
                    else
                    {
                        //mappable type can't be used to capture method's
                        //arguments (atleast one arg doesn't have matching 
                        //constructor parameter
                        isMatch = false;
                        break;
                    }
                }
                if (isMatch)
                {
                    matchingType = mappableType;
                    permutationMap = currentMap;
                    matchingCtor = ctor;
                    matchingCtorParameters = ctorParams;
                    break;
                }
            }
            if (matchingType == null)
            {
                dataFactoryMap = null;
                return false;
            }

            // Building the expression tree: Func<object[], object>
            // inputArgsParam represents 'object[] args' passed by an interceptor

            ParameterExpression inputArgsParam = Expression.Parameter(typeof(object[]), "args");
            ParameterExpression inputTypeParam = Expression.Parameter(typeof(object), "data");
            Expression[] ctorArguments = new Expression[permutationMap!.Length];
            Expression[] arrayInitializers = new Expression[permutationMap.Length];

            Expression unboxedTypeParameter = Expression.Convert(inputTypeParam, matchingType);
            for (int i = 0; i < permutationMap.Length; i++)
            {
                int sourceMethodIndex = permutationMap[i];
                Type targetType = matchingCtorParameters![i].ParameterType;

                MemberExpression property = Expression.Property(
                    unboxedTypeParameter,
                    matchingCtorParameters![i].Name!.ToPascalCase());

                // Read from array: args[sourceMethodIndex]
                BinaryExpression arrayAccess = Expression.ArrayIndex(inputArgsParam, Expression.Constant(sourceMethodIndex));
                
                // write boxed property to initializer array element 
                var boxedProperty = Expression.Convert(property, typeof(object));
                // notice initialization array is indexed with method parameter position
                arrayInitializers[sourceMethodIndex] = boxedProperty;

                //Cast object to the specific type required by the constructor slot
                UnaryExpression castExpression = Expression.Convert(arrayAccess, targetType);
                ctorArguments[i] = castExpression;
            }

            // Create the 'new mappableType(...)' expression
            NewExpression newMappableExpression = Expression.New(matchingCtor, ctorArguments);

            // Create the new object[] array
            NewArrayExpression newArray = Expression.NewArrayInit(typeof(object), arrayInitializers);

            // Box to object so the delegate return type is uniform
            UnaryExpression body = Expression.Convert(newMappableExpression, typeof(object));

            // Compile: (object[] args) => (object)new MappableType((T1)args[x], (T2)args[x], ...)
            var factory = Expression
                .Lambda<Func<object[], object>>(body, inputArgsParam)
                .Compile();
            var presenter = Expression
                .Lambda<Func<object, object?[]>>(newArray, inputTypeParam)
                .Compile();

            dataFactoryMap = new MethodToDataFactoryMapping(
                factory!,
                presenter,
                [.. permutationMap!.Select(idx => methodParams[idx].Name!)],
                matchingType);
            context.Store(dataTypeName, dataFactoryMap);
            return true;
        }
    }
}
