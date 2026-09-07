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
using System.Linq.Expressions;

namespace Command.Integration.Core.Mapper.MappingFactory
{
    public interface IDelegateExecutor<TDelegate>
    where TDelegate : Delegate
    {
        IDelegateExecutor<TDelegate> Select<TInterface>(Expression<Func<TInterface, TDelegate>> selector)
        where TInterface : class;

        IDelegateExecutor<TDelegate> Map<TArgument, TSource>(
           string targetArgumentName,
           Expression<Func<TSource, TArgument>> mapper);

        IDelegateExecutor<TDelegate> Map<TDelegateParameter, TSource, TSourceParameter>(
            string targetArgumentName, Expression<Func<TSource, Action<TSourceParameter>>> mapper)
            where TSource : class, IDelegateSource<TDelegateParameter, TSourceParameter>;

        IDelegateExecutor<TDelegate> Map<TTargetDelegate>(
            string targetArgumentName, 
            IEventSinkSource<TTargetDelegate> sink)
            where TTargetDelegate : Delegate;

        void Execute<TInterface>(TInterface instance, params (string argumentName, Type argumentType, object source)[] arguments);

        object? Create<TInterface>(TInterface instance, params (string argumentName, Type argumentType, object source)[] arguments);
    }
}
