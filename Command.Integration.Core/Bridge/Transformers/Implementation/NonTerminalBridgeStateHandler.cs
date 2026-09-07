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

using Command.Integration.Core.DTO;
using Stateless;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{
    internal class NonTerminalBridgeStateHandler<TInterface>
        : TerminalBridgeStateHandler, IBridgeStateHandler<TInterface>
        where TInterface : class, IState
    {
        public void ConfigureTriggers(IServiceBridgeContext context)
        {
            GetContextResource(
                context, out StateMachine<string, string>.StateConfiguration stateConfiguration);
            GetContextResource(
                context, out StateConfigurationData stateData);
            GetContextResource(
                context, out (Dictionary<Type, string>, Dictionary<string, Type>) states);
            GetContextResource(
                context, out (Dictionary<MethodCallExpression, string>, Dictionary<string, MethodCallExpression>) triggers);
            (var typeToState, _) = states;
            (var callToTrigger, var triggerToCall) = triggers;

            // transitions from the state
            GetContextResource(
                context, out IEnumerable<TriggerConfigurationData> stateTransitions);
           
            // configure non-terminal specific state events
            ConfigureStateEvent(stateData.OnExit, stateConfiguration.OnExit);
            ConfigureStateEvent(triggerToCall, stateData.OnExitTransition,
                stateConfiguration.OnExit);

            foreach (var stateTransition in stateTransitions)

            {
                Permit(context, stateConfiguration, stateTransition,
                    typeToState, callToTrigger);
            }
        }

        private void Permit(
            IServiceBridgeContext context,
            StateMachine<string, string>.StateConfiguration stateConfiguration,
            TriggerConfigurationData transition, 
            Dictionary<Type,string> stateMap,
            Dictionary<MethodCallExpression,string> triggerMap)
        {
            var transitionName = triggerMap[transition.Trigger];
            var destinationName = stateMap[transition.Trigger.Method.ReturnType];
            var guards = transition.Guards;
            if (guards.Any())
            {
                if (guards.Length == 1)
                {
                    (var guard, var description) = guards[0];
                    stateConfiguration.PermitIf(
                        transitionName, destinationName,
                        guard, description);
                }
                else
                {
                    var guardsWithDescription = guards.Select(g =>
                    {
                        (var guard, var description) = g;
                        return new Tuple<Func<bool>, string>(guard, description);
                    });
                    stateConfiguration.PermitIf(
                        transitionName, destinationName,
                        [.. guardsWithDescription]);
                }
            }
            else
            {
                stateConfiguration.Permit(transitionName, destinationName);
            }
        }
    }
}
