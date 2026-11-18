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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.Proxy;
using Command.Integration.Environment;
using Command.Integration.Environment.Extensions;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.Validation;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Command.Integration.Validation.ExceptionBuilder;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Reflection;

namespace Command.Integration.Framework.Test.Experiment
{
    public class ValidationInterceptionTestFixture : IDisposable
    {
        public IServiceCollection Services { get; } = new ServiceCollection();
        public void Dispose()
        {            
        }

        public ValidationInterceptionTestFixture()
        {
            Services.AddIntegrationCoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreProxyServices();
            Services.AddCoreBridgeServices();
            Services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            Services.AddCoreCallbackCoordinationServices();
            Services.AddStateMachineServices();
            Services.AddWorkflowServices();
            Services.AddExceptionalConditionServices();
            Services.AddValidationEnvironment();
            Services.AddKeyedTransient<IServiceBridgeTerminal, BuildExceptionTerminal>("ExceptionBuilder");
        }
    }

    public partial class ValidationInterceptionTest :
        IClassFixture<ValidationInterceptionTestFixture>, IDisposable
    {
        public void Dispose()
        {
            _testScope.Dispose();
            _rootServiceProvider.Dispose();
        }

        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;

        public ValidationInterceptionTest(ValidationInterceptionTestFixture fixture)
        {
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions()
                {
                    ValidateScopes = true
                });
            _testScope = _rootServiceProvider.CreateScope();
        }

        private IServiceProvider Provider => _testScope.ServiceProvider;

        [Fact]
        public void TestValidationWithInterception()
        {
            var actionWithArgumentsMethod = typeof(IValidationTestTarget)
                    .GetMethod(nameof(IValidationTestTarget.ActionWithArguments))!;
            var funcWithArgumentsMethod = typeof(IValidationTestTarget)
                    .GetMethod(nameof(IValidationTestTarget.FuncWithArguments))!;
            Dictionary<MethodInfo, object?[]> testArguments = new()
            {
                {actionWithArgumentsMethod, [2,DateTime.Now, "null"] },
                {funcWithArgumentsMethod, [2026,10,3] }
            };

            var callbackCoordinator = Provider.GetRequiredService<ICallbackCoordinator>();
            var compiler = Provider.GetRequiredService<IValidationRuleBuilder>();

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IValidation,
                Func<MethodInfo, ITarget>, IValidationRuleBuilder, Action<MethodInfo>>(
                    v => v.On, b => b.OnOn, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ITarget,
                Func<string, ICondition>, IValidationRuleBuilder, Action<string>>(
                    t => t.ForParameter, b => b.OnForParameter, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, ICondition>, IValidationRuleBuilder, Action<string>>(
                    t => t.ForParameter, b => b.OnForParameter, compiler);


            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Type, object, ICondition>, IValidationRuleBuilder, Action<Type, object?>>(
                    c => c.WithArgument, b => b.OnWithArgument, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Type, Type, object, string, string, ICondition>,
                IValidationRuleBuilder, Action<Type, Type, object, string, string>>(
                    t => t.WithArgument, b => b.OnWithArgument, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Func<object?[], bool>, string[], ICondition>,
                IValidationRuleBuilder, Action<Func<object?[], bool>, string[]>>(
                    t => t.WithArgument, b => b.OnWithArgument, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<Type, string, IExpression>,
                IValidationRuleBuilder, Action<Type, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, IExpression>, IValidationRuleBuilder, Action<string>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ICondition,
                Func<Type, Type, IExpression>, IValidationRuleBuilder, Action<Type, Type>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ICondition,
                Func<Type, IExpression>, IValidationRuleBuilder, Action<Type>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ITarget,
                Func<Type, string, string, IExpression>,
                IValidationRuleBuilder, Action<Type, string, string>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ITarget,
                Func<string, string, IExpression>,
                IValidationRuleBuilder, Action<string, string>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<Type, string, IExpression>,
                IValidationRuleBuilder, Action<Type, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, IExpression>,
                IValidationRuleBuilder, Action<string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, string, IExpression>, IValidationRuleBuilder,
                Action<string, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IExpression,
                Func<IOperator>, IValidationRuleBuilder, Action>(
                    o => o.Or, b => b.OnOr, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IExpression,
                Func<IOperator>, IValidationRuleBuilder, Action>(
                    o => o.And, b => b.OnAnd, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<ICondition>, IValidationRuleBuilder, Action>(
                    o => o.Not, b => b.OnNot, compiler);

            // 2. acquire an IBridgeBuilder service
            var bridgeBuilder = Provider.GetRequiredService<IBridgeBuilder>();
            bridgeBuilder.CreateModule("ExceptionBuilder");

            // 3. Setup workflow engine to create the LogicalExpression language compiler
            bridgeBuilder.Create<IValidation>(DiscoveryOption.Complete, 100);

            // 7. acquire builder to create a client bridge
            var builder = Provider.GetRequiredService<IBuilder>();
            IClientBridge bridge = builder.Build<IClientBridge, ClientBridge>();
            Func<MethodInfo, object?[], Exception> validator = bridge.Start<IValidation>()
                .On(actionWithArgumentsMethod)
                .ForParameter("first")
                .WithArgument(typeof(int), testArguments[actionWithArgumentsMethod][0])
                .ThrowWhen(typeof(Equal<,>),typeof(InvalidOperationException))
                .And()
                .ForParameter("second")
                .WithArgument(typeof(DateTime), testArguments[actionWithArgumentsMethod][1])
                .ThrowWhen(typeof(Equal<,>))
                .And()
                .ForParameter("third")
                .WithArgument(typeof(string), testArguments[actionWithArgumentsMethod][2])
                .ThrowWhen(typeof(Equal<,>))
                .Build();

            ValidationRulesCache.Add(actionWithArgumentsMethod, validator);

            validator = bridge.Start<IValidation>()
                .On(funcWithArgumentsMethod)
                .ForParameter("year")
                .WithArgument(typeof(int), testArguments[funcWithArgumentsMethod][0])
                .ThrowWhen(typeof(Equal<,>), typeof(InvalidOperationException))
                .And()
                .ForParameter("month")
                .WithArgument(typeof(int), testArguments[funcWithArgumentsMethod][1])
                .ThrowWhen(typeof(Equal<,>))
                .And()
                .ForParameter("day")
                .WithArgument(typeof(int), testArguments[funcWithArgumentsMethod][2])
                .ThrowWhen(typeof(Equal<,>))
                .Build();

            ValidationRulesCache.Add(funcWithArgumentsMethod, validator);

            ValidationTestTarget target = new ();
            IPurposeProxyGenerator  proxyGenerator = Provider.
                GetRequiredService<IPurposeProxyGenerator>();
            IValidationTestTarget proxyTarget =  proxyGenerator
                .Generate<IValidationTestTarget>(
                    target, InterceptionType.RequestValidation);

            Assert.Throws<InvalidOperationException>(()=>
            proxyTarget.ActionWithArguments(0, 
                (DateTime)testArguments[actionWithArgumentsMethod][1],
                (string)testArguments[actionWithArgumentsMethod][2])
            );
            proxyTarget.ActionWithArguments(
                (int)testArguments[actionWithArgumentsMethod][0],
                (DateTime)testArguments[actionWithArgumentsMethod][1],
                (string)testArguments[actionWithArgumentsMethod][2]
            );
            Assert.Equal(0, target.InvocationCount(actionWithArgumentsMethod));
        }
    }
}
