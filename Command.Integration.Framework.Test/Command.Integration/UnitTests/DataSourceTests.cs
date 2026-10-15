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


using Command.Integration.Data;
using Command.Integration.Ends;
using CommandState;
using CommandState.Implementation;
using MvalidationTest.Command.Integration.TestResources;
using MvalidationTest.TestCaseTests.TestResources;
using TestCase.Core;
using TestCase.Integration;
using TestCase.Unit;
using TestCase.Unit.Implementation;

namespace MvalidationTest.Command.Integration.UnitTests
{
    public class DataSourceTests
    {
        [Fact]
        public void TestGenerate()
        {
            // test data 
            var address = new Address() { Street ="Street", City="City", Country = "Country"};
            var sourceName = "Name";

            // build test case
            var stateMachine = new StateMachine(typeof(IResourceProvider<IDataSource<Address>>));
            var context = new Context(stateMachine);
            var runner = UnitTestContext<IDataSource<Address>>.Create(context)
                .AddExtension((f, b) => new DataSourceExtension<Address>(f, b, address,sourceName))

                .AddPort<ICommandData<Address>>(CommandDataCreatePortProvider<Address>.SIGNATURE)

                .AddExpectation(CommandDataCreatePortProvider<Address>.SIGNATURE)

                .AddActionCommand<Address>(
                    DataSourceGenerateUnitTestCommand<Address>.SIGNATURE)
                .CreateUnitCommand((f, b, pm, cmds) =>
                    new ObservableUnitTestCommand<IDataSource<Address>>(f, b, pm, cmds))
                .Build(DataSourceFactoryMethod<Address>.SIGNATURE);

            var (expected, actual) = runner.Run();

            Assert.Equivalent(expected.ActivePorts, actual.ActivePorts);
            Assert.Equal(expected.Data, actual.Data);
        }
    }
}
