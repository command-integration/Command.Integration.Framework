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

using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Mapper.DataMapping.Implementation
{
    internal class MappingContext(IServiceProvider provider) : IMappingContext
    {
        public IMappingBuilder<TTarget, TSource> GetMappingBuilder<TTarget,TSource>()
        {
            return provider.GetRequiredService<IMappingBuilder<TTarget,TSource>>();
        }

        public IRecordMapper GetMappingHandler()
        {
            return provider.GetRequiredService<IRecordMapper>();
        }
    }
}
