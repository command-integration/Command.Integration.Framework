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

using Microsoft.Extensions.DependencyInjection;
using MValidation.Repositories;

namespace MvalidationTest.EnvironmentTests
{
    [Collection("Launch-Settings-Fixture")]
    public class RepositoryImplementationsTest
    {
        LaunchSettingsFixture _launchSettingsFixture;
        ServiceProviderClassFixture _serviceProviderClassFixture;
        public RepositoryImplementationsTest(
            LaunchSettingsFixture launchSettingsFixture,
            ServiceProviderClassFixture serviceProviderClassFixture)
        {
            _launchSettingsFixture = launchSettingsFixture;
            _serviceProviderClassFixture = serviceProviderClassFixture;
        }

        IServiceProvider Provider { get=>_serviceProviderClassFixture.ServiceProvider; }
        [Fact]
        public void ValidationRuleRepositoryIsProvided()
        {
            var ruleRepository = Provider.GetRequiredService<IValidationRuleRepository>();
            Assert.True(ruleRepository != null,
                $"{nameof(IValidationRuleRepository)} implementation is not provided");
        }

        [Fact]
        public void SubjectRepositoryIsProvided()
        {
            var subjectRepository = Provider.GetRequiredService<ISubjectRepository>();
            Assert.True(subjectRepository != null,
                $"{nameof(ISubjectRepository)} implementation is not provided");
        }
        [Fact]
        public void ComplianceRepositoryIsProvided()
        {
            var complianceRepository = Provider.GetRequiredService<ISubjectRepository>();
            Assert.True(complianceRepository != null,
                $"{nameof(IComplianceRepository)} implementation is not provided");
        }
    }
}
