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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.Environment;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Sessions;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Command.Integration.Validation.ExceptionBuilder;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.ValidationTests
{
    public class LoadedValidationScenario
    {
        private readonly ExecutionSession _session;
        private IClientBridge _clientBridge;
        public LoadedValidationScenario()
        {
            //_session = new ExecutionSession(
            //    services =>
            //    {
            //        services.AddIntegrationCoreServices()
            //        .AddCoreDataContextServices()
            //        .AddCoreBridgeBuilderServices()
            //        .AddCoreBridgeServices()
            //        .AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>()
            //        .AddWorkflowServices()
            //        .AddStateMachineServices()
            //        .AddCoreCallbackCoordinationServices()
            //        .AddExceptionalConditionServices()
            //        .AddKeyedTransient<IServiceBridgeTerminal, BuildExceptionTerminal>(
            //            "ExceptionBuilder")
            //        .AddSingleton<IValidationRuleBuilder, ValidationExceptionBuilder>();
            //    }, 1, new(typeof(IContext)), new(typeof(INameService)),
            //    new(typeof(IDataChannel<FSMInput>)), new(typeof(IStoredSettings<Type>)),
            //    new(typeof(IBridgeBuilder)), new(typeof(ICommandClock)),
            //    new(typeof(IStateMachine)), new(typeof(ICallbackCoordinatorInternal)),
            //    new(typeof(ICallbackCoordinator)), new(typeof(IValidationRuleBuilder)),
            //    new SessionKeyedServiceKey(typeof(IServiceBridgeTerminal), "ExceptionBuilder"));
        }

        public void Initialize()
        {
            //var builder = _session.GetRequiredService<IBridgeBuilder>();
            //builder.CreateModule("ExceptionBuilder")
            //    .Create<IValidation>(DiscoveryOption.Complete, 100);
            //builder.Build();

            //var nameService = _session.GetRequiredService<INameService>();
            //var protocolId = nameService.CreateName(typeof(IValidation),
            //    [typeof(IValidation), typeof(ITarget), typeof(ICondition),
            //     typeof(IExpression), typeof(IOperator)]);
            //var clientId = nameService.CreateName(typeof(ValidationWithNoLoadScenario));
            //_clientBridge = _session.GetModule<IClientBridge>(clientId,
            //    protocolId, "ExceptionBuilder");

            //var exceptionBuilder = _session.GetRequiredService<IValidationRuleBuilder>();
            //exceptionBuilder.Subscribe();
        }

        public void Execute()
        {
            //_clientBridge.Start<IValidation>()
            //    .On(typeof(IBridgeBuilder).GetMethod(
            //        nameof(IBridgeBuilder.SetMaximumSequenceLength))!)
            //    .ForParameter("maximumSequenceLength")
            //    .WithArgument(typeof(int), 0)
            //    .ThrowWhen(typeof(GreaterThan<,>))
            //    .Build();
        }

        public void Dispose()
        {
            //_session.Dispose();
        }
    }
}
