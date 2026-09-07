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


using Command.Integration.Core.Extensions;
using Command.Integration.Core.Mapper.DataMapping;
using Microsoft.Extensions.DependencyInjection;
using MvalidationTest.TestSetup;

namespace MvalidationTest.Command.Integration.Core.UnitTests.Mapping
{
    public class IMappingTestFixture
        : TestFixtureBase
    {
        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddCoreMappingService();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
        }
    }

    record TestRecord(int Id, string Name, string Email);
    record TargetRecord(string email, string Name);
    record DifferentTargetRecord(string PersonalEmail, string SirName, int EmployeeId);
    public class DataMappingTests : IClassFixture<IMappingTestFixture>
    {
        private readonly IServiceProvider Provider;
        public DataMappingTests(IMappingTestFixture testFixture) 
        {
            Provider = testFixture.ServiceProvider;
        }

        [Fact]
        public void MapToTheSameType()
        {
            //test data
            object source = new TestRecord(1, "Name", "email@domain.com");

            var mapper = Provider.GetRequiredService<IMappingManager>();
            var target = mapper.Map(source, typeof(TestRecord));

            Assert.Equal(source, target);
        }

        [Fact]
        public void MapToAnotherType()
        {
            //test data 
            object source = new TestRecord(1, "Name", "email@domain.com");
            TargetRecord expected = new TargetRecord("email@domain.com", "Name");

            var mapper = Provider.GetRequiredService<IMappingManager>();
            var actual = mapper.Map(source, typeof(TargetRecord));

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void MapWithPropertyMapping()
        {
            //test data 
            object source = new TestRecord(1, "Name", "email@domain.com");
            DifferentTargetRecord expected = new (
                "email@domain.com", "Name", 1);

            var targetSelector = Provider.GetRequiredService<IPropertyMap>();
            targetSelector.Match<DifferentTargetRecord,TestRecord, string>(
                t => t.PersonalEmail, s => s.Email)
                .Match<DifferentTargetRecord,TestRecord, string>(
                     t => t.SirName, s => s.Name)
                .Match<DifferentTargetRecord, TestRecord, int>(
                    t => t.EmployeeId, s => s.Id);
            var mapper = Provider.GetRequiredService<IMappingManager>();
            var actual = mapper.Map<TestRecord,DifferentTargetRecord>((TestRecord)source);

            Assert.Equal(expected, actual);
        }
    }
}
