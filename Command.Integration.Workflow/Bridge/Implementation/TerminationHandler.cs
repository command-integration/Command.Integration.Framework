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

using Command.Integration.Core;
using Command.Integration.Core.DTO;
using Stateless.Graph;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class TerminationHandler
        : ITerminationHandler
    {
        public FSMOutput CreateInvalidSequenceTerminal(
            IServiceBridgeContext context, FSMInput fsmInput)
        {
            ICommandClock clock = context.GetCommandClock();
            var stateMap = context.GetResource<
                Dictionary<Type, string>>()!;
            var transitionMap = context.GetResource <
                Dictionary<MethodCallExpression, string>>()!;
            return new FSMOutput(
                clock.GetTime(),
                fsmInput.State,
                fsmInput.Transition,
                fsmInput.Payload,
                new InvalidOperationException(
                    $"Unexpected input detected @{fsmInput.State} " +
                    $"with attempted transition {fsmInput.Transition} " +
                    $" and arguments ({string.Join(",", fsmInput.Payload)}).")
                );
        }

        public FSMOutput CreateInvalidTokenOutput(IServiceBridgeContext context, FSMInput fsmInput)
        {
            ICommandClock clock = context.GetCommandClock();
            return new FSMOutput(
                clock.GetTime(),
                fsmInput.State,
                fsmInput.Transition,
                fsmInput.Payload,
                new InvalidOperationException(
                    $"Unknow input detected @{fsmInput.State} " +
                    $"with attempted transition {fsmInput.Transition} " +
                    $" and arguments ({string.Join(",", fsmInput.Payload)}).")
                );
        }

        // Final implementation should include a configured callback function
        // that needs to be invoked with the execution context as its parameter
        // for now we shall attempt to instantiate an object using activator.
        // we assume the paylaod passed as the argument in terminal transition
        // is the terminal object constructor argument list
        public FSMOutput CreateTerminalState(
            IServiceBridgeContext context, string terminalState)
        {
            (_,var stateInverseMap) = context.GetResource<(
                Func<Type, string>, Func<string,Type>)>()!;
            var payload = context.GetResource<object?[]>();
            object? terminalObject = null;
            try
            {
                var terminalType = stateInverseMap(terminalState);
                terminalObject = Activator.CreateInstance(terminalType, payload);
            }
            catch 
            {
                terminalObject = null;
            }
      
            ICommandClock clock = context.GetCommandClock();
            return new FSMOutput(
                clock.GetTime(),
                terminalState,
                string.Empty,
                null,
                terminalObject);
        }
    }
}
