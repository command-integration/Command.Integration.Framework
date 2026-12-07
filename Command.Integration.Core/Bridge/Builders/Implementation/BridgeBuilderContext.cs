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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeBuilderContext(
        IContext context,
        IBridgeBuilderHandler buildHandler,
        IFSMDiscoverer fsmDiscoverer,
        IBridgeBuilderTriggerHandler triggerBuilderHandler,
        IEnvironmentContext environment)
        : IBridgeBuilderContext
    {

        public IBridgeTriggerBuilder GetTriggerBuilder()
        {
            return new BridgeTriggerBuilder(this);
        }

        public void AddTerminal(Type stateType)
        {
            AddState(
                GetNameService().CreateName(stateType),
                new StateConfigurationData(stateType));
        }

        private void AddState(string stateName, StateConfigurationData data)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Add(context, typeof(StateConfigurationData),
                stateName, data);
        }
        private Type[] GetAllStates(bool onlyTerminal=false, bool onlyNonTerminal = false)
        {
            var settings = context.GetStoredSettings<Type>();
            var allStates = settings.GetAllSettings<string, StateConfigurationData>(context,
                t => t == typeof(StateConfigurationData));
            var requestedStates = allStates.Where(kvp =>
            {
                var interfaces = kvp.Value.State.GetInterfaces();
                return !(onlyNonTerminal ^ onlyTerminal)
                || (onlyTerminal && interfaces.Length == 0)
                || (onlyTerminal && interfaces.All(i => i != typeof(IState)))
                || (onlyNonTerminal && interfaces.Any(i => i == typeof(IState)));
            });
            return [..requestedStates.Select(kvp => kvp.Value.State)];
        }
        public Type[] GetAllTerminalStates()
        {
            return GetAllStates(onlyTerminal: true);
        }
        public Type[] GetAllNonTerminalStates()
        {
            return GetAllStates(onlyNonTerminal:true);
        }

        void IBridgeBuilderContext.AddNonTerminal(Type nonTerminalType)
        {
            AddState(
                GetNameService().CreateName(nonTerminalType),
                 new StateConfigurationData(nonTerminalType));

        }

        void IBridgeBuilderContext.SetStartState(Type startState)
        {
            // adding to state configuration data
            var settings = context.GetStoredSettings<Type>();
            settings.Set(
                context, typeof(WorkflowConfigurationData), 
                nameof(WorkflowConfigurationData.StartState), startState);
        }

        public void CreateTransition(
            MethodCallExpression transition,
            Func<object?[], bool>? guard = null)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Add(context, typeof(TriggerConfigurationData),
                GetNameService().CreateName(transition),
                new TriggerConfigurationData(transition, guard));
        }

        public INameService GetNameService()
        {
            return environment.GetModule<INameService>();
        }

        public void CreateGlobalGuard(Func<bool> condition)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Add(context, typeof(WorkflowConfigurationData),
                nameof(WorkflowConfigurationData.Guard), condition);
        }

        public void AddGuard(
            MethodCallExpression transition, 
            Func<bool> condition)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(context,
                typeof(TriggerConfigurationData),
                GetNameService().CreateName(transition),
                condition);
        }

        public MethodCallExpression[] GetAllTriggers()
        {
            var settings = context.GetStoredSettings<Type>();
            return [..settings.GetAllSettings<string, TriggerConfigurationData>(
                context,t=>t.Equals(typeof(TriggerConfigurationData)))
                .Select(kvp=>kvp.Value.Trigger)];
        }

        public Func<object?[], bool>? GetGuard(MethodCallExpression transition)
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, TriggerConfigurationData>(
                context, typeof(TriggerConfigurationData),
                GetNameService().CreateName(transition))?.Guard;
        }

        public IBridgeBuilderHandler GetBridgeBuilderHandler()
        {
            return buildHandler;
        }

        public void SetMaximumSequenceLength(int maximumSequenceLength)
        {
            // adding to workflow
            var settings = context.GetStoredSettings<Type>();
            settings.Set(
                context, typeof(WorkflowConfigurationData),
                nameof(WorkflowConfigurationData.MaximumSequenceLength),
                maximumSequenceLength);

        }

        IFSMDiscoverer IBridgeBuilderContext.GetFSMDiscoverer()
        {
            return fsmDiscoverer;
        }

        public void CreateModule(string moduleName)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(context, typeof(WorkflowConfigurationData),
                nameof(WorkflowConfigurationData.ModuleName),
                moduleName);
        }

        public void SetMasterState(Type stateType, Type masterType)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(context, typeof(StateConfigurationData),
                GetNameService().CreateName(stateType),
                new StateConfigurationData(stateType, masterType));
        }

        public WorkflowConfigurationData GetWorkflowConfigurationData()
        {
            var nameService = GetNameService();
            var settings = context.GetStoredSettings<Type>();
            var moduleName = settings.GetSetting<string, string>(context,
                    typeof(WorkflowConfigurationData),
                    nameof(WorkflowConfigurationData.ModuleName))!;
            var startState = settings.GetSetting<string, Type>(context,
                    typeof(WorkflowConfigurationData),
                    nameof(WorkflowConfigurationData.StartState))!;
            var nonTerminals = GetAllNonTerminalStates();
            var protocolId = nameService.CreateName(startState, nonTerminals);
            var workflowData = new WorkflowConfigurationData(
                protocolId, moduleName, startState, nonTerminals,
                GetAllTerminalStates(),
                GetAllTriggers(),
                [..settings.GetAllSettings<string,StateConfigurationData>(context)
                    .Select(kvp=>kvp.Value)],
                [..settings.GetAllSettings<string,TriggerConfigurationData>(context)
                    .Select(kvp=>kvp.Value)],
                settings.GetSetting<string, int>(context,
                    typeof(WorkflowConfigurationData),
                    nameof(WorkflowConfigurationData.MaximumSequenceLength)),
                settings.GetSetting<string, Func<bool>?>(context,
                    typeof(WorkflowConfigurationData),
                    nameof(WorkflowConfigurationData.Guard)));
            return workflowData;
        }

        public bool ContainsState(Type stateType)
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string,StateConfigurationData>(
                context, typeof(StateConfigurationData),
                GetNameService().CreateName(stateType)) != null;
        }

        public IBridgeBuilderTriggerHandler GetBridgeBuilderTriggerHandler()
        {
            return triggerBuilderHandler;
        }

        public ICallbackCoordinatorInternal GetCallbackCoordinatorInternal()
        {
            return environment.GetModule<ICallbackCoordinatorInternal>();
        }

        public void Reset()
        {
            context.Reset();
        }
    }
}
