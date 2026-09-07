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
using System.Reflection;

namespace Command.Integration.Core.Proxy.Implementation
{
    internal class PurposeInterceptorSelector
        : IInterceptorSelector
    {
        private readonly IInterceptor[] _purposeInterceptors;
        private readonly Type _interfaceType;

        public PurposeInterceptorSelector(Type interfaceType, IInterceptor[] interceptors)
        {
            _interfaceType = interfaceType;
            _purposeInterceptors = interceptors;
        }
        public IInterceptor[]? SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors)
        {
            // Strict boundary: Only intercept methods explicitly defined on targeted interface
            if(method.DeclaringType != _interfaceType)
            {
                return Array.Empty<IInterceptor>();
            }

            // Filter out and return only the interceptors requested
            return [..interceptors.Where(interceptor =>_purposeInterceptors.Contains(interceptor))];
        }
    }
}
