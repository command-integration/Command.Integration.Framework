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
using Command.Integration.Command.Implementation;
using Command.Integration.Ends;
using ErrorManagement;
using TestCase.Core;
using TestCase.Core.DTO;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;

namespace MvalidationTest.Command.Integration.TestResources
{
    internal class SignalFunctionFactoryMethod<TReturn>
        : IFactoryMethodProvider<IFunction<TReturn>>, IRequester
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IFunction<TReturn>>(
            typeof(ICommand), typeof(IDataConsumer<TReturn>)); 
        public static readonly string SIGNATURE = _signature;

        private readonly IBroker _broker;
        private readonly IRequiredService<ICommand> _commandProvider;
        private readonly IRequiredService<IDataConsumer<TReturn>> _consumerProvider;

        private IFunction<TReturn>? _signalFunction;

        public SignalFunctionFactoryMethod(
            ITestcaseFactory testcaseFactory,
            IBroker broker)
        {
            _broker = broker;
            _commandProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<ICommand>, ICommand>(
                broker, ServiceProvider<ICommand>.SIGNATURE);
            _consumerProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IDataConsumer<TReturn>>, IDataConsumer<TReturn>>(
                broker, ServiceProvider<IDataConsumer<TReturn>>.SIGNATURE);
        }

        public string Signature => SIGNATURE;

        public void Build(Type targetType)
        {
            _signalFunction = Create();
        }

        public IFunction<TReturn> Create(params object[] args)
        {
            return new SignalFunction<TReturn>(
                _commandProvider.GetService(),
                _consumerProvider.GetService());
        }

        public object? GetService(Type targetType)
        {
            ErrorManagementExtension.Create()
                .When(()=>_signalFunction == null)
                .Notify(ERRORS.SERVICE_BUILD_STAGE_PENDING, nameof(IFunction<TReturn>))
                .Throw<InvalidOperationException>();
            return _signalFunction;
        }

        public void Provide()
        {
            _broker.AddProvision(
                new Provision()
                { 
                    Provider = this,
                    Signature = Signature,
                    TargetType = typeof(IFunction<TReturn>)
                });
        }

        public void Request()
        {
            _commandProvider.Request();
            _consumerProvider.Request();
        }
    }

    internal class FunctionExtension<TReturn>
        : ExtensionBase<IFunction<TReturn>>
    {
        private readonly TReturn _return;
        public FunctionExtension(
            ITestcaseFactory testcaseFactory, IBroker broker, TReturn @return) : base(testcaseFactory, broker)
        {
            _return = @return;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [

                // service providers
                new ServiceProvider<ICommand>(TestcaseFactory, Broker),

                new ServiceProvider<IDataConsumer<TReturn>>(TestcaseFactory, Broker),

                // factory method providers
                new SignalFunctionFactoryMethod<TReturn>(TestcaseFactory, Broker),

                // command providers
                new FuncCommandProvider<IFunction<TReturn>, TReturn>(
                    TestcaseFactory, Broker,
                    new SignalFunctionComputeUnitTestCommand<TReturn>(),
                    SignalFunctionComputeStateVariable<TReturn>.SIGNATURE),

                // port providers
                new SignalPortProvider<ICommand>(TestcaseFactory, Broker,
                    new SignalCreatePortProvider()),

                new SignalPortProvider<IDataConsumer<TReturn>>(TestcaseFactory, Broker,
                new DataConsumerGetPortProvider<TReturn>(_return)),

                // state variable providers
                new StateVariableProvider<TReturn>(Broker,
                    SignalFunctionComputeStateVariable<TReturn>.SIGNATURE),

                // expectation provider
                new ExpectationProvider(Broker, 
                    SignalFunctionComputeStateVariable<TReturn>.SIGNATURE, _return),
            ];
        }
    }

    internal static class SignalFunctionComputeStateVariable<TReturn>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<TReturn>();
        public static readonly string SIGNATURE = _signature;
    }

    internal class SignalFunctionComputeUnitTestCommand<TReturn>
        : IFuncCommandAdaptor<IFunction<TReturn>, TReturn>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IFunction<TReturn>>(((Func<TReturn?>)
                Instance<IFunction<TReturn>>().Compute).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public TReturn? Invoke(IFunction<TReturn> function)
        {
            return function.Compute();
        }
    }

}
