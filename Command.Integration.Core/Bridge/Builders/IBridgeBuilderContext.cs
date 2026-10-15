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

using Command.Integration.Core.Bridge.Builders;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder
{
    public interface IBridgeBuilderContext
    {
        IBridgeTriggerBuilder GetTriggerBuilder();

        void SetStartState(Type startState);
        
        void AddNonTerminal(Type nonTerminalType);
        
        void AddTerminal(Type terminalType);
        
        
        Type[] GetAllTerminalStates();

        Type[] GetAllNonTerminalStates();

        MethodCallExpression[] GetAllTriggers();
        
        MethodCallExpression[] GetStateTransitions(Type stateType);

        void CreateGlobalGuard(Func<bool> condition);
       
        IBridgeStateBuilder<TInterface> GetStateBuilder<TInterface>()
        where TInterface : class, IState;

        INameService GetNameService();

        void AddGuard(MethodCallExpression transition, Func<bool> condition);
        
        Func<bool>? GetGuard(MethodCallExpression transition);
        
        IBridgeBuilderStateHandler GetBridgeBuilderStateHandler();
        IBridgeBuilderHandler GetBridgeBuilderHandler();
        void SetMaximumSequenceLength(int maximumSequenceLength);
        IFSMDiscoverer<TState> GetFSMDiscoverer<TState>()
            where TState : class, IState;
        void CreateTransition(MethodCallExpression transition, Func<bool>? guard = null);
        void CreateModule(string moduleName);
        void SetMasterState(Type stateType, Type masterType);
        WorkflowConfigurationData GetWorkflowConfigurationData();
        bool ContainsState(Type stateType);
    }
}
