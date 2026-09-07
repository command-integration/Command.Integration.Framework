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

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeBuilderStateContext
        : IBridgeBulderStateContext
    {
        public void AddSetting<TParameter, TSetting>(
            IContext context, Type stateType, 
            TParameter parameter, TSetting setting)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.CreateSetting(context, stateType, parameter, setting);
        }

        public void CreateState(IContext context, Type stateType, bool isTerminal)
        {
            if (context.HasStorage<KeyValuePair<Type,bool>>())
            {
                context.Add(KeyValuePair.Create(stateType, isTerminal));
            }
            else
            {
                context.Store(kvp=>kvp.Key, KeyValuePair.Create(stateType,isTerminal));
            }
        }

        public IEnumerable<Type> GetAll(IContext context)
        {
            return context.GetAll<Type,KeyValuePair<Type,bool>>()
                .Select(kvp=>kvp.Key);
        }

        public IEnumerable<Type> GetAll(IContext context, Func<Type, bool> predicate)
        {
            return context.GetAll<Type,KeyValuePair<Type,bool>>(
                kvp=>predicate(kvp.Key))
                .Select(kvp=>kvp.Key);
        }

        public IEnumerable<Type> GetAllNonTerminalStates(IContext context)
        {
            return context.GetAll<Type,KeyValuePair<Type,bool>>(
                KeyValuePair=>!KeyValuePair.Value)
                .Select(KeyValuePair=>KeyValuePair.Key);
        }

        public IEnumerable<Type> GetAllTerminalStates(IContext context)
        {
            return context.GetAll<Type, KeyValuePair<Type, bool>>(
                KeyValuePair => KeyValuePair.Value)
                .Select(KeyValuePair => KeyValuePair.Key);
        }

        public TSetting? GetSetting<TParameter, TSetting>(IContext context, Type stateType, TParameter parameter)
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<TParameter,TSetting>(
                context, stateType, parameter);
        }

        public IEnumerable<KeyValuePair<TParameter,TSetting>> GetAllSettings<TParameter, TSetting>(
            IContext context, Type stateType)
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetAllSettings<TParameter, TSetting>(
                context, t => t == stateType);
        }
        public IEnumerable<MethodCallExpression> GetTransitons(IContext context, Type stateType)
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetAllSettings<string, MethodCallExpression>(
                context,  t => t == stateType)
                .Select(kvp=>kvp.Value);
        }

        public void PermitTransition(IContext context, string transitionName, MethodCallExpression transition)
        {
            var setting = context.GetStoredSettings<Type>();
            setting.CreateSetting(context,
                transition.Object!.Type,
                //transition.Method.DeclaringType!,
                transitionName, transition);
        }
    }
}
