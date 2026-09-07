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



using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using MvalidationTest.TestSetup;
using BridgeMockFactory = MvalidationTest.TestSetup.MockFactory;

namespace MvalidationTest.Command.Integration.Core.UnitTests.Bridge
{
    public class BridgeBuilderTestFixture
        : TestFixtureBase
    {
        public override void Dispose()
        {
            
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddIntegrationCoreServices();

            //we need MockFactory to inject mock services
            services.AddScoped<IMockFactory, BridgeMockFactory>();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
            services.Replace(ServiceDescriptor.Scoped( _ => new Mock<IBridgeTriggerBuilder>().Object));
            services.Replace(ServiceDescriptor.Scoped( _ => new Mock<IBridgeStateBuilder<IPublicist>>().Object));
            services.Replace(ServiceDescriptor.Scoped( _ => new Mock<IBridgeStateBuilder<IEditor>>().Object));
            services.Replace(ServiceDescriptor.Scoped( _ => new Mock<IBridgeBuilderContext>().Object));
            services.Replace(ServiceDescriptor.Scoped( _ => new Mock<IServiceBridge>().Object));
        }
    }

    public interface IPublicist
        : IState
    {
        IEditor CreateArticle();
    }

    public interface IEditor
        : IState
    
    {
        bool Accept();
        IPublicist Revise();
        bool Reject();
    }

    //---------------------------------------------------------------------
    // DESCRIPTOR
    //---------------------------------------------------------------------
    //  BridgeBuilder serves as a facade to the client side component to an FSMBridge
    //  The sample is to demonstrate the bridge frame work with a usecase for
    //  a workflow engine like the stateless.
    //  It is responsible to controle the process of capturing configuration data
    //  initialize a bridge object.
    //  It demonsrate the use of interfaces and their methods for defining states and
    //  transitions of an FSM. For the demonstration purpose the fake bridge object
    //  would be set a descriptor of the initialization data, which can be easily
    //  transformed to an actual configuration data
    //------------------------------------------------------------------------------
    public class BridgeBuilderTest(BridgeBuilderTestFixture fixture) : IClassFixture<BridgeBuilderTestFixture>
    {
        IServiceProvider Provider => fixture.ServiceProvider;

        //------------------------------------------------------------------------
        // TESTCASE
        //------------------------------------------------------------------------
        // preconditions
        //      - two interfaces for (IPublicist,IEditor) the start state is IPublicist
        //        and IEditor. IPublicist has two methods (CreateArticle, UpdateArticle)
        //        with empty argument list and both return the second interface. IEditor
        //        has three methods: bool Accept(), IPublicist Revise() and bool Regect().
        //      - The test data is the type of the start interface
        // postconditions
        //      - the IBridgeBuilder's Sequence property should return
        //        List[
        //          State: IPublicist, Transitions:[CreateArticle, UpdateArticle],
        //          State: IEditor, Transitions[Accept, Revise, Reject],
        //          State: Bool, Transitions[]]                
        //------------------------------------------------------------------------------
        // test case steps
        //------------------------------------------------------------------------------
        // 1. acquire IBridgeBuilder service
        // 2. call the CreateInputStates method 
        // 3. call Build() to acquire an IBridge service
        // 4. obtain the result by calling the Sequence property of IWorkflowBridge
        // 5. verify the result is equal to expected sequence


        [Fact(Skip = "Pending the completion of the TestCase system")]
        public void TestAutoDiscoveryBridgeBuilder()
        {
            // test data

            //var startState = typeof(IPublicist);
            //List<(string, List<(string, string)>)> expected = [
            //    (typeof(IPublicist).FullName!, [("CreateArticle", typeof(IEditor).FullName!)]),
            //    (typeof(IEditor).FullName!, [
            //        ("Accept",typeof(bool).FullName!),
            //        ("Revise",typeof(IPublicist).FullName!),
            //        ("Reject",typeof(bool).FullName!)]),
            //    (typeof(bool).FullName!,[])
            //];

            //// setting up the test fixture
            //// setting up mocks
            //WorkflowConfigurationData? result = null;
            //Action<IEnumerable<ConfigurationSetting>> setter = settings =>
            //{
            //    result = (WorkflowConfigurationData)settings.First().Value!;
            //};

            //var bridgeState = Provider.GetRequiredService<IBridgeState>();
            
            //var mockContext = Mock.Get(Provider.GetRequiredService<IBridgeBuilderContext>()
            //    ).Setup(m => m.GetStateAttribute<ResultList>(It.IsAny<Type>(),
            //        It.IsAny<StateConfigurationAttribute>()))
            //    .Returns(getter);

            //var mockPBuilder = Mock.Get(Provider.GetRequiredService<IBridgeStateBuilder<IPublicist>>());
            //mockPBuilder
            //    .SetupGet(m => m.PermitDelegate)
            //    .Returns(s => { });
            //mockPBuilder
            //    .SetupGet(m => m.BuildDelegate)
            //    .Returns(() => bridgeState);

            //var mockeBuilder = Mock.Get(Provider.GetRequiredService<IBridgeStateBuilder<IEditor>>());
            //mockeBuilder
            //    .SetupGet(m => m.PermitDelegate)
            //    .Returns(s => { });
            //mockeBuilder
            //    .SetupGet(m => m.BuildDelegate)
            //    .Returns(() => bridgeState);

            //Mock.Get(Provider.GetRequiredService<IBridgeStateBuilder>())
            //    .SetupGet(m=>m.BuildDelegate)
            //    .Returns(() => bridgeState);
                
            //var mockBridge = Mock.Get(Provider.GetRequiredService<IBridge>())
            //    .Setup(m=>m.Configure(It.IsAny<IEnumerable<ConfigurationSetting>>()))
            //    .Callback(setter);

            //// 1. acquire IBridgeBuilder service
            //var builder = Provider.GetRequiredService<IBridgeBuilder>();

            //// 2. call CreateInputStates
            //builder.CreateWithStartState(startState);

            //// 3. call Build
            //var bridge = builder.Build();

            //// 4. obtain result
            //// done by intercepting the Configure call to the bridge
            //expected.Zip(result).ToList().ForEach(
            //    z => {
            //        Assert.Equal(z.First.Item1, z.Second.Item1);
            //        Assert.Equal(z.First.Item2, z.Second.Item2);
            //    });
        }

    }
}
