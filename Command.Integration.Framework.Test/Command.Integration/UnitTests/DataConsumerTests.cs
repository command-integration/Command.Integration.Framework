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
using Command.Integration.Data;
using Command.Integration.Ends;
using CommandState;
using CommandState.Implementation;
using MvalidationTest.Command.Integration.TestResources;
using TestCase.Unit;
using TestCase.Unit.Implementation;

namespace MvalidationTest.Command.Integration.UnitTests
{
    public class DataConsumerTests
    {
        [Fact]
        public void TestGenerate()
        {
            // test data 
            var profile = new SampleProfile()
            {
                Name = "Name",
                DateOfBirth = DateTime.Today.AddYears(25),
                Street = "Street",
                City = "City",
                Country = "Country"
            };
            var consumerName = "Name";
            // build test case
            var stateMachine = new StateMachine(typeof(IResourceProvider<IDataConsumer<SampleProfile>>));
            var context = new Context(stateMachine);
            var runner = UnitTestContext<IDataConsumer<SampleProfile>>.Create(context)
                .AddExtension((f, b) => new DataConsumerExtension<SampleProfile>(f, b, profile,consumerName))

                .AddPort<ICommandData<SampleProfile>>(CommandDataConsumePortProvider<SampleProfile>.SIGNATURE)

                .AddStateVariable(DataConsumerGetStateVariable<SampleProfile>.SIGNATURE)
                .AddExpectation(DataConsumerGetStateVariable<SampleProfile>.SIGNATURE)

                .AddFuncCommand<SampleProfile>(
                    DataConsumerGetUnitTestCommand<SampleProfile>.SIGNATURE)
                .CreateUnitCommand((f, b, pm, cmds) =>
                    new ObservableUnitTestCommand<IDataConsumer<SampleProfile>>(f, b, pm, cmds))
                .Build(DataConsumerFactoryMethod<SampleProfile>.SIGNATURE);

            // run test
            var (expected, actual) = runner.Run();

            // verify
            Assert.Equivalent(expected.ActivePorts, actual.ActivePorts);
            Assert.Equal(expected.Data, actual.Data);
        }
    }
}
