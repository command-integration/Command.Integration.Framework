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
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    public class ClientBridgeInterceptor(
        IClientBridge bridge)
        : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            var method = invocation.Method;
            var arguments = invocation.Arguments;
            var expectedReturnType = method.ReturnType;

            if(expectedReturnType == typeof(void))
            {
                // a terminal input has been detected
                bridge.CaptureTerminalTransition(method, arguments);
                return;
            }

            // the sequence should continue, unless termination condition
            // has been discovered 
            var returnType = bridge.CaptureTransition(method, arguments);
            invocation.ReturnValue = returnType;
        }
    }
}
