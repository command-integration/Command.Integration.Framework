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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.Extensions;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Command.Integration.Validation.ExceptionBuilder;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Framework.Test.Experiment
{
    public class ValidationEnvironmentTestFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public ValidationEnvironmentTestFixture()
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
            Services.AddKeyedTransient<IServiceBridgeTerminal, BuildExceptionTerminal>("ExceptionBuilder");
            Services.AddValidationEnvironment();
            Services.AddSingleton<IValidationTestTarget, ValidationTestTarget>();
        }
    }

    public class ValidationEnvironmentTest :
        IClassFixture<ValidationEnvironmentTestFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
       
        private readonly IServiceScope _testScope;

        private IServiceProvider Provider => _testScope.ServiceProvider;

        public ValidationEnvironmentTest(ValidationEnvironmentTestFixture fixture)
        {
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions()
                {
                    ValidateScopes = true
                });
            _testScope = _rootServiceProvider.CreateScope();
        }
        public void Dispose()
        {
            _testScope.Dispose();
            _rootServiceProvider.Dispose();
        }

        [Fact]
        public void TestValidationConfiguration()
        {
            int[] testData = [12, 0, -5];
            var configuration = Provider.GetRequiredService<IEnvironmentConfiguration>();
            configuration.ConfigureValidation();
            var environment = Provider.GetRequiredService<IEnvironmentContext>();
            var bridgeBuilder = environment.GetModule<IBridgeBuilder>();
            foreach (var maximumSequenceLength in testData)
            {
                if (maximumSequenceLength > 0)
                {
                    bridgeBuilder.SetMaximumSequenceLength(maximumSequenceLength);
                }
                else
                {
                    Assert.Throws<ArgumentException>(
                        () => bridgeBuilder.SetMaximumSequenceLength(maximumSequenceLength)
                    );
                }
            }
        }
    }
}
