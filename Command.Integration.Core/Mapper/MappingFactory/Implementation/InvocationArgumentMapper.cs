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


using Command.Integration.Core.NameService;
using Command.Integration.Core.Utility;
using System.Linq.Expressions;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class InvocationArgumentMapper<TTarget>(IMappingFactoryContext context)
        : IInvocationArgumentMapper<TTarget>
    {
        public object?[] CreateArguments(params (string argumentName, Type argument, object source)[] arguments)
        {
            INameService nameService = context.GetNameService();
            return BridgeHelpers.BuildArgumentList(context, [..arguments
                .Select(a=>(nameService.CreateName(a.argument),a.argument, a.source))]);
        }

        public IInvocationArgumentMapper<TTarget> Map<TSource, TArgument>(
            Expression<Func<TTarget, TArgument>> argument, 
            Expression<Func<TSource, TArgument>> value)
        {
            var sourceParameter = value.Parameters.Single();
            var argumentBody = value.Body;
            IMappingArgumentFactory factory = context.GetMappingArgumentFactory();
            var mappingFunction = factory.CreateMap(context, sourceParameter, argumentBody);
            INameService nameService = context.GetNameService();
            var argumentTypeName = nameService.CreateName(typeof(TArgument));
            context.AddMappingFunction(typeof(TSource), argumentTypeName, mappingFunction);
            return this;
        }
    }
}
