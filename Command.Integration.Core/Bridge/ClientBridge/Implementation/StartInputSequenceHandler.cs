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
using Command.Integration.Core.Bridge.ClientBridge;
using ErrorManagement;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class StartInputSequenceHandler
        : IStartInputSequenceHandler
    {
        // this is a simple implementation of  the handler, because we assume
        // that the client and service bridges live in the same process and in
        // the same thread. No protocol negotiation is required to be carried out
        // exchange of input sequence is performed
        TStart IStartInputSequenceHandler.Start<TStart>(IClientBridgeContext context, IInterceptor interceptor)
        {
            // we know that TStart is a non-terminal state interface so we can
            // use the non-terminal proxy generator to create the startup proxy
            var proxyHandler = context.GetNonTerminalProxyHandler();
            return (TStart)proxyHandler.Generate(context, typeof(TStart), interceptor);
        }
    }
}
