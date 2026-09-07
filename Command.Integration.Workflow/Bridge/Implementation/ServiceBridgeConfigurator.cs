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
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class ServiceBridgeConfigurator(
        IBridgeBuilderContext context)
        : IConfigurator<ServiceBridge>
    {
        public void Configure(ServiceBridge product)
        {
            var setting = CreateWorkflowConfigurationSetting();
            product.Configure(setting);
        }

        private ConfigurationSetting CreateWorkflowConfigurationSetting()
        {
            //  1. overall workflow configuration data
            var startState = context.GetSetting<string, string, Type>(
                string.Empty, nameof(WorkflowConfigurationData.StartState))!;

            var nonTerminalStates = context.GetAllNonTerminalStates();
            var terminalStates = context.GetAllTerminalStates();
            var triggers = context.GetAllTriggers();

            var onTransitioned = context.HasCallback(
                    nameof(WorkflowConfigurationData.OnTransitioned));
            var onTransitionCompleted = context.HasCallback(
                    nameof(WorkflowConfigurationData.OnTransitionCompleted)); 

            //  2. state configuration data
            var terminalStateConfigurations = terminalStates
                .Select(s => GetStateConfiguration(s));
            var nonTerminalStateConfigurations = nonTerminalStates
                .Select(s => GetStateConfiguration(s));

            //  3. triggers configuration data
            TriggerConfigurationData[] triggerConfigurations = [..
                triggers.Select(t => 
                    new TriggerConfigurationData(t,
                        context.GetGuard(t),
                        context.GetGuardWP(t),
                        context.HasCallback(
                            t, nameof(TriggerConfigurationData.OnTransition)),
                        context.HasCallback(
                            t, nameof(TriggerConfigurationData.OnTransitionWP))
                        ))];

            // assembling service bridge configuration
            //  4. service bridge configuration data
            WorkflowConfigurationData workflowConfigurationData =
                new(startState, nonTerminalStates, terminalStates,
                    triggers, 
                    [..nonTerminalStateConfigurations, ..terminalStateConfigurations],
                    triggerConfigurations,
                    onTransitioned, onTransitionCompleted);
            
            return workflowConfigurationData;
        }

        private StateConfigurationData GetStateConfiguration(Type stateType)
        {
            var triggers = context.GetStateTransitions(stateType);
            var substateOf = context.GetSetting<Type, string, Type>(
                stateType, nameof(StateConfigurationData.SubstateOf));

            
            Func<string,bool> callbackSettings = (name)=>context.HasCallback(stateType,name);
            var transitionCallbackSettings = context.
                GetAllSettings<Type, string, MethodCallExpression>(stateType);
            return new(
                stateType, 
                triggers,
                [..transitionCallbackSettings.Where(kvp=>kvp.Key == nameof(
                    WorkflowDomain.EntryFromWNP.OnEntryFrom)).Select(kvp=>kvp.Value)],
                [..transitionCallbackSettings.Where(kvp=>kvp.Key == nameof(
                    WorkflowDomain.EntryFromWP.OnEntryFromWP)).Select(kvp=>kvp.Value)],
                substateOf,
                callbackSettings(nameof(StateConfigurationData.OnActivate)),
                callbackSettings(nameof(StateConfigurationData.OnDeactivate)),
                callbackSettings(nameof(StateConfigurationData.OnEntry)),
                callbackSettings(nameof(StateConfigurationData.OnExit)),
                callbackSettings(nameof(StateConfigurationData.OnEntryWP)),
                callbackSettings(nameof(StateConfigurationData.OnExitWP))
            );
        }
    }
}
