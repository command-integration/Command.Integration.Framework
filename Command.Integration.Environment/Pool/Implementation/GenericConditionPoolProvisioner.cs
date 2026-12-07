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

namespace Command.Integration.Environment.Pool.Implementation
{
    public sealed class GenericConditionPoolProvisioner
    {
        // Global cache across sessions: TException -> compiled factory creating blank MasterExceptionalCondition<TException>

        private static readonly ConcurrentDictionary<Type, Func<IServiceProvider, object>> _closedFactories = new();
        private readonly Type _openGenericAdapterType; // e.g., typeof(MasterExceptionalCondition<>)

        public GenericConditionPoolProvisioner(Type openGenericAdapterType)
        {
            if (!openGenericAdapterType.IsGenericTypeDefinition)
                throw new ArgumentException("Expected an open generic type definition.", nameof(openGenericAdapterType));

            _openGenericAdapterType = openGenericAdapterType;
        }

        public object CreateBlankAdapterForException(Type exceptionType, IServiceProvider sessionProvider)
        {
            var factory = _closedFactories.GetOrAdd(exceptionType, exType =>
            {
                Type closedType = _openGenericAdapterType.MakeGenericType(exType);
                return CompileConstructorFactory(closedType);
            });

            return factory(sessionProvider);
        }

        private static Func<IServiceProvider, object> CompileConstructorFactory(Type closedType)
        {
            // acquires registered service
            var spParam = Expression.Parameter(typeof(IServiceProvider), "sp");
            var getServiceMethod = typeof(IServiceProvider).GetMethod(nameof(IServiceProvider.GetService))!;
            var callGetService = Expression.Call(spParam, getServiceMethod, Expression.Constant(closedType));

            return Expression.Lambda<Func<IServiceProvider, object>>(
                callGetService, spParam).Compile();
        }
    }
}
