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
using System.Collections.Concurrent;
using System.Linq.Expressions;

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
            var proxyFactory = _staticProxies.GetOrAdd(stateType, static type =>
            {

                var proxyFullName = $"{type.Namespace}.{type.Name}StaticProxy";

                Type proxyType = type.Assembly.GetType(proxyFullName, throwOnError: true)!;
                var ctor = proxyType.GetConstructor([typeof(IClientBridge)])
                    ?? throw new MissingMemberException(proxyFullName, ".ctor(IClientBridge)");
                
                var clientBridgeParameter = Expression.Parameter(typeof(IClientBridge), "cBridge");
                var newProxyExpression = Expression.New(ctor,clientBridgeParameter);
                var boxedNewProxyExpression = Expression.Convert(newProxyExpression, typeof(object));
                
                Expression<Func<IClientBridge, object>> proxyFactoryLambda = Expression
                    .Lambda<Func<IClientBridge, object>>(boxedNewProxyExpression, clientBridgeParameter);
                return proxyFactoryLambda.Compile();
            });
            return proxyFactory(clientBridge);
        }

        private readonly static ConcurrentDictionary<Type, Func<IClientBridge,object>> _staticProxies = [];
    }
}
