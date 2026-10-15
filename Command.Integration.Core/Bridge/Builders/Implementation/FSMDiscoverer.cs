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
            context.SetStartState(typeof(TStart));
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

                    // register method as transition
                    var methodCall = method.ToCallExpression(symbol.StateType);
                    context.CreateTransition(methodCall);
                    var returnType = method.ReturnType;

                    // keep symbol in the stack to come back
                    // for the remaining methods
                    symbolStack.Push(symbol);
                    if (context.ContainsState(returnType))
                    {
                        //we are about to repeat processing this type
                        continue;
                    }

                    // handle the state this method call is linked to
                    var nextSymbol = CreateStateData(context, returnType);

                    // Note create state data registers the state into the context
                    symbolStack.Push(nextSymbol);
                }

                // note that at this point we have exhausted all the methods of 
                // a non terminal
            }
        }

        private StateData CreateStateData(IBridgeBuilderContext context, Type stateType)
        {
            var methods = stateType.GetMethods();
            if ((stateType.GetInterface(nameof(IState)) != null)
                && stateType.IsInterface)
            {
                // this is a non-terminal state and has links to other states
                // of  the system. we should also include IState.End 
                context.AddNonTerminal(stateType);

                var endMethod = typeof(IState).GetMethod(nameof(IState.End))!;
                return new StateData(stateType, new(
                    [..methods, endMethod]));
            }
            else
            {
                // this is a terminal state and has no link to other states
                // of the system
                context.AddTerminal(stateType);

                return new StateData(stateType, new([]), true);
            }
        }
    }
}
