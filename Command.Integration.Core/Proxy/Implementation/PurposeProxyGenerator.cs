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

using Command.Integration.Core.DTO;

namespace Command.Integration.Core.Proxy.Implementation
{
    internal class PurposeProxyGenerator(IPurposeProxyGeneratorContext context)
        : IPurposeProxyGenerator
    {
        public TInterface Generate<TInterface>(TInterface target, InterceptionType purpose)
            where TInterface: class
        {
            // get and execute handler
            return (TInterface)Generate(typeof(TInterface), target, purpose);
        }

        public object Generate(Type interfaceType, object target, InterceptionType purpose)
        {
            IProxyGenerationHandler handler = context.GetProxyGenerationHandler();
            return handler.Generate(context, interfaceType, target, purpose);
        }
    }
}
