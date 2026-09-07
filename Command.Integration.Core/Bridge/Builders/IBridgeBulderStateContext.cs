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

using Command.Integration.Core.Context;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder
{
    // using shared context
    public interface IBridgeBulderStateContext
    {
        // creates list storage for states in FSM
        void CreateState(IContext context, Type stateType, bool isTerminal = false);
        
        void PermitTransition(IContext context, string transitionName, MethodCallExpression transition);
        
        TSetting? GetSetting<TParameter, TSetting>(
            IContext context, Type stateType,
            TParameter parameter);

        IEnumerable<KeyValuePair<TParameter,TSetting>> GetAllSettings<TParameter, TSetting>(
            IContext context, Type stateType);

        void AddSetting<TParameter, TSetting>(
            IContext context, Type stateType, 
            TParameter parameter, TSetting setting);
        
        IEnumerable<MethodCallExpression> GetTransitons(IContext context, Type stateType);

        IEnumerable<Type> GetAll(IContext context);
        
        IEnumerable<Type> GetAll(IContext context, Func<Type, bool> predicate);
        
        IEnumerable<Type> GetAllTerminalStates(IContext context);
        
        IEnumerable<Type> GetAllNonTerminalStates(IContext context);
    }
}
