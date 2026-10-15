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

using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using System.Reflection;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class TerminalInputHandler
        : ITerminalInputHandler
    {
        public object? Handle(IClientBridgeContext context, 
            MethodInfo method, object?[] arguments)
        {
            //  This is the point at with the client bridge notifies the service bridge
            //  - that the input sequence is ready for processing.
            //  - wait for the processing to complete and 
            //    => if terminal is an action the service and the client handle
            //       creating the appropriate post condition for success/failure
            //       scenarios
            //   =>  if terminal has data output, the service should return the
            //       out and the client just returns the result
            //  For the  moment we attempt to create an instance using activator

            var serviceBridge = context.GetServiceBridge();
            IDataStoreService dataService = context.GetDataStoreService();
            var channel = dataService.GetChannel<FSMInput>();
            var transitionInverseMap = context.GetTransitionInverseMap();
            var fsmOutput = serviceBridge.Process(channel!);
            var methodCall = transitionInverseMap(fsmOutput.Transition);
            // see if the serviceBridge has identified an error in the input sequence
            // (syntax error in the underlying FSM;
            if(fsmOutput.Terminal is not null
                && !typeof(Exception).IsAssignableFrom(fsmOutput.Terminal.GetType())
                && methodCall.Method.DeclaringType != typeof(IState)
                && fsmOutput.Terminal is Exception ex)
            {
                throw ex;
            }

            return fsmOutput.Terminal;
        }
    }
}
