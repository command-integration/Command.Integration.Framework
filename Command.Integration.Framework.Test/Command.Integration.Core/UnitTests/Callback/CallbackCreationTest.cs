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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.Extensions;
using Command.Integration.Workflow.Bridge;
using Command.Integration.Workflow.Bridge.EventBase;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using MvalidationTest.Command.Integration.Core.IntegrationTests;
using Stateless;
using System.Linq.Expressions;
using static MvalidationTest.Command.Integration.Core.UnitTests.Callback.CallbackCreationTest;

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
            Services.AddCoreCallbackCoordinationServices();
            Services.AddCoreBridgeServices();
            Services.AddWorkflowServices();
            Services.AddValidationEnvironment();
            Services.AddKeyedTransient<IDomainElement, OnNameChanged>(typeof(OnNameChanged));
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
        public void TestGlobalEventDeployment()
        {
            //test data
            string testData = "New Name";
            TestPublisher publisher = new TestPublisher();
            var subscriber = new TestSubscriber();

            // fixture
            var callbackCoordinator = Provider.GetRequiredService<ICallbackCoordinator>();
            var globalEvent = Provider.GetRequiredKeyedService<IDomainElement>(typeof(OnNameChanged));
            callbackCoordinator.Subscribe<OnNameChanged, Action<string>,TestSubscriber>(
                e=>e.NameChanged, s=>s.NameChangeOccurred, subscriber);
            publisher.SetCallback(((OnNameChanged)globalEvent).NameChanged);

            // run test
            publisher.ChangeName(testData);

            //verify
            Assert.Equal(testData, subscriber.Name);
            
        }

        class TestPublisher
        {
            private Action<string>? NameChanged { get; set; } = null;

            public void SetCallback(Action<string> nameChanged)
            {
                NameChanged = nameChanged;
            }

            public void ChangeName(string newName)
            {
                if(NameChanged != null)
                {
                    NameChanged(newName);
                }
            }
        }

        public class OnNameChanged(ICallbackCoordinatorInternal coordinator)
            : IDomainElement
        {
            public string Name => nameof(OnNameChanged);

            public MethodCallExpression? RoutingMethod => null;

            public MethodCallExpression EventMethod => (
                (Expression<Func<OnNameChanged, Action<string>>>)
                (p=>p.NameChanged)).SelectMethodExpression();

            public void NameChanged(string newName) 
            {
                coordinator.Dispatch(EventMethod, [newName]);
            }
        }

        public class TestSubscriber
        {

            public string Name { get; private set; } = string.Empty;
            public void NameChangeOccurred(string newName)
            {
                Name = newName;
            }
        }
    }
}
