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

using Command.Integration.Command;
using IntegrationCommand = Command.Integration.Command;
using CommandState;
using CommandState.Implementation;
using MvalidationTest.Command.Integration.TestResources;
using TestCase.Unit;
using TestCase.Unit.Implementation;
using Command.Integration.Ends;

namespace MvalidationTest.Command.Integration.UnitTests
{
    public class SignalFunctionTests
    {
        [Fact]
        public void TestCompute()
        {
            // test data 
            float testData = 3.14F;

            // build test case
            var stateMachine = new StateMachine(typeof(IResourceProvider<IFunction<float>>));
            var context = new Context(stateMachine);
            var runner = UnitTestContext<IFunction<float>>.Create(context)
                .AddExtension((f, b) => new FunctionExtension<float>(f, b, testData))

                .AddPort<IntegrationCommand.ICommand>(SignalCreatePortProvider.SIGNATURE)
                .AddPort<IDataConsumer<float>>(DataConsumerGetPortProvider<float>.SIGNATURE)

                .AddStateVariable(SignalFunctionComputeStateVariable<float>.SIGNATURE)
                
                .AddExpectation(SignalFunctionComputeStateVariable<float>.SIGNATURE)

                .AddFuncCommand<float>(
                    SignalFunctionComputeUnitTestCommand<float>.SIGNATURE)
                .CreateUnitCommand((f, b, pm, cmds) =>
                    new ObservableUnitTestCommand<IFunction<float>>(f, b, pm, cmds))
                .Build(SignalFunctionFactoryMethod<float>.SIGNATURE);

            var (expected, actual) = runner.Run();

            Assert.Equivalent(expected.ActivePorts, actual.ActivePorts);
            Assert.Equal(expected.Data, actual.Data);
        }
    }
}
