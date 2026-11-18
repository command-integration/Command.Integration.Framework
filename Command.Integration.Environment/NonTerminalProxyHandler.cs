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

using Command.Integration.Core.Bridge.ClientBridge;
using static Command.Integration.Core.Extensions.TypeExtensions;
using System.Reflection;

namespace Command.Integration.Environment
{
    public class NonTerminalProxyHandler
        : INonTerminalProxyHandler
    {
        public object GetProxy(
            IClientBridgeContext context, 
            Type returnType, IClientBridge? clientBridge)
        {
            var proxy = context.GetProxy(returnType);
            if(proxy == null)
            {
                if(clientBridge == null)
                {
                    throw new InvalidOperationException(
                        $"{returnType.GetFullName()} is not part of the " +
                        $"registered Fluent Proxy System.");
                }
                else
                {
                    proxy = CreateProxy(clientBridge, returnType);
                }
            }
            return proxy;
        }

        public void RegisterFluentInterfaces(
            IClientBridgeContext context,
            Type[] nonTerminalStates, 
            IClientBridge clientBridge)
        {

            foreach (var stateType in nonTerminalStates)
            {
                if(context.GetProxy(stateType) == null)
                {
                    object proxy = CreateProxy(clientBridge, stateType);
                    context.AddProxy(stateType, proxy);
                }
            }
        }

        private static object CreateProxy(IClientBridge clientBridge, Type stateType)
        {
            var proxyFullName = $"{stateType.Namespace}.{stateType.Name}StaticProxy";
            Type? proxyType = Assembly.GetExecutingAssembly().GetType(proxyFullName);
            if (proxyType is null)
            {
                throw new InvalidOperationException(
                    $"Generated static proxy not found for type: {stateType.GetFullName()}.");
            }
            var proxy = Activator.CreateInstance(proxyType, clientBridge)!;
            return proxy;
        }
    }
}
