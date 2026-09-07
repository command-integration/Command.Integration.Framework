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

using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.DTO;
using System.Reflection;
using Command.Integration.Core.Extensions;

namespace Command.Integration.Core.Bridge.Builders.Implementation
{
    internal class FSMDiscoverer<TStart>
        : IFSMDiscoverer<TStart>
        where TStart : class, IState
    {
        record StateData(Type StateType, Queue<MethodInfo> Methods, bool IsTerminal=false);
        public void Discover(IBridgeBuilderContext context, DiscoveryOption option)
        {
            if(option == DiscoveryOption.None)
            {
                // we probably never called up with this option
                return;
            }
            Stack<StateData> symbolStack = new([CreateStateData(context, typeof(TStart))]);
            context.CreateStartState(typeof(TStart));

            // use this to avoid loops in the state machine graph being discovered
            List<Type> registeredStates = [typeof(TStart)];
            while (symbolStack.Count > 0)
            {
                var symbol = symbolStack.Pop();
                // if all methods are turned into transitions
                // we are done  with the symbol
                if (symbol.Methods.Count > 0)
                {
                    // only non-terminals pass through this filter
                    // process the next method (transition)
                    var method = symbol.Methods.Dequeue();
                    var returnType = method.ReturnType;

                    // keep symbol in the stack to come back
                    // for the remaining methods
                    symbolStack.Push(symbol);

                    // use bridge builder state handler
                    var stateHandler = context.GetBridgeBuilderStateHandler();
                    stateHandler.Permit(
                        context,
                        method.ToCallExpression(symbol.StateType));

                    if (registeredStates.Contains(returnType))
                    {
                        //we are about to repeat processing this type
                        continue;
                    }

                    // handle the state this method call is linked to
                    var nextSymbol = CreateStateData(context, returnType);

                    // we already have the state registered
                    registeredStates.Add(returnType);

                    if(option == DiscoveryOption.Complete
                        || (symbol.IsTerminal && option == DiscoveryOption.OnlyTerminals)
                        || (!symbol.IsTerminal && option == DiscoveryOption.OnlyNoneTerminals))
                    {
                        if (nextSymbol.IsTerminal)
                        {
                            context.AddTerminal(nextSymbol.StateType);
                        } else
                        {
                            context.AddNonTerminal(nextSymbol.StateType);
                        }                        
                        symbolStack.Push(nextSymbol);
                    }
                }

                // note that at this point we have exhausted all the methods of 
                // a non terminal
            }
        }

        private StateData CreateStateData(IBridgeBuilderContext context, Type stateType)
        {
            var methods = stateType.GetMethods();
            if (typeof(IState).IsAssignableFrom(stateType)
                && stateType.IsInterface)
            {
                // this is a non-terminal state and has links to other states
                // of  the system. we should also inclued IState.End 
                var endMethod = typeof(IState).GetMethod(nameof(IState.End))!;
                return new StateData(stateType, new(
                    [..methods, endMethod]));
            }
            else
            {
                // this is a terminal state and has no link to other states
                // of the system
                return new StateData(stateType, new([]), true);
            }
        }
    }
}
