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
using Command.Integration.Ends.Implementation;
using ErrorManagement;
using TestCase.Core;
using TestCase.Core.DTO;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;

namespace MvalidationTest.Command.Integration.TestResources
{
    internal class DataConsumerFactoryMethod<TData>
        : IFactoryMethodProvider<IDataConsumer<TData>>, IRequester
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IDataConsumer<TData>>(typeof(ICommandDataAdaptor<TData>));
        public static readonly string SIGNATURE = _signature;

        private readonly IBroker _broker;
        private readonly string _name;
        private readonly IRequiredService<ICommandData<TData>> _commandDataProvider;

        private IDataConsumer<TData>? _dataConsumer;

        public DataConsumerFactoryMethod(
            ITestcaseFactory testcaseFactory,
            IBroker broker,
            string name)
        {
            _broker = broker;
            _commandDataProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<ICommandData<TData>>, ICommandData<TData>>(
                broker, ServiceProvider<ICommandData<TData>>.SIGNATURE);
            _name = name;
        }
        public string Signature => SIGNATURE;

        public void Build(Type targetType)
        {
            _dataConsumer = Create();
        }

        public IDataConsumer<TData> Create(params object[] args)
        {
            return new DataConsumer<TData>(_commandDataProvider.GetService(), _name);
        }

        public object? GetService(Type targetType)
        {
            ErrorManagementExtension.Create()
                .When(() => _dataConsumer == null)
                .Notify(ERRORS.SERVICE_BUILD_STAGE_PENDING, nameof(IDataConsumer<TData>))
                .Throw<InvalidOperationException>();
            return _dataConsumer;
        }

        public void Provide()
        {
            _broker.AddProvision(
                new Provision()
                {
                    Provider = this,
                    Signature = Signature,
                    TargetType = typeof(IDataConsumer<TData>)
                });
        }

        public void Request()
        {
            _commandDataProvider.Request();
        }
    }

    internal class DataConsumerExtension<TData>
        : ExtensionBase<IDataConsumer<TData>>
    {
        private readonly TData _data;
        private readonly string _name;
        public DataConsumerExtension(
            ITestcaseFactory testcaseFactory, IBroker broker,
            TData data,
            string name
            ) : base(testcaseFactory, broker)
        {
            _data = data;
            _name = name;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [

                // service providers
                new ServiceProvider<ICommandData<TData>>(TestcaseFactory, Broker),

                // factory method providers
                new DataConsumerFactoryMethod<TData>(TestcaseFactory,Broker,_name),

                // command providers
                new FuncCommandProvider<IDataConsumer<TData>,TData>(
                    TestcaseFactory, Broker,
                    new DataConsumerGetUnitTestCommand<TData>(),
                    DataConsumerGetStateVariable<TData>.SIGNATURE),

                // port providers
                new SignalPortProvider<ICommandData<TData>>(
                    TestcaseFactory, Broker, 
                    new CommandDataConsumePortProvider<TData>(_data)),

                // state variable providers
                new StateVariableProvider<TData>(Broker,
                    DataConsumerGetStateVariable<TData>.SIGNATURE),

                // expectation providers
                new ExpectationProvider(Broker,
                    DataConsumerGetStateVariable<TData>.SIGNATURE, _data),
            ];
        }
    }

    internal static class DataConsumerGetStateVariable<TData>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<TData>();
        public static readonly string SIGNATURE = _signature;
    }

    internal class DataConsumerGetUnitTestCommand<TData>
        : IFuncCommandAdaptor<IDataConsumer<TData>, TData>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IDataConsumer<TData>>(((Func<TData?>)
            Instance<IDataConsumer<TData>>().Get).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public TData? Invoke(IDataConsumer<TData> consumer)
        {
            return consumer.Get();
        }
    }
}
