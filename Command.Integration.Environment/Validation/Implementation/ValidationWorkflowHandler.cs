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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.ExceptionBuilder;
using Command.Integration.Workflow.Bridge.Implementation;
using System.Reflection;

namespace Command.Integration.Environment.Validation.Implementation
{
    internal class ValidationWorkflowHandler
        : IValidationWorkflowHandler
    {
        public IClientBridge Build(IValidationEnvironmentContext context)
        {
            var bridge = context.GetClientBridge();
            if (bridge == null)
            {
                ICallbackCoordinator callbackCoordinator = context.GetCallbackCoordinator();
                IValidationRuleBuilder ruleEngine = context.GetValidationRuleBuilder();

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IValidation,
                    Func<MethodInfo, ITarget>, IValidationRuleBuilder, Action<MethodInfo>>(
                        v => v.On, b => b.OnOn, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, ITarget,
                    Func<string, ICondition>, IValidationRuleBuilder, Action<string>>(
                        t => t.ForParameter, b => b.OnForParameter, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IOperator,
                    Func<string, ICondition>, IValidationRuleBuilder, Action<string>>(
                        t => t.ForParameter, b => b.OnForParameter, ruleEngine);


                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnInternal, ICondition,
                    Func<Type, object, ICondition>, IValidationRuleBuilder, Action<Type, object?>>(
                        c => c.WithArgument, b => b.OnWithArgument, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnInternal, ICondition,
                    Func<Type, Type, object, string, string, ICondition>,
                    IValidationRuleBuilder, Action<Type, Type, object, string, string>>(
                        t => t.WithArgument, b => b.OnWithArgument, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnInternal, ICondition,
                    Func<Func<object?[], bool>, string[], ICondition>,
                    IValidationRuleBuilder, Action<Func<object?[], bool>, string[]>>(
                        c => c.WithArgument, b => b.OnWithArgument, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IOperator,
                    Func<Type, string, IExpression>,
                    IValidationRuleBuilder, Action<Type, string>>(
                        o => o.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IOperator,
                    Func<string, IExpression>, IValidationRuleBuilder, Action<string>>(
                        t => t.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, ICondition,
                    Func<Type, Type, IExpression>, IValidationRuleBuilder, Action<Type, Type>>(
                        t => t.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, ICondition,
                    Func<Type, IExpression>, IValidationRuleBuilder, Action<Type>>(
                        t => t.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, ITarget,
                    Func<Type, string, string, IExpression>,
                    IValidationRuleBuilder, Action<Type, string, string>>(
                        t => t.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, ITarget,
                    Func<string, string, IExpression>,
                    IValidationRuleBuilder, Action<string, string>>(
                        t => t.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IOperator,
                    Func<Type, string, IExpression>,
                    IValidationRuleBuilder, Action<Type, string>>(
                        o => o.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IOperator,
                    Func<string, IExpression>,
                    IValidationRuleBuilder, Action<string>>(
                        o => o.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IOperator,
                    Func<string, string, IExpression>, IValidationRuleBuilder,
                    Action<string, string>>(
                        o => o.ThrowWhen, b => b.OnThrowWhen, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IExpression,
                    Func<IOperator>, IValidationRuleBuilder, Action>(
                        o => o.Or, b => b.OnOr, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnEntryFrom, IExpression,
                    Func<IOperator>, IValidationRuleBuilder, Action>(
                        o => o.And, b => b.OnAnd, ruleEngine);

                callbackCoordinator.Subscribe<
                    WorkflowDomain.OnInternal, ICondition,
                    Func<ICondition>, IValidationRuleBuilder, Action>(
                        o => o.Not, b => b.OnNot, ruleEngine);

                // 2. acquire an IBridgeBuilder service
                IBridgeBuilder bridgeBuilder = context.GetBridgeBuilder();

                bridgeBuilder.CreateModule("ExceptionBuilder");

                // 3. Setup workflow engine to create the LogicalExpression language compiler
                bridgeBuilder.Create<IValidation>(DiscoveryOption.Complete,100);

                // 7. acquire builder to create a client bridge
                IBuilder builder = context.GetServiceBuilder();
                bridge = builder.Build<IClientBridge, ClientBridge>();
                context.SetClientBridge(bridge);
            }
            return bridge;
        }
    }
}
