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
using Microsoft.Extensions.DependencyInjection;

namespace MvalidationTest.Command.Integration.Core.UnitTests.MappingFactory
{
    public class ServiceBuilderWithMappingFactoryTestFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public ServiceBuilderWithMappingFactoryTestFixture()
        {
            Services.AddCoreNameStoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreMappingFactoryServices();
            Services.AddCoreBridgeServices();
        }

    }
    public class ServiceBuilderWithMappingFactoryTests
        : IClassFixture<ServiceBuilderWithMappingFactoryTestFixture>, IDisposable
    {
        private readonly ServiceProvider _testRootProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _testRootProvider.Dispose();
            _testScope.Dispose();
        }

        protected IServiceProvider Provider => _testScope.ServiceProvider;

        public ServiceBuilderWithMappingFactoryTests(ServiceBuilderWithMappingFactoryTestFixture fixture)
        {
            _testRootProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true
                });
            _testScope = _testRootProvider.CreateScope();
        }

        //[Fact]
        //public void TestOnEntryTransitionConfiguration()
        //{
        //    // test data
        //    var nameService = Provider.GetRequiredService<INameService>();
        //    var callDialedLambda = (Expression<Func<IOffHook, Func<string, IRinging>>>)(state => state.CallDialed);
        //    var callDialedMethodCall = callDialedLambda.SelectMethodExpression();
        //    var stateMap = BridgeHelpers.CreateMapper<Type, string>(
        //        new() { { typeof(IOffHook), nameService.CreateName(typeof(IOffHook)) } });
        //    var triggerMap = BridgeHelpers.CreateMapper<MethodCallExpression, string>(new()
        //    {
        //        {callDialedMethodCall, nameService.CreateName(callDialedMethodCall) }
        //    });

        //    // underlying configuration data
        //    StateConfigurationData data = new(
        //        typeof(IOffHook), [callDialedMethodCall],
        //        OnEntryFrom: [],
        //        OnEntryFromTransition: [],
        //        OnEntryTransition: methodCall => { });
            
        //    // to wrap inside a class that can be mapped to the required argument
        //    var wrapper = new StateConfigurationWrapper(
        //        data, new() { {
        //            nameService.CreateName(callDialedMethodCall), callDialedMethodCall 
        //        }});

        //    // the state machine to configure
        //    var stateMachine = new StateMachine<string, string>(
        //        stateMap(typeof(IOffHook)));

        //    // and its state configuration
        //    var machineState = stateMachine.Configure(stateMap(typeof(IOffHook)));

        //    // test fixture.
        //    // obtain the sut
        //    var executor = Provider.GetRequiredService<IDelegateExecutor<
        //        Func<Action<MachineTransition>, string?, MachineState>>>();

        //    // run test
        //    // by defining a wrapper class we can map it to Action<MachineTransition> and when
        //    // the mapped method is invoked it triggers the appropriate event handler configured on the underlying
        //    // StateConfigurationData. 

        //    // defining a lambda expression required as input to the select method of
        //    // the executor
        //    var lambda = (Expression<Func<MachineState,Func<Action<MachineTransition>, string?, MachineState>>>)
        //        (sc => sc.OnEntry);

        //    // chain the IDelegateExecutor steps to produce the MachineState, while executing
        //    // the selected delegate
        //    //  1.  Select the delegate to execute
        //    var result = executor.Select<MachineState>(lambda)
        //    //  2.  Map the delegates non-optional argument. Notice we have used the locally
        //    //      function action as a source to the argument (ConstantExpression, with
        //    //      MethodCallExpression as its value, which ObjectExpression is the ParameterNode
        //        .Map<MachineTransition,StateConfigurationWrapper, MethodCallExpression>(
        //            "entryAction",wrapper=>wrapper.Handle)

        //    //  3. Execute it with the non-optional parameter 
        //        .Create<MachineState>(machineState,(typeof(Action<MachineTransition>), wrapper));

        //    Assert.Equal(machineState, result);
        //}

        //[Fact]
        //    public void TestInvocationTransform()
        //    {
        //        // test data
        //        object?[] testPayload = [12, "name", "name@domain.com"];
        //        string expectedResult = "Id: 12, Name: name, EMail: name@domain.com";
        //        var nameService = Provider.GetRequiredService<INameService>();
        //        var registerLambda = (Expression<Func<ISignUp, Func<int, string, string, IRegistered>>>)(state => state.Register);
        //        var registerMethodCall = registerLambda.SelectMethodExpression();
        //        var stateMap = BridgeHelpers.CreateMapper<Type, string>(
        //            new() { { typeof(ISignUp), nameService.CreateName(typeof(ISignUp)) } });
        //        var triggerMap = BridgeHelpers.CreateMapper<MethodCallExpression, string>(new()
        //        {
        //            {registerMethodCall, nameService.CreateName(registerMethodCall) }
        //        });

        //        var triggerMapInverse = BridgeHelpers.CreateMapper<string, MethodCallExpression>(new()
        //        {
        //            {triggerMap(registerMethodCall), registerMethodCall }
        //        });


        //        // test fixture.

        //        // mock serviceBridge
        //        var mockServiceBridge = Provider.GetRequiredService<IServiceBridge>();
        //        Mock.Get(mockServiceBridge)
        //            .SetupGet(m => m.Payload)
        //            .Returns(testPayload);

        //        // setup configuration callback configuration
        //        var source = new StateConfigurationSource(mockServiceBridge, triggerMapInverse);

        //        // the state machine to configure
        //        var stateMachine = new StateMachine<string, string>(
        //            stateMap(typeof(ISignUp)));

        //        // and its state configuration
        //        var machineState = stateMachine.Configure(stateMap(typeof(ISignUp)));
        //        // obtain the sut
        //        var executor = Provider.GetRequiredService<IDelegateExecutor<
        //            Func<Action<MachineTransition>, string?, MachineState>>>();

        //        // run test

        //        // defining a lambda expression required as input to the select method of
        //        // the executor
        //        var lambda = (Expression<Func<MachineState,Func<Action<MachineTransition>, string?, MachineState>>>)
        //            (sc => sc.OnEntry);

        //        // chain the IDelegateExecutor steps to produce the MachineState, while executing
        //        // the selected delegate
        //        //  1.  Select the delegate to execute
        //        var result = executor.Select<MachineState>(lambda)
        //        //  2.  Map the delegates non-optional argument. Notice we have used the locally
        //        //      function action as a source to the argument (ConstantExpression, with
        //        //      MethodCallExpression as its value, which ObjectExpression is the ParameterNode
        //            .Map<MachineTransition,StateConfigurationSource, Action<int,string,string>>(
        //                "entryAction",data=>data.OnEntryCallback)

        //        //  3. Execute it with the non-optional parameter 
        //            .Create<MachineState>(machineState,(typeof(Action<MachineTransition>), source));

        //        Assert.Equal(machineState, result);
        //        Assert.Equal(expectedResult, source.CallbackTrace);
        //    }
    }

    //public class StateConfigurationWrapper:
    //    IDelegateSource<MachineTransition,MethodCallExpression>
    //{
    //    private readonly StateConfigurationData _data;
    //    private readonly Dictionary<string, MethodCallExpression> _dict;

    //    public StateConfigurationWrapper(
    //        StateConfigurationData data, 
    //        Dictionary<string, MethodCallExpression> dict)
    //    {
    //        _data = data;
    //        _dict = dict;
    //    }

    //    public MethodCallExpression Convert(MachineTransition delegateParameter)
    //    {
    //        return _dict[delegateParameter.Trigger];
    //    }

    //    public void Handle(MethodCallExpression methodCall)
    //    {
    //        var handler = _data.OnEntryTransition;
    //        handler!(methodCall);
    //    }
    //}

    //public interface ISignUp: IState
    //{
    //    IRegistered Register(int id, string name, string eMail); 
    //}

    //public interface IRegistered : IState
    //{

    //}
    //public class StateConfigurationSource
    //    : IEventSinkSource<Action<MachineTransition>,Action<int,string,string>>
    //{
    //    private readonly Func<string,MethodCallExpression> _triggerMapInverse;
    //    private readonly IServiceBridge _serviceBridge;
    //    public StateConfigurationSource(IServiceBridge serviceBridge, Func<string, MethodCallExpression> triggerMapInverse)
    //    {
    //        _triggerMapInverse = triggerMapInverse;
    //        _serviceBridge = serviceBridge;
    //    }

    //    public Action<MachineTransition> OnEntry => t => { };

    //    public string CallbackTrace { get; private set; } = string.Empty;

    //    public void Handle(Action<int, string, string> @delegate)
    //    {
    //        object?[] payload = _serviceBridge.Payload;
    //        @delegate.Invoke((int)payload[0]!, (string)payload[1]!, (string)payload[2]!);
    //    }

    //    Action<int, string, string> IEventSinkSource<
    //        Action<MachineTransition>, Action<int, string, string>>.Convert(
    //        Action<MachineTransition> ttargetDelegate)
    //    {
    //        var methodCall = _triggerMapInverse(ttargetDelegate.Trigger);
    //        return (Action<int, string, string>)Delegate.CreateDelegate(
    //            typeof(Action<int, string, string>), this, methodCall.Method);
    //    }

    //    public void OnEntryCallback(int id, string name, string eMail)
    //    {
    //        CallbackTrace = $"Id: {id}, Name: {name}, EMail: {eMail}";
    //    }
    //}        
}
