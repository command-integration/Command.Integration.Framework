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

using Xunit;
using MValidationEnv;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
namespace MvalidationTest.EnvironmentTests
{
    [Collection("Launch-Settings-Fixture")]
    public class ConfigurationServiceTest : IClassFixture<ServiceProviderClassFixture>
    {
        LaunchSettingsFixture _launchSettingsFixture;
        ServiceProviderClassFixture _serviceProviderClassFixture;
        public ConfigurationServiceTest(
            LaunchSettingsFixture launchSettingsFixture,
            ServiceProviderClassFixture serviceProviderClassFixture)
        {
            _launchSettingsFixture = launchSettingsFixture;
            _serviceProviderClassFixture = serviceProviderClassFixture;
        }

        IServiceProvider Provider { get => _serviceProviderClassFixture.ServiceProvider; }
        [Fact]
        public void ProvidesConnectionString()
        {
            var configurationService = Provider.GetRequiredService<IConfiguration>();
            Assert.NotNull(configurationService);
            var connectionString = configurationService.GetConnectionString("Validation");
            Assert.NotNull(connectionString);
            Assert.NotEmpty(connectionString);
        }
        [Fact]
        public void ProvidesValidationEnvironment()
        {
            var configurationService = Provider.GetRequiredService<IConfiguration>();
            Assert.NotNull(configurationService);
            var environment = configurationService["DOTNET_ENVIRONMENT"];
            Assert.NotNull(environment);
            Assert.NotEmpty(environment);
        }
    }
}
