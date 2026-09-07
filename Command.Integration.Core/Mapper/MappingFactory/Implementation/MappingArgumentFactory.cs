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
using System.Reflection;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class MappingArgumentFactory
        : IMappingArgumentFactory
    {
        public Func<object, object> CreateMap(IMappingFactoryContext context,
            ParameterExpression sourceParameter, Expression sourceBody)
        {
            ISourceValueExtractorVisitor visitor = context.GetSourceValueExtractorVisitor();
            return visitor.FindSourceValueFactoryBody(sourceParameter.Type, sourceBody);
        }

        Func<object, object> IMappingArgumentFactory.CreateDelegateMap<TTargetDelegate>(
            IMappingFactoryContext context,
            IEventSinkSource<TTargetDelegate> sink)
        {
            var nameService = context.GetNameService();
            var delegateName = nameService.CreateName(typeof(TTargetDelegate));
            
            ISinkDelegateExtractor extractor = context.GetSinkDelegateExtractor();
            var targetDelegate = extractor.CreateSinkDelegateFactory<TTargetDelegate>(
                sink.GetType());
            return (source) => targetDelegate;
        }

        Func<object, object> IMappingArgumentFactory.CreateMap<
            TDelegateParameter, TSource, TSourceParameter>(
            IMappingFactoryContext context, 
            ParameterExpression sourceParameter, 
            Expression sourceBody)
        {
            ISourceDelegateExtractor extractor = context.GetSourceDelegateExtractor();
            return extractor.CreateSourceDelegateFactory<
                TDelegateParameter,TSource,TSourceParameter>(sourceBody);
        }
    }
}
