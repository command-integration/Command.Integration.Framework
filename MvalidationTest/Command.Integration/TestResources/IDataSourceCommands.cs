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
    internal class DataSourceFactoryMethod<TData>
        : IFactoryMethodProvider<IDataSource<TData>>, IRequester
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IDataSource<TData>>(typeof(ICommandData<TData>));
        public static readonly string SIGNATURE = _signature;

        private readonly IBroker _broker;
        private readonly string _name;
        private readonly IRequiredService<ICommandData<TData>> _commandDataProvider;

        private IDataSource<TData>? _dataSource;
        public DataSourceFactoryMethod(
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
            _dataSource = Create();
        }

        public IDataSource<TData> Create(params object[] args)
        {
            return new DataSource<TData>(_commandDataProvider.GetService(), _name);
        }

        public object? GetService(Type targetType)
        {
            ErrorManagementExtension.Create()
                .When(()=>_dataSource == null)
                .Notify(ERRORS.SERVICE_BUILD_STAGE_PENDING, nameof(DataSource<TData>))
                .Throw<InvalidOperationException>();
            return _dataSource;
        }

        public void Provide()
        {
            _broker.AddProvision(
                new Provision()
                { 
                    Provider = this,
                    Signature = Signature,
                    TargetType = typeof(IDataSource<TData>)
                });
        }

        public void Request()
        {
            _commandDataProvider.Request();
        }
    }

    internal class DataSourceExtension<TData>
        : ExtensionBase<IDataSource<TData>>
    {

        private readonly TData _data;
        private readonly string _name;
        public DataSourceExtension(
            ITestcaseFactory testcaseFactory, IBroker broker,
            TData data, string name) : base(testcaseFactory, broker)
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
                new DataSourceFactoryMethod<TData>(TestcaseFactory, Broker, _name),

                // command providers
                new ActionCommandProvider<IDataSource<TData>, TData>(
                    TestcaseFactory, Broker,
                    new DataSourceGenerateUnitTestCommand<TData>(),
                    DataSourceGenerateUnitTestCommand<TData>.SIGNATURE),

                // command data providers
                new SimpleCommandDataProvider<TData>(Broker,
                    DataSourceGenerateUnitTestCommand<TData>.SIGNATURE, _data),

                // port providers
                new DataPortProvider<ICommandData<TData>,TData>(
                    TestcaseFactory, Broker,
                    new CommandDataCreatePortProvider<TData>()),

                // expectation providers
                new ExpectationProvider(Broker,
                    CommandDataCreatePortProvider<TData>.SIGNATURE,
                    _data),
            ];
        }
    }

    internal class DataSourceGenerateUnitTestCommand<TData>
        : IActionCommandAdaptor<IDataSource<TData>, TData>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IDataSource<TData>>(((Action<TData>)
            Instance<IDataSource<TData>>().Generate).Method);
        public static readonly string SIGNATURE = _signature;
        public string Signature => SIGNATURE;

        public void Invoke(
            IDataSource<TData> dataSource, TData? input)
        {
            dataSource.Generate(input);
        }
    }
}
