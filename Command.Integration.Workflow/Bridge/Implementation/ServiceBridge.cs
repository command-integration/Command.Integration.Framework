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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.StateMachine.FiniteStateMachine;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    public class ServiceBridge(IServiceBridgeContext context)
        : IServiceBridge, IConfigurable
 
    {
        public string? Protocol => context.GetCurrentProtocol();

        public FSMOutput Process(IDataChannel<FSMInput> channel)
        {
            //// check the provided channel is valid
            //ErrorManagementExtension.Create()
            //    .When(() => channel == null || channel!.Count == 0)
            //    .Notify(ERRORS.EMPTY_COLLECTION, "of FSMInput")
            //    .Throw<InvalidOperationException>();

            var terminalHandler = context.GetTerminationHandler();

            var machine = context.GetStateMachine();

            while (channel.Count > 0)
            {
                // pull the first FSMInput from the channel and pass it to
                // the fsm input handler
                var fsmInput = channel.Consume(nameof(ServiceBridge));
                IFSMInputHandler inputHandler = context.GetFSMInputHandler();

                if (inputHandler.CreateTrigger(context, fsmInput, 
                    out MethodCallExpression trigger, 
                    out object?[] payload))
                {
                    if (machine.CanFire(trigger, payload))
                    {
                        machine.Fire(trigger, payload);
                    }
                    else
                    {
                        var fsmOutput = terminalHandler.CreateInvalidSequenceTerminal(context, fsmInput!);
                        channel.Clear();
                        return fsmOutput;
                    }
                }
                else
                {
                    var fsmOutput = terminalHandler.CreateInvalidTokenOutput(context, fsmInput!);
                    channel.Clear();
                    return fsmOutput;
                }
            }

            // At this (only at this point) we have arrived at a terminal state
            var terminalObject = terminalHandler.CreateTerminalState(
                context, machine.State!);
            channel.Clear();
            return terminalObject;
        }

        public virtual void Configure(ConfigurationSetting configSettings)
        {
            context.Reset();
            // service that provides a unique name across the framework
            var nameService = context.GetNameService();

            // extracting the workflow configuration data
            var data = (WorkflowConfigurationData)configSettings;

            // compute protocol
            context.SetCurrentProtocol(
                nameService.CreateName(
                    data.StartState,
                    data.NonTerminalStates));

            // use state map to initialize the underlying StateMachine
            IStateMachine machine = context.GetStateMachine();
            machine.Reset(data.StartState);

            // configure the service module's agent 
            context.SetModuleName(data.ModuleName);

            // Set the transition event callbacks
            foreach ((var trigger, var guard) in data.TriggerConfigurations
                .Where(t=>t.Guard != null)
                .Select(t=>KeyValuePair.Create(t.Trigger,t.Guard!)))
            {
                machine.Guard(trigger,guard);
            }
        }

        public void Reset()
        {
            context.Reset();
        }
    }
}
