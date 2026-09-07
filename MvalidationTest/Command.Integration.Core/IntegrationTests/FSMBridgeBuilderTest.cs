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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Command.Integration.Workflow.Extensions;
using Moq;
using System.Linq.Expressions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Bridge;

namespace MvalidationTest.Command.Integration.Core.IntegrationTests
{
    public class FSMBridgeBuilderTestFixture
    : IDisposable
    {
        public void Dispose()
        {

        }

        public IServiceCollection Services { get; } = new ServiceCollection();
        public FSMBridgeBuilderTestFixture()
        {
            Services.AddCoreNameStoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreBridgeServices();
            Services.AddWorkflowServices();
            Services.AddIntegrationCoreServices();
            Services.Replace(ServiceDescriptor.Scoped(typeof(ClientBridge), sp =>
                {
                    var context = sp.GetRequiredService<IClientBridgeContext>();
                    return new Mock<ClientBridge>(context).Object;
                }));
            Services.Replace(ServiceDescriptor.Scoped(typeof(ServiceBridge), sp =>
                {
                    var context = sp.GetRequiredService<IServiceBridgeContext>();
                    return new Mock<ServiceBridge>(context).Object;
                }));
        }
    }

    public interface ISwitchOn 
        : IState
    {
        ISwitchOff On();
    }

    public interface ISwitchOff
        : IState
    {
        ISwitchOn Off();
    }
    public interface ICardReader
    {
        string ReadIncorrectPin();
        IBankBranch Withdraw();
        string InsufficientFund();
        IRecieptPrinter Print();
    }

    public interface IBankBranch
    {
        IDispensor Authorize();
        ICardReader Decline();
    }

    public interface IDispensor
    {
        bool Dispense();
    }

    public interface IRecieptPrinter
    {
        void Print();
    }

    //---------------------------------------------------------------------
    // DESCRIPTOR
    //---------------------------------------------------------------------
    //  BridgeBuilder objects are responsible to initialize a bridge object
    //  the main focus of bridge building is creating the workflow for the
    //  bridge to interface the client with the target tool.
    //
    //  It is assumed that the client provides its expectation of a tool that
    //  provides required services
    //  The client provides the set of interfaces to serve as the system for
    //  the input context free language. In the basic scenario the client is
    //  required to speciry the starting interface. The builder automatically
    //  discovers the remaining non-terminal and terminal states in accordance
    //  with the following convension.
    //  1.  All methods that return an interface is considered as a transition
    //      non-terminal state in the input language.
    //  2.  All methods that return concrete types (not interface) is considered
    //      as a transition to a terminal state.
    //  A conventional scenario of builing a bridge is conducted in accordance
    //  the following scenario:
    //  1.  The user is required to provide an interface as a start state
    //  2.  All interfaces navigable from the start interface are considered
    //      as states of the input language system
    //  3.  A method that returns an interface is considered as a transition to
    //      the state returned by the method
    //      The arguments of a method is the payload associated with that transition
    //  3.1 The client provides the payload data type, then the system expects
    //      a Func<TData> delegate for onExit attribute of the transition
    //  3.1 The client provides an Action<> delegate then the system produces
    //      a dynamic data type and defines a slot in the FSM context. Client
    //      components could use the delegate, the slot and a mapping to inject
    //      data to be used when bridge operation is conducted
    //  3.2 The client provides no delegate for the onExit attribute then the slot
    //      will be injected with the data intercepted when the call is made
    //  4.  A method that returns concrete data transitions to the terminal state
    //      defined by the data type
    //------------------------------------------------------------------------------
    // Refactoring history
    // (1)  Starting point, IBridgeBuilder as a unit
    // (2)  Breaking up the building process in to three separate steps, each step is managed
    //      by its handler. Removing the BridgeBuilder's dependence with the external
    //      interfaces. The step handlers incapsulate the external interfaces, and are
    //      replacable. Since only the client knows which interfaces are being used
    //      for states, we are requiring to provide them as generic arguments, by injecting
    //      the handlers into the DI system
    // (3)  Conceptual clarity has been established that the Interface,Method input system
    //      Encapsulate several traditional mechanisms into a single bundle
    //      - the method-call-express associated with methods of an interface (a state) is
    //        a trigger because it's execution would trigger a transition
    //      - it also represents a specification of a concrete transition because the (type of)
    //      - instance on which it is executed the diparture state, the underlying method
    //        is the trigger, and its return type is the destination state
    //      - the notion of dynamic transition desolves because triggering a transition immediately
    //        resolves destination. On the otherhand, triggers should be configured as part
    //        building the workflow
    //      Accordingly the bridge-builder and the bridge struction changes to:
    //      - IBridgeBuilder and IBridge are facades of their respective subsystems
    //      - IBridgeBuilderContext and IBridgeStateContext are their respective subsystem's
    //        data exchange and dependency handlers  
    //      - the remaining components are completely stateless, 
    //----------------------------------------------------------------------------------

    public class FSMBridgeBuilderTest
        : IClassFixture<FSMBridgeBuilderTestFixture>, IDisposable
    {
        public void Dispose()
        {
            _rootServiceProvider!.Dispose();
            _testScope.Dispose();
        }
        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;

        private IServiceProvider Provider => _testScope.ServiceProvider;

        public FSMBridgeBuilderTest(FSMBridgeBuilderTestFixture fixture)
        {
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true
                });
            _testScope = _rootServiceProvider.CreateScope();
        }
        //------------------------------------------------------------------------------
        // TESTCASE
        //      varifying BridgeBuilder producess the correct client-bridge building
        //      metadata
        //------------------------------------------------------------------------------
        // preconditions
        //      - 2 interfaces for (ISwitchOn,ISwitchOff)
        //        the start state is ISwitchOn with ISwitchOff On() method,
        //      - ISwithcOff has Off() method
        //      - a mock INameService is provided to handle name conversion
        //      - a mock IServiceBridge is provided to intercept and harness
        //        configuration data
        //      - Builder is provided with the ISwitchOn:IState start state, and
        //        ISwitchOff:IState th only other non-terminal state 
        //      - An OnTransitioned callback is provided 
        //        ISwitchOff:IState th only other non-terminal state 
        // postconditions
        //      - The harnessed configuration data matches the one provided in
        //        the expected test data
        //------------------------------------------------------------------------------
        // test case steps
        //------------------------------------------------------------------------------
        // 1. acquire IBridgeBuilder service
        // 2. call the Create<ISwitchOn>()  method 
        // 3. call the OnTransitioned method
        // 4. acquire IServiceBridgeBuilder service
        // 5. call the BuildBridge method of serviceBridgeBuilder service
        // 6. verify the equality of expected and actual transition 

        [Fact]
        public void TestOnOffServiceBuilder()
        {
            //test data
            // transition from ISwitchOn state to ISWitchOff
            var triggerOnToOff = ((Expression<Func<ISwitchOn, Func<ISwitchOff>>>)
                (s => s.On)).SelectMethodExpression();

            // transitions from ISwitchOff state to ISWitchOn
            var triggerOffToOn = ((Expression<Func<ISwitchOff, Func<ISwitchOn>>>)
                (s => s.Off)).SelectMethodExpression();

            var triggerOnToVoid = ((Expression<Func<ISwitchOn, Action>>)
                (s => s.End)).SelectMethodExpression();

            // transition to terminal
            var triggerOffToVoid = ((Expression<Func<ISwitchOff, Action>>)
                (s => s.End)).SelectMethodExpression();

            Action<MethodCallExpression> onTransitioned = t => { };
            var switchOnTriggers = new TriggerConfigurationData(triggerOnToOff);
            var switchOffTriggers = new TriggerConfigurationData(triggerOffToOn);
            var switchOnEndTriggers = new TriggerConfigurationData(triggerOnToVoid);
            var switchOffEndTriggers = new TriggerConfigurationData(triggerOffToVoid);

            var expected = new WorkflowConfigurationData(
                typeof(ISwitchOn), [typeof(ISwitchOn), typeof(ISwitchOff)],
                [triggerOnToVoid.Method.ReturnType],
                [triggerOnToOff, triggerOffToOn, triggerOnToVoid, triggerOffToVoid],
                [
                    new StateConfigurationData(typeof(ISwitchOn),[triggerOnToOff],[],[]),
                    new StateConfigurationData(typeof(ISwitchOff),[triggerOnToOff],[],[])
                ], 
                [switchOnTriggers,switchOffTriggers, switchOnEndTriggers, switchOffEndTriggers], true);

            // setting up the mock service bridge to intercept the configure call
            WorkflowConfigurationData? actual = null;
            Mock.Get(Provider.GetRequiredService<ServiceBridge>())
                .Setup(m => m.Configure(It.IsAny<ConfigurationSetting>()))
                .Callback<ConfigurationSetting>(setting =>
                {
                    actual = (WorkflowConfigurationData)setting;
                });

            // 1. acquire IBridgeBuilder
            var builder = Provider.GetRequiredService<IBridgeBuilder>();

            // 2. call CreateInputStates
            builder.Create<ISwitchOn>(DiscoveryOption.Complete);

            // 3. call OnTransitioned method
            builder.OnTransitioned();

            // 4. get the mock service bridge
            var serviceBridge = Provider.GetRequiredService<ServiceBridge>();

            // 5. run it throgh the configurator
            var configurator = Provider.GetRequiredService<IConfigurator<ServiceBridge>>();
            configurator.Configure(serviceBridge);

            // 6. varify the received data was the expected one
            Assert.NotNull(actual);
            Assert.Equal(expected.StartState, actual.StartState);
            Assert.Equivalent(expected.NonTerminalStates, actual.NonTerminalStates);
            Assert.Equal(expected.TerminalStates, actual.TerminalStates);
            var expectedTransitions = expected.Triggers
                .Select(t => $"{t.Method.Name}_{t.Object!.Type.Name}");
            var actualTransitions = actual.Triggers
                .Select(t => $"{t.Method.Name}_{t.Object!.Type.Name}");
            Assert.Equivalent(expectedTransitions, actualTransitions);
            var expectedTriggerConfigurations = expected.TriggerConfigurations
                .Select(t=>$"{t.Trigger.Method.Name}:{t.Trigger.Object!.Type.Name}:" +
                $"{t.OnTransition}:{t.OnTransitionWP}:{t.Guard}:{t.GuardWP}");
            var actualTriggerConfigurations = actual.TriggerConfigurations
                .Select(t => $"{t.Trigger.Method.Name}:{t.Trigger.Object!.Type.Name}:" +
                $"{t.OnTransition}:{t.OnTransitionWP}:{t.Guard}:{t.GuardWP}");
            Assert.Equivalent(expectedTriggerConfigurations, actualTriggerConfigurations);
            Assert.Equal(expected.OnTransitioned, actual.OnTransitioned);
            Assert.Equal(expected.OnTransitionCompleted, actual.OnTransitionCompleted);
        }
        //------------------------------------------------------------------------------
        // TESTCASE
        //      varifying BridgeBuilder producess the correct client-bridge building
        //      metadata
        //------------------------------------------------------------------------------
        // preconditions
        //      - 2 interfaces for (ISwitchOn,ISwitchOff)
        //        the start state is ISwitchOn with ISwitchOff On() method,
        //      - ISwithcOff has Off() method
        //      - a mock INameService is provided to handle name conversion
        //      - a mock IClientService is provided to intercept and harness
        //        configuration data
        //      - Builder is provided with the ISwitchOn:IState start state, and
        //        ISwitchOff:IState th only other non-terminal state 
        // postconditions
        //      - The harnessed configuration data matches the one provided in
        //        the expected test data
        //------------------------------------------------------------------------------
        // test case steps
        //------------------------------------------------------------------------------
        // 1. acquire IBridgeBuilder service
        // 2. call the Create<ISwitchOn>()  method 
        // 3. call the BuildClient method
        // 3. verify the equality of expected and actual transition 


        [Fact]
        public void TestOnOffClientBuilder()
        {
            //test data
            // transition from ISwitchOn state to ISWitchOff
            var triggerOnToOff = ((Expression<Func<ISwitchOn, Func<ISwitchOff>>>)
                (s => s.On)).SelectMethodExpression();

            // transitions from ISwitchOff state to ISWitchOn
            var triggerOffToOn = ((Expression<Func<ISwitchOff, Func<ISwitchOn>>>)
                (s => s.Off)).SelectMethodExpression();

            var triggerOnToVoid = ((Expression<Func<ISwitchOn, Action>>)
                (s => s.End)).SelectMethodExpression();

            // transition to terminal
            var triggerOffToVoid = ((Expression<Func<ISwitchOff, Action>>)
                (s => s.End)).SelectMethodExpression();

            var switchOnTriggers = new TriggerConfigurationData(triggerOnToOff);
            var switchOffTriggers = new TriggerConfigurationData(triggerOffToOn);

            var expected = new ClientBridgeConfiguration(
                [triggerOnToVoid.Method.ReturnType],
                [typeof(ISwitchOn), typeof(ISwitchOff)],
                typeof(ISwitchOn), 
                [triggerOnToOff, triggerOffToOn, triggerOnToVoid, triggerOffToVoid],
                10);

            ClientBridgeConfiguration? actual = null;
            Mock.Get(Provider.GetRequiredService<ClientBridge>())
                .Setup(m => m.Configure(It.IsAny<ConfigurationSetting>()))
                .Callback<ConfigurationSetting>(setting =>
                    {
                        actual = (ClientBridgeConfiguration)setting;
                    });

            // 1. acquire IBridgeBuilder
            var builder = Provider.GetRequiredService<IBridgeBuilder>();

            // 2. call Create to discover the underlying state machine
            builder.Create<ISwitchOn>(DiscoveryOption.Complete);

            // 4. get the mock client bridge
            var clientBridge = Provider.GetRequiredService<ClientBridge>();

            // 5. run it through the configurator
            var configurator = Provider.GetRequiredService<IConfigurator<ClientBridge>>();
            configurator.Configure(clientBridge);

            // 5. verify the received message was the expected one
            Assert.NotNull(actual);
            Assert.Equal(expected.MaximumSequenceLength, actual.MaximumSequenceLength);
            Assert.Equal(expected.StartState, actual.StartState);
            Assert.Equivalent(expected.NonTerminalStates, actual.NonTerminalStates);
            Assert.Equal(expected.TerminalStates, actual.TerminalStates);
            Assert.NotNull(actual.Transitions);
            var expectedTransitions = expected.Transitions
                .Select(t => $"{t.Method.Name}_{t.Object!.Type.Name}");
            var actualTransitions = actual.Transitions
                .Select(t => $"{t.Method.Name}_{t.Object!.Type.Name}");
            Assert.Equivalent(expectedTransitions, actualTransitions);
        }
    }
}
