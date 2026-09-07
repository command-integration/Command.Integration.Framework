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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Interceptor.Implementation;

namespace Command.Integration.Core.Proxy.Implementation
{
    internal class ProxyGenerationHandler
        : IProxyGenerationHandler
    {
        public TInterface Generate<TInterface>(IPurposeProxyGeneratorContext context, TInterface target, InterceptionType purpose) where TInterface : class
        {
            // Get interceptors dedicated to the requested purpose
            IInterceptor[] interceptors = context.GetPurposeInterceptors(purpose);

            // Get proxy generator
            ProxyGenerator proxyGenerator = context.GetProxyGenerator();

            // Set up proxy options with specialized selector
            var options = new ProxyGenerationOptions
            {
                Hook = new InterfaceMethodHook(typeof(TInterface)),
                Selector = new PurposeInterceptorSelector(typeof(TInterface), interceptors)
            };

            return proxyGenerator.CreateInterfaceProxyWithTarget<TInterface>(
                target, options, interceptors);
        }
    }
}
