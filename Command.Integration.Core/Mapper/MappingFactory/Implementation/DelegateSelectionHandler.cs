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
using Command.Integration.Core.Extensions;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class DelegateSelectionHandler
        : IDelegateSelectionHandler
    {
        void IDelegateSelectionHandler.ExtractMethodInfo<TInterface, TDelegate>(
            IMappingFactoryContext context,
            Expression<Func<TInterface, TDelegate>> selector)
        {
            // extract method-call-expression and then Methodinfo object associated to
            // the selected delegate. Use the SelectMethodExpression extension method
            // for the purpose

            var nameService = context.GetNameService();
            var delegateName = nameService.CreateName(typeof(TDelegate));
            MethodCallExpression callExpression = selector.SelectMethodExpression();
            var method = callExpression.Method;
            var @delegate = selector.Compile();

            // store delegate into context
            context.AddDelegate(typeof(TDelegate), delegateName, @delegate);

            // store method into context
            context.AddMethod(typeof(TDelegate), delegateName, method);
        }
    }
}
