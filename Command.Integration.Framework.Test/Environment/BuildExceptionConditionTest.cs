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
using Command.Integration.Environment;
using Command.Integration.Environment.Extensions;
using Command.Integration.StateMachine;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Command.Integration.Validation.ExceptionBuilder;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Framework.Test.Experiment
{
    public class BuildExceptionConditionTestFixture : IDisposable
    {
        public IServiceCollection Services { get; } = new ServiceCollection();

        public BuildExceptionConditionTestFixture()
        {
            Services.AddIntegrationCoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreBridgeServices();
            Services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            Services.AddCoreCallbackCoordinationServices();
            Services.AddStateMachineServices();
            Services.AddWorkflowServices();
            Services.AddExceptionalConditionServices();
            Services.AddValidationEnvironment();
            Services.AddKeyedTransient<IServiceBridgeTerminal, BuildExceptionTerminal>("ExceptionBuilder");
            Services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
        }
        public void Dispose()
        {
        }
    }
    public class BuildExceptionConditionTest
        : IClassFixture<BuildExceptionConditionTestFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
        private IServiceScope _testScope;

        public void Dispose()
        {
            _rootServiceProvider.Dispose();
            _testScope.Dispose();
        }

        public BuildExceptionConditionTest(BuildExceptionConditionTestFixture fixture)
        {
            var serviceNames = fixture.Services.Select(s =>
            {
                var serviceName = s.ServiceType.GetFullName();
                return serviceName;
            }).Order();
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions()
                {
                    ValidateScopes = true
                }
            );
            _testScope = _rootServiceProvider.CreateScope();
        }

        private IServiceProvider Provider => _testScope.ServiceProvider;

        [Fact]
        public void BuildingExceptionalConditionsTest()
        {
            var context = new TestClassContext() { Name = "SomeSpace" };
            Expression<Func<TestClassContext, string?>> lambda = c => c.Name;
            var lengthConditionId = Provider
                .GetRequiredService<IDelegateSelector>()
                .On<TestClass, Action<string, int>>(tc => tc.Operation)
                .WithParameter("length").Argument(0)
                .Build(typeof(Equal<,>));

            IExceptionalConditionFactory<ArgumentException> factory = Provider
                .GetRequiredService<IExceptionalConditionFactory<ArgumentException>>();
            IExceptionalCondition<ArgumentException> lengthEquality = factory.Create(lengthConditionId);
            MethodInfo operationMethod = typeof(TestClass).GetMethod(nameof(TestClass.Operation))!;
            object?[] arguments = [null, 0];

            Assert.True(lengthEquality.IsValid(operationMethod, arguments));

            var nameConditionId = Provider.GetRequiredService<IDelegateSelector>()
                .On<TestClass, Action<string, int>>(tc => tc.Operation)
                .WithParameter("name")
                .Argument(lambda,context)
                .Build(typeof(Equal<,,>));

            IExceptionalConditionFactory<InvalidOperationException> nameFactory = Provider
                .GetRequiredService< IExceptionalConditionFactory<InvalidOperationException>>();
            IExceptionalCondition<InvalidOperationException> nameEquality = nameFactory
                .Create(nameConditionId);
            Assert.False(nameEquality.IsValid(operationMethod, arguments));

        }

        [Fact]
        public void BuildingValidatorTest()
        {
            // test data
            var context = new TestClassContext() { Name = "SomeSpace" };
            Expression<Func<TestClassContext, string?>> lambda = c => c.Name;
            var lengthConditionId = Provider
                .GetRequiredService<IDelegateSelector>()
                .On<TestClass, Action<string, int>>(tc => tc.Operation)
                .WithParameter("length")
                .Argument(0)
                .Build(typeof(Equal<,>));
            var nameConditionId = Provider.GetRequiredService<IDelegateSelector>()
                .On<TestClass, Action<string, int>>(tc => tc.Operation)
                .WithParameter("name")
                .Argument(lambda, context)
                .Build(typeof(Equal<,,>));

            MethodInfo operationMethod = typeof(TestClass).GetMethod(nameof(TestClass.Operation))!;
            object?[] arguments = ["", 5];
            var expectedException = new ArgumentException("length should be equal to 0.");

            // setup the test
            // 1. acquire an IBridgeBuilder service
            var bridgeBuilder = Provider.GetRequiredService<IBridgeBuilder>();

            bridgeBuilder.CreateModule("ExceptionBuilder");

            // 2. Setup workflow engine to create the LogicalExpression language compiler
            bridgeBuilder.Create<IValidation>(DiscoveryOption.Complete);

            // 3. acquire builder to create a client bridge
            var builder = Provider.GetRequiredService<IBuilder>();
            IClientBridge bridge = builder.Build<IClientBridge, ClientBridge>();

            // 4. wiring up events to callbacks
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
                Func<Func<object?[],bool>, string[], ICondition>, 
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
                Func<Type,Type, IExpression>, IValidationRuleBuilder, Action<Type,Type>>(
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
                Func<Type, string,IExpression>,
                IValidationRuleBuilder, Action<Type, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, IExpression>,
                IValidationRuleBuilder, Action<string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, compiler);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator, 
                Func<string,string,IExpression>, IValidationRuleBuilder, 
                Action<string,string>>(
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

            // 5. create the validation rule statement
            Func<MethodInfo, object?[], Exception> validator = bridge.Start<IValidation>()
                .On(operationMethod)
                .ThrowWhen("length",lengthConditionId)
                .And()
                .ThrowWhen("name", nameConditionId)
                .Build();

            // 6. Verify
            var actualValidity = validator(operationMethod, arguments);
            Assert.Same(expectedException.GetType(), actualValidity.GetType());
            Assert.Equal(expectedException.Message, actualValidity.Message);
        }
    }
}
