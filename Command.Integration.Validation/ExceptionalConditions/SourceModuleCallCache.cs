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

namespace Command.Integration.Validation.ExceptionalConditions
{
    internal static class SourceModuleCallCache
    {
        private static readonly ConcurrentDictionary<(Type, MethodInfo), Func<object, object?, object?>> _cache = [];

        public static Func<object, object?, object?> GetOrAdd<TSourceModule>(MethodInfo sourceMethod)
            where TSourceModule : class
        {
            return GetOrAdd(typeof(TSourceModule), sourceMethod);
        }
        public static Func<object, object?, object?> GetOrAdd(Type sourceModuleType, MethodInfo sourceMethod)
        {
            return _cache.GetOrAdd((sourceModuleType, sourceMethod), static key => BuildDelegate(key.Item1, key.Item2));
        }

        private static Func<object, object?, object?> BuildDelegate(
            Type sourceModuleType, MethodInfo sourceMethod)
        {
            ParameterExpression sourceParam = Expression.Parameter(typeof(object), "source");
            ParameterExpression argumentParam = Expression.Parameter(typeof(object), "argument");
            MethodCallExpression call = Expression.Call(sourceParam, sourceMethod, argumentParam);
            return Expression.Lambda<Func<object,object?,object?>>(
                call, sourceParam, argumentParam).Compile();
        }
    }
}
