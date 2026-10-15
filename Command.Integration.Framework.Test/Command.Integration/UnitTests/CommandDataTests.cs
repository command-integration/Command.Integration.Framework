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

using CommandState;
using CommandState.Implementation;
using MvalidationTest.Command.Integration.TestResources;
using TestCase.Unit;
using TestCase.Unit.Implementation;

namespace MvalidationTest.Command.Integration.UnitTests
{
    public class CommandDataTests
    {
        [Fact(Skip = "Pending refactoring of Command.Integration module")]
        public void TestCreatedEventSubscription()
        {
            //// test data 
            //var testData = new CommandDataEventArgs<int>(5, new Guid().ToString(),"Name");

            //// build test case
            //var stateMachine = new StateMachine(typeof(IResourceProvider<ICommandData<int>>));
            //var context = new Context(stateMachine);
            //var runner = UnitTestContext<ICommandData<int>>.Create(context)
            //    .AddExtension((f, b) => new CommandDataExtension<int>(f, b, testData))
                
            //    .AddPort<EventHandler<CommandDataEventArgs<int>>>(
            //        CommandDataEventHandlerPortProvider<int>.SIGNATURE)

            //    .AddExpectation(CommandDataEventHandlerPortProvider<int>.SIGNATURE)

            //    .AddActionCommand<EventHandler<CommandDataEventArgs<int>>>(
            //        CommandDataSubscribeCreatedEventUnitTestCommand<int>.SIGNATURE)
            //    .AddActionCommand<int>(CommandDataCreateUnitTestCommand<int>.SIGNATURE)

            //    .CreateUnitCommand((f, b, pm, cmds) =>
            //        new ObservableUnitTestCommand<ICommandData<int>>(f, b, pm, cmds))
            //    .Build(CommandDataFactoryMethod<int>.SIGNATURE);

            //var (expected, actual) = runner.Run();

            //Assert.Equivalent(expected.ActivePorts, actual.ActivePorts);
            //Assert.Equivalent(expected.Data, actual.Data);
        }

        [Fact(Skip = "Pending refactoring of TestCase module")]
        public void TestConsumeSuccessfull()
        {
            //// test data 
            //var testData = new CommandDataEventArgs<string> ("Data", new Guid().ToString(), "Name");

            //// build test case
            //var stateMachine = new StateMachine(typeof(IResourceProvider<ICommandData<string>>));
            //var context = new Context(stateMachine);
            //var runner = UnitTestContext<ICommandData<string>>.Create(context)
            //    .AddExtension((f, b) => new CommandDataExtension<string>(f, b, testData))

            //    .AddStateVariable(CommandDataConsumeStateVariable<string>.SIGNATURE)
            //    .AddExpectation(CommandDataConsumeStateVariable<string>.SIGNATURE)

            //    .AddActionCommand<string>(CommandDataCreateUnitTestCommand<string>.SIGNATURE)
            //    .AddFuncCommand<string>(CommandDataConsumeUnitTestCommand<string>.SIGNATURE)

            //    .CreateUnitCommand((f, b, pm, cmds) =>
            //        new ObservableUnitTestCommand<ICommandData<string>>(f, b, pm, cmds))
            //    .Build(CommandDataFactoryMethod<string>.SIGNATURE);

            //var (expected, actual) = runner.Run();

            //Assert.Equivalent(expected.ActivePorts, actual.ActivePorts);
            //Assert.Equivalent(expected.Data, actual.Data);
        }


        [Fact(Skip = "Pending refactoring of TestCase module")]
        public void TestConsumeFailure()
        {
            //// test data 
            //var testData = new CommandDataEventArgs<DateTime>(DateTime.Now, new Guid().ToString(), "Name");

            //// build test case
            //var stateMachine = new StateMachine(typeof(IResourceProvider<ICommandData<DateTime>>));
            //var context = new Context(stateMachine);
            //var runner = UnitTestContext<ICommandData<DateTime>>.Create(context)
            //    .AddExtension((f, b) => new CommandDataExtension<DateTime>(f, b, testData))

            //    .AddStateVariable(CommandDataConsumeStateVariable<DateTime>.SIGNATURE)
            //    .AddExpectation(CommandDataConsumeStateVariable<DateTime>.SIGNATURE)

            //    .AddActionCommand<DateTime>(CommandDataCreateUnitTestCommand<DateTime>.SIGNATURE)
            //    .AddFuncCommand<DateTime>(CommandDataConsumeUnitTestCommand<DateTime>.SIGNATURE)
            //    .AddFuncCommand<DateTime>(CommandDataConsumeUnitTestCommand<DateTime>.SIGNATURE)

            //    .CreateUnitCommand((f, b, pm, cmds) =>
            //        new ObservableUnitTestCommand<ICommandData<DateTime>>(f, b, pm, cmds))
            //    .Build(CommandDataFactoryMethod<DateTime>.SIGNATURE);

            //Assert.Throws<InvalidOperationException>(() => runner.Run());
        }
    }
}
