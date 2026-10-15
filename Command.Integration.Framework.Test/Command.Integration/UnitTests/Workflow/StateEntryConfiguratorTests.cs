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
using Command.Integration.Core.Store;
using Command.Integration.Workflow.DTO;
using Microsoft.Extensions.DependencyInjection;
using TestMockFactory = MvalidationTest.TestSetup.MockFactory;
using MvalidationTest.TestSetup;
using Moq;
using Command.Integration.Workflow.StatelessBridge.Builder.Implementation;
using Command.Integration.Workflow;
using Command.Integration.Core.Configuration;

namespace MvalidationTest.Command.Integration.UnitTests.Workflow
{
    public class StateEntryConfiguratorTestFixture
        : TestFixtureBase
    {
        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddTransient<IStateEntryConfigurator, SBStateEntryConfigurator>();
            services.AddScoped<IMockFactory, TestMockFactory>();
            services.AddScoped(provider =>
            {
                var factory = provider.GetRequiredService<IMockFactory>();
                return factory.MockService<IConfigurationStore>();
            });
            services.AddScoped(provider =>
            {
                var factory = provider.GetRequiredService<IMockFactory>();
                return factory.MockService<IConfigurable>();
            });
            services.AddScoped(provider =>
            {
                var factory = provider.GetRequiredService<IMockFactory>();
                return factory.MockService<IStateEntryConfigurator>();
            });
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
        }
    }
    public class StateEntryConfiguratorTests(
        StateEntryConfiguratorTestFixture fixture)
        : IClassFixture<StateEntryConfiguratorTestFixture>
    {
        private IServiceProvider Provider => fixture.ServiceProvider;

        [Fact]
        public void TestConfigureStateless()
        {
            // test data 
            var permittedTrigger = ServiceBuildingTrigger.CreateCommand;
            ConfigurationItem expectedItem =
                new ConfigurationItem<ServiceBuildingTrigger>(permittedTrigger);
            ConfigurationItem<ServiceBuildingTrigger>? actualItem = default;

            // fixture
            var configuratorStore = Provider.GetRequiredService<IConfigurationStore>();
            Assert.NotNull(configuratorStore);
            var configurator = Provider.GetRequiredService<IStateEntryConfigurator>();
            Assert.NotNull(configurator);

            // setup mock services
            Mock.Get(configuratorStore)
                .Setup(m => m.Store(It.IsAny<ConfigurationItem<ServiceBuildingTrigger>>()))
                .Callback<ConfigurationItem<ServiceBuildingTrigger>>(
                    item => { actualItem = item; });

            // run test
            configurator.Permit(permittedTrigger);

            //varify
            Assert.Equal(expectedItem, actualItem);

        }
    }
}
