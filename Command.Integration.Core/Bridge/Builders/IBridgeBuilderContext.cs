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
using Command.Integration.Core.NameService;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder
{
    public interface IBridgeBuilderContext
    {
        // We shall delegate the resolution of services used to this
        // context class
        IBridgeTriggerBuilder GetTriggerBuilder();

        TSetting? GetSetting<TKey, TParameter, TSetting>(TKey key, TParameter parameter)
             where TKey : notnull;
        IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TKey, TParameter, TSetting>(TKey key)
            where TKey : notnull;
      
        void AddSetting<TKey, TParameter, TSetting>(
            TKey key, TParameter parameter, TSetting setting)
            where TKey : notnull;
        void CreateStartState(Type startState);
        
        void AddNonTerminal(Type nonTerminalType);
        
        void AddTerminal(Type terminalType);
        
        
        Type[] GetAllTerminalStates();

        Type[] GetAllNonTerminalStates();

        MethodCallExpression[] GetAllTriggers();
        
        MethodCallExpression[] GetStateTransitions(Type stateType);
        
        void CreateOnTransitioned(string name);
        
        void CreateOnTransitionCompleted(string name);
        
        IBridgeStateBuilder<TInterface> GetNonTerminalStateBuilder<TInterface>()
        where TInterface : class, IState;

        IBridgeTerminalStateBuilder<TData> GetTerminalStateBuilder<TData>();
        
        IBridgeTerminalStateBuilder GetTerminalStateBuilder();
        INameService GetNameService();
        void AddGuard(MethodCallExpression transition, Func<bool> condition);

        void AddGuardWP(MethodCallExpression transition, Func<object[], bool> condition);

        Func<bool>? GetGuard(MethodCallExpression transition);
        
        Func<object[], bool>? GetGuardWP(MethodCallExpression transition);
        
        IBridgeBuilderStateHandler GetBridgeBuilderStateHandler();
        IBridgeBuilderHandler GetBridgeBuilderHandler();
        void SetMaximumSequenceLength(int maximumSequenceLength);
        IFSMDiscoverer<TState> GetFSMDiscoverer<TState>()
            where TState : class, IState;
        void CreateTransition(MethodCallExpression transition);
        void AddOnTransition(MethodCallExpression methodCall);
        void AddOnTransitionWP(MethodCallExpression methodCall);
        bool HasCallback(MethodCallExpression t, string name);
        bool HasCallback(string name);
        bool HasCallback(Type stateType, string name);
        void AddOnEntryFrom(Type stateType, MethodCallExpression methodCall);
        void AddOnEntryFromWP(Type stateType, MethodCallExpression methodCall);
    }
}
