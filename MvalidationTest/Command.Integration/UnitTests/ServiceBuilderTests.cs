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

using Command.Integration.Ends;
using Command.Integration.Service;
using CommandState;
using CommandState.Implementation;
using MvalidationTest.Command.Integration.TestResources;
using System.Linq.Expressions;
using TestCase.Unit;
using TestCase.Unit.Implementation;
using IntegrationCommand = Command.Integration.Command;

namespace MvalidationTest.Command.Integration.UnitTests
{
    public interface IDummyService
    {
        int Id { get; set; }
    }
    public class ServiceBuilderTests
    {
        [Fact]
        public void TestBuild()
        {
            //// test data
            //Expression<Func<IDummyService, int>> propertySelecter = dummy => dummy.Id;
            //// build test case
            //var stateMachine = new StateMachine(typeof(IResourceProvider<IServiceBuilder<IDummyService>>));
            //var context = new Context(stateMachine);
            //var runner = UnitTestContext<IServiceBuilder<IDummyService>>.Create(context)
            //    .AddExtension((f, b) => new ServiceBuilderCommonExtension<IDummyService>(f, b))
            //    .AddExtension((f,b) => new ServiceBuilderPropertySetterExtension<IDummyService,int>(
            //        f,b, propertySelecter))

            //    .AddPort<IServiceFactory<IDummyService>>(ServiceConfiguratorPropertySetterPortProvider<IDummyService,int>.SIGNATURE)
            //    .AddPort<IServiceConfigurator<IDummyService>>(ServiceFactoryCreatePortProvider<IDummyService>.SIGNATURE)

            //    .AddStateVariable(ServiceBuilderServiceStateVariable<IDummyService>.SIGNATURE)
            //    .AddStateVariable(ServiceBuilderServiceBuilderStateVariable<IDummyService>.SIGNATURE)
                
            //    .AddExpectation(ServiceBuilderServiceStateVariable<IDummyService>.SIGNATURE)
            //    .AddExpectation(ServiceConfiguratorPropertySetterPortProvider<IDummyService,int>.SIGNATURE)
            //    .AddExpectation(ServiceBuilderServiceBuilderStateVariable<IDummyService>.SIGNATURE)

            //    .AddFuncCommand<
            //        ServiceBuilderPropertySetterData<IDummyService,int>,
            //        IServiceBuilder<IDummyService>>(
            //        ServiceBuilderAddPropertySetterUnitTestCommand<IDummyService,int>.SIGNATURE)
            //    .AddFuncCommand<IDummyService>(
            //        ServiceBuilderBuildUnitTestCommand<IDummyService>.SIGNATURE)

            //    .CreateUnitCommand((f, b, pm, cmds) =>
            //        new ObservableUnitTestCommand<IServiceBuilder<IDummyService>>(f, b, pm, cmds))
            //    .Build(ServiceBuilderFactoryMethod<IDummyService>.SIGNATURE);

            //var (expected, actual) = runner.Run();

            //Assert.Equivalent(expected.ActivePorts, actual.ActivePorts);
            //Assert.Equal(expected.Data, actual.Data);
        }
    }
}
