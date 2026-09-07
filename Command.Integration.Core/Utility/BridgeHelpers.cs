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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Mapper.MappingFactory;
using ErrorManagement;
using System.Linq.Expressions;

namespace Command.Integration.Core.Utility
{
    public static class BridgeHelpers
    {
        public static Func<MethodCallExpression, Type> TransitionDeparture => (methodCall)
            =>
        {
            ErrorManagementExtension.Create()
                .When(() => methodCall == null)
                .Notify(ERRORS.IS_REQUIRED, nameof(methodCall))
                .When(() => methodCall.Object == null
                    || !typeof(IState).IsAssignableFrom(
                        methodCall.Object.Type))
                .Notify(ERRORS.SHOULD_BE,
                    $"{nameof(MethodCallExpression.Object)} property" +
                        $"{nameof(methodCall)}",
                    $"an implementation of {nameof(IState)}.")
                .Throw<ArgumentException>();
            return methodCall.Object!.Type;
        };


        public static Func<TData, TResult> CreateMapper<TData, TResult>(Dictionary<TData, TResult> dict)
            where TData : notnull
        {
            ConstantExpression dictConstant = Expression.Constant(dict, typeof(Dictionary<TData, TResult>));
            ParameterExpression keyParam = Expression.Parameter(typeof(TData), "key");
            var indexerMethod = typeof(Dictionary<TData, TResult>)
                .GetProperty("Item")!.GetMethod!;
            MethodCallExpression lookupExpression = Expression.Call(
                dictConstant, indexerMethod, keyParam);

            var lambda = Expression.Lambda<Func<TData, TResult>>(lookupExpression, keyParam);
            return lambda.Compile();
        }

        public static object?[] BuildArgumentList(IMappingFactoryContext context,
            params (string argumentName, Type argument, object source)[] arguments)
        {
            return [.. arguments.Select(arg => {
                var argumentType = arg.argument;
                var argumentName = arg.argumentName;
                if(arg.source != null)
                {
                    var sourceType = arg.source.GetType();
                    Func<object,object>? function = context.GetMappingFunction(
                        sourceType, argumentName); 
                    if(function != null){
                        return function!(arg.source);
                    }
                    return arg.source;
                }
                return arg.source;
            })];
        }
    }
}