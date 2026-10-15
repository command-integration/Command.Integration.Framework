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
using Command.Integration.Core.Bridge;
using Command.Integration.Core.DTO;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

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
        // we assume the payload passed as the argument in terminal transition
        // is the terminal object constructor argument list
        public FSMOutput CreateTerminalState(
            IServiceBridgeContext context, string terminalState)
        {
            var stateInverseMap = context.GetResource<Func<string,Type>>()!;
            object? terminalObject = null;
            try
            {
                var terminalType = stateInverseMap(terminalState);
                IServiceBridgeTerminal serviceBridgeTerminal = context.GetBridgeTerminal();
                if (terminalType == typeof(void))
                {
                    serviceBridgeTerminal.Build();
                }
                else 
                {

                    // 1. Fetch or compile the closed execution strategy
                    var compiledBuild = _delegateCache.GetOrAdd((context.GetModuleName(), terminalType), cacheKey =>
                    {
                        // Close the method with the runtime variable type
                        if (cacheKey.Type.IsValueType)
                        {
                            var method = _openCreateMethod.MakeGenericMethod(cacheKey.Type);
                            return (IServiceBridgeTerminal target) => method.Invoke(target, null)!;
                        }
                        else
                        {
                            var method = _openBuildMethod.MakeGenericMethod(cacheKey.Type);
                            return (IServiceBridgeTerminal target) => method.Invoke(target, null)!;
                        }
                    });

                    // 3. Invoke instantly from memory cache
                    terminalObject = compiledBuild(serviceBridgeTerminal);
                }
            }
            catch (Exception e)
            {
                terminalObject = e;
            }
      
            ICommandClock clock = context.GetCommandClock();
            return new FSMOutput(
                clock.GetTime(),
                terminalState,
                context.GetCurrentTransition(),
                null,
                terminalObject);
        }
        private static readonly ConcurrentDictionary<(string Key, Type Type), Func<IServiceBridgeTerminal, object>> _delegateCache = new();
        
        // Cache the MethodInfo definition for the open generic Build<T>() to save reflection cycles
        private static readonly MethodInfo _openBuildMethod = typeof(IServiceBridgeTerminal)
            .GetMethod(
                nameof(IServiceBridgeTerminal.Build), 
                genericParameterCount: 1, 
                types: Type.EmptyTypes)
            ?? throw new InvalidOperationException(
                "Could not find generic Build<T> method.");
        private static readonly MethodInfo _openCreateMethod = typeof(IServiceBridgeTerminal)
            .GetMethod(
                nameof(IServiceBridgeTerminal.Create), 
                genericParameterCount: 1, 
                types: Type.EmptyTypes)
            ?? throw new InvalidOperationException(
                "Could not find generic Create<T> method.");

    }
}
