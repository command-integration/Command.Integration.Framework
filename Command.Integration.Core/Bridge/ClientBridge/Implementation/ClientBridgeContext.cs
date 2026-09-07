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
using Command.Integration.Core.Data;
using Command.Integration.Core.NameService;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class ClientBridgeContext(IServiceProvider provider)
        : IClientBridgeContext
    {
        private readonly ProxyGenerator _proxyGenerator = new();

        public ClientBridgeInterceptor GetBridgeInterceptor()
        {
            return provider.GetRequiredService<ClientBridgeInterceptor>();
        }

        public ICommandClock GetCommandClock()
        {
            return provider.GetRequiredService<ICommandClock>();
        }

        public IDataStoreService GetDataStoreService()
        {
            return provider.GetRequiredService<IDataStoreService>();
        }

        public IServiceBridge GetServiceBridge()
        {
            return provider.GetRequiredService<IServiceBridge>();
        }

        public IInputSequenceHandler GetInputSequenceHandler()
        {
            return provider.GetRequiredService<IInputSequenceHandler>();
        }

        public INameService GetNameService()
        {
            return provider.GetRequiredService<INameService>();
        }

        public INonTerminalProxyHandler GetNonTerminalProxyHandler()
        {
            return provider.GetRequiredService<INonTerminalProxyHandler>();
        }

        public ProxyGenerator GetProxyGenerator()
        {
            return _proxyGenerator;
        }

        public IStartInputSequenceHandler GetStartInputSequenceHandler()
        {
            return provider.GetRequiredService<IStartInputSequenceHandler>();
        }

        public ITerminalInputHandler GetTerminalInputHandler()
        {
            return provider.GetRequiredService<ITerminalInputHandler>();
        }
    }
}
