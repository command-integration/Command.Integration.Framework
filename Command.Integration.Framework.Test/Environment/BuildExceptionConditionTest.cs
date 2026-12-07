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
using Command.Integration.Validation.DTO;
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
            Services.AddEnvironment();
            Services.AddKeyedTransient<IServiceBridgeTerminal>(
                "ExceptionBuilder", 
                (sp,key) => sp.GetRequiredService<ValidationExceptionBuilder>());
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
            MethodInfo operationMethod = typeof(TestClass).GetMethod(nameof(TestClass.Operation))!;
            MethodInfo contextMethod = typeof(TestClassContext).GetMethod(nameof(TestClassContext.GetName))!;
            object?[] arguments = [null, 0];
            var nameParameterInfo = operationMethod.GetParameters()[0];
            var lengthParameterInfo = operationMethod.GetParameters()[1];
            Expression<Func<TestClassContext, string?>> lambda = c => c.Name;
            var lengthConditionId = Provider
                .GetRequiredService<IDelegateSelector>()
                .On<TestClass, Action<string, int>>(tc => tc.Operation)
                .WithParameter("length").Argument(0)
                .Build(typeof(Equal<>),typeof(ArgumentException));

            var lengthSetting = new ExceptionalConditionArgumentCollection(
                lengthConditionId, typeof(ArgumentException), typeof(Equal<>),
                [new ComparisonValueArgument("0", lengthParameterInfo, 0)]);

            IExceptionalCondition<ArgumentException> lengthEquality = Provider
                .GetRequiredService<Equal<ArgumentException>>();
            ((IConfigurable)lengthEquality).Configure(lengthSetting);

            Assert.True(lengthEquality.IsValid(operationMethod, arguments));

            var nameConditionId = Provider.GetRequiredService<IDelegateSelector>()
                .On<TestClass, Action<string, int>>(tc => tc.Operation)
                .WithParameter("name")
                .Argument(typeof(TestClassContext), contextMethod)
                .Build(typeof(Equal<>), typeof(InvalidOperationException));
            var nameSetting = new ExceptionalConditionArgumentCollection(
                nameConditionId, typeof(InvalidOperationException), typeof(Equal<>),
                [new ComparisonStateArgument("0", typeof(TestClassContext), nameParameterInfo, contextMethod)]);
            IExceptionalCondition<InvalidOperationException> nameEquality = Provider
                .GetRequiredService<Equal<InvalidOperationException>>();
            ((IConfigurable)nameEquality).Configure(nameSetting);
            Assert.False(nameEquality.IsValid(operationMethod, arguments));
        }
    }
}
