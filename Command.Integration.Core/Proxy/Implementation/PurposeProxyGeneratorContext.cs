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

using Castle.DynamicProxy;
using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Proxy.Implementation
{
    internal class PurposeProxyGeneratorContext(
        IServiceProvider provider,
        IContext context)
        : IPurposeProxyGeneratorContext
    {
        private const string PROXY_GENERATOR = "ProxyGenerator";

        public IProxyGenerationHandler GetProxyGenerationHandler()
        {
            return provider.GetRequiredService<IProxyGenerationHandler>();
        }

        public ProxyGenerator GetProxyGenerator()
        {
            if (!context.HasStorage<ProxyGenerator>())
            {
                context.Store<string, ProxyGenerator>(pg => PROXY_GENERATOR,
                    new ProxyGenerator());
            }
            return context.Read<string, ProxyGenerator>(PROXY_GENERATOR)!;
        }

        public IInterceptor[] GetPurposeInterceptors(InterceptionType purpose)
        {
            // collect all the interceptors injected for the purpose
            return [..Enum.GetValues<InterceptionType>()
                .Where(it=>(it & purpose)==purpose)
                .SelectMany(it=>provider.GetKeyedServices<IInterceptor>(it))];
        }
    }
}
