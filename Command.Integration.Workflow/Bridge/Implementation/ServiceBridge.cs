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

using Command.Integration.Core;
using Command.Integration.Core.Bridge;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Utility;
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

            // extract terminal states and store the array into the context
            // for handlers to access them
            var terminalStates = data.TerminalStates;
            context.SetResource(data.TerminalStates);

            // obtain states from state configuration data and create tuples
            // matching them with their names
            var statesAndTypes = ((Type[])[.. data.NonTerminalStates, .. data.TerminalStates])
                .Select(t =>
                {
                    (Type type, string state) = (t, nameService.CreateName(t));
                    return (type, state);
                });

            // create and store the mapping function: Func<Type,string> and
            // Func<string,Type> and store them to context
            CreateMappers(
                (statesAndTypes.Select(item=>KeyValuePair.Create(item.type,item.state)).ToDictionary(),
                statesAndTypes.Select(item=>KeyValuePair.Create(item.state,item.type)).ToDictionary()));



            // obtain MethodCallExpressions from trigger configurations and create
            // tuples matching them with their names
            var triggersAndCalls = data.Triggers.Select(c =>
            {
                (MethodCallExpression call, string trigger) =
                (c, nameService.CreateName(c));
                return (call, trigger);
            });

            // create and store the mapping functions:
            // Func<MethodCallExpression,string> and Func<string,MethodCallExpression>
            CreateMappers<MethodCallExpression>(
                (triggersAndCalls.Select(item=>KeyValuePair.Create(item.call, item.trigger))
                    .ToDictionary(new MethodCallExpressionSemanticComparer()),
                triggersAndCalls.Select(item=>KeyValuePair.Create(item.trigger, item.call)).ToDictionary()));

            // store triggers to the context
            context.SetResource(data.TriggerConfigurations);

            // load required inter fluent-interface, state-machine maps
            var stateMap = context.GetResource<Func<Type, string>>()!;
            var triggerMap = context.GetResource<Func<MethodCallExpression, string>>()!;
            var inverseTriggerMap = context.GetResource<
                Func<string, MethodCallExpression>>()!;

            // CREATING AND CONFIGUR THE STATE-MACHINE INSTANCE UNDERLYING THIS
            // BRIDGE DISTINGUISH THE STATIC STRUCTURAL AND DYNAMIC EVENT
            // CONFIGURATION SEPARATELY AND IN PARALLEL

            // Note: label A is used for static, and B is used for dynamic
            // configurations, no label is used to prepare data for configuration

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

        private void CreateMappers<TData>(
            (Dictionary<TData,string>, Dictionary<string,TData>) dataNameTuples)
            where TData : notnull
        {
            //  1.  create the direct mapping dictionary, construct a mapping
            //      function and store it to the context
            (var directMap, var inverseMap) = dataNameTuples;
            context.SetResource(
                BridgeHelpers
                .CreateMapper(directMap));

            //  2.  create the inverse mapping dictionary, construct a mapping
            //      function and store it to the context
            context.SetResource(
                BridgeHelpers
                .CreateMapper(inverseMap));
        }

        public void Reset()
        {
            context.Reset();
        }
    }
}
