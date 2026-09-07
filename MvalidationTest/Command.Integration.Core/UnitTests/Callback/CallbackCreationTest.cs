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
using Command.Integration.Core.NameService;
using Command.Integration.Workflow.Bridge;
using Command.Integration.Workflow.Bridge.EventBase;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using MvalidationTest.Command.Integration.Core.IntegrationTests;
using Stateless;
using System.Linq.Expressions;

namespace MvalidationTest.Command.Integration.Core.UnitTests.Callback
{
    public class CallbackCreationTestFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public CallbackCreationTestFixture()
        {
            Services.AddCoreDataContextServices();
            Services.AddCoreNameStoreServices();
            Services.AddCoreMappingFactoryServices();
            Services.AddCoreCallbackCoordinationServices();
            Services.AddCoreBridgeServices();
            Services.AddWorkflowServices();
        }
    }

    //----------------------------------------------------------------------------------
    //      DOCUMENTATION
    //----------------------------------------------------------------------------------
    //  Callback coordination is the process of mediating decoupled systems to exchange
    //  event based information. In this setup there are two core communicating systems.
    //  1.  The publishers are systems that have information to share in association
    //      with their lifecycle events
    //  2.  The subscribers are systems that require the publisher's lifecycle events
    //      and associated events to coordinate their operations
    //  The parties may or maynot have other mechanisms to interact witheach other.
    //  However the callback coordination process flows independenty of any other
    //  interaction modalities
    //
    //  The main purpose of the system is to serve as a conceptual bridge between the
    //  interacting systems. The two sides of the bridge (the subscribers and the
    //  publishers) are assumed to be bound with domain specific standards. These
    //  standards usually govern the protocols for interacting parties. (examples of
    //  such are persistence, FSM backed workflows, UI processes and more...).
    //  As part of such protocols usually is defined lifecycle events (both operationsal
    //  service) coordination. Such coordination is often implemented by the
    //  publishers space. Parties in the subscribers space would be able to
    //  synchronize their operations based on these events
    //  
    //  Emphasis should be made to the fact that lifecycle events are domain specific
    //  abstractions, independent of implementations.
    //
    //  A goal for the coordination is to provide a simple and  safe interface for the
    //  subscribers.
    //      - should be able to target a callback at compile time. This is essantial
    //        because callbacks are things one programs to respond to. Any need to
    //        dynamically change behavior should be satisfied configurationally
    //      - callbacks should be named statically as Domain.OnXXX, where XXX
    //        represents a lifecycle event in the domain (Database.OnConnected).
    //        Domain serves as a namespace for avoiding conflict (Network.OnConnected
    //        has the same event). On the otherhand Domain should clearly indicate the
    //        publisher. At the core level subscribers should not be concerned with
    //        what kind of a database is publishing the event.
    //      - callbacks are Action delegates (that is a oneway data channel)
    //      - pay load should be defined as arguments to Action delegate. The
    //      - granularity (Action<int,string,DateTime> or Action<User> is not the
    //        concern of coordination operational level bridge components should
    //        determine this. At the moment of subscription an event has exactly
    //        one Delegate. The payload represents what information is emitted
    //        with the event and it determines the shape of the delegate
    //      - the subscriber side of the bridge is responsible to support the
    //        events. When the callback is invoked, it doesn't mean the actual
    //        publisher has at that time has generated the event. Events could 
    //        under go all sorts of transformation to meet the client's view
    //        point of a lifecycle. (When a client sees a service paused, and
    //        resumed the actual subscriber may have undergone a host of events
    //        like (disconnected, unloaded represented as pause and created, built,
    //        connected represented as resume)
    public class CallbackCreationTest : 
        IClassFixture<CallbackCreationTestFixture>, IDisposable
    {
        private readonly ServiceProvider _testRootProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _testRootProvider.Dispose();
            _testScope.Dispose();
        }

        protected IServiceProvider Provider => _testScope.ServiceProvider;

        public CallbackCreationTest(CallbackCreationTestFixture fixture)
        {
            _testRootProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true
                });
            _testScope = _testRootProvider.CreateScope();
        }

        [Fact]

        //------------------------------------------------------------------------------
        //  Testcase description
        //------------------------------------------------------------------------------
        //  An operational component of a bridge deploys callbacks as part of the bridge
        //  initialization process. To facilitate static binding, a domain is identified
        //  by plain class, with no members. Events are then defined as sealed
        //  subclasses
        //------------------------------------------------------------------------------
        //  Preconditions
        //      - a class representing the domain and all domain events exist
        //      - payload is defined with the events as parameter
        //  Postcondition
        //      _ a port (an object that contains a callback with the same signature as
        //      - as the deployed event is created. Whenever a publisher (either a
        //        publisher or its agent is invoked, the port's event is also invoked 
        public void TestMachinDeployment()
        {
            //test data
            // for now
            var stateMachine = new StateMachine<string, string>(nameof(IOffHook));

            // fixture
            var serviceBridgeContext = Provider.GetRequiredService<IServiceBridgeContext>();
                serviceBridgeContext.SetResource(stateMachine);

            // run test
            var nameService = Provider.GetRequiredService<INameService>();

            var bridgeContext = Provider.GetRequiredService<IServiceBridgeContext>();
            var eventConfigurtaionHandler = Provider.GetRequiredService<IEventConfigurationHandler>();
            var @event = Provider.GetRequiredService<WorkflowDomain.OnTransitioned>();
            eventConfigurtaionHandler.Configure(bridgeContext,@event);
        }

        [Fact]
        public void TestStateDeployment()
        {
            //test data
            // for now
            var stateMachine = new StateMachine<string, string>(nameof(IOffHook));

            // fixture
            var serviceBridgeContext = Provider.GetRequiredService<IServiceBridgeContext>();
            serviceBridgeContext.SetResource(stateMachine);

            // run test
            var nameService = Provider.GetRequiredService<INameService>();
            var stateComposite = Provider.GetRequiredService<WorkflowDomain.StateWNP>();
            var bridgeContext = Provider.GetRequiredService<IServiceBridgeContext>();
            var eventConfigurtaionHandler = Provider.GetRequiredService<IEventConfigurationHandler>();
            
            var stateName = nameService.CreateName(typeof(IOffHook));
            stateComposite
                .Add(stateName, new WorkflowDomain.StateWNP.OnEntry(stateName));
            eventConfigurtaionHandler.Configure(bridgeContext, stateComposite);
        }

        [Fact]
        public void TestTransitionDeployment()
        {
            //test data
            // for now
            var stateMachine = new StateMachine<string, string>(nameof(IOffHook));

            // fixture
            var serviceBridgeContext = Provider.GetRequiredService<IServiceBridgeContext>();
            serviceBridgeContext.SetResource(stateMachine);

            // run test
            var nameService = Provider.GetRequiredService<INameService>();
            var transitionComposite = Provider.GetRequiredService<WorkflowDomain.TransitionWNP>();
            var stateName = nameService.CreateName(typeof(IOffHook));
            Expression<Func<IOffHook, Func<string, IRinging>>> lambda = (
                (IOffHook state) => state.CallDialed);
            var transitionName = nameService.CreateName(lambda.SelectMethodExpression());
            var bridgeContext = Provider.GetRequiredService<IServiceBridgeContext>();
            var eventConfigurtaionHandler = Provider.GetRequiredService<IEventConfigurationHandler>();
            Func<TransitionComponent<Action>>[] transitionFactory =
                [()=>new WorkflowDomain.EntryFromWNP.OnEntryFrom(stateName, transitionName)];
            transitionComposite
                .Add(transitionFactory);
            eventConfigurtaionHandler.Configure(bridgeContext, transitionComposite);
        }

    }
}
