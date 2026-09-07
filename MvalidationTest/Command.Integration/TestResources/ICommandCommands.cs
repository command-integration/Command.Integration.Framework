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
    internal class CommandFactoryMethod<TData>
        : IFactoryMethodProvider<ICommand<TData>>, IRequester
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommand<TData>>(typeof(IDataSource<TData>));
        public static readonly string SIGNATURE = _signature;

        private readonly IBroker _broker;
        private readonly IRequiredService<IDataSource<TData>> _dataSourceProvider;

        private ICommand<TData>? _command;

        public CommandFactoryMethod(
            ITestcaseFactory testcaseFactory, IBroker broker)
        {
            _broker = broker;
            _dataSourceProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IDataSource<TData>>, IDataSource<TData>>(
                broker, ServiceProvider<IDataSource<TData>>.SIGNATURE );
        }

        public string Signature => SIGNATURE;

        public void Build(Type targetType)
        {
            _command = Create();
        }

        public ICommand<TData> Create(params object[] args)
        {
            return new Command<TData>(_dataSourceProvider.GetService());
        }

        public object? GetService(Type targetType)
        {
            ErrorManagementExtension.Create()
                .When(()=>_command == null)
                .Notify(ERRORS.SERVICE_BUILD_STAGE_PENDING,nameof(ICommandDataAdaptor<TData>))
                .Throw<InvalidOperationException>();
            return _command;
        }

        public void Provide()
        {
            _broker.AddProvision(
                new Provision()
                {
                    Provider = this,
                    Signature = Signature,
                    TargetType = typeof(ICommand<TData>)
                });
        }

        public void Request()
        {
            _dataSourceProvider.Request();
        }
    }

    internal class CommandExtension<TData>
        : ExtensionBase<ICommand<TData>>
    {
        private readonly TData _data;
        public CommandExtension(
            ITestcaseFactory testcaseFactory, IBroker broker,
            TData data
        ) : base(testcaseFactory, broker)
        {
            _data = data;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [

                // service providers
                new ServiceProvider<IDataSource<TData>>(TestcaseFactory, Broker),

                // factory method providers
                new CommandFactoryMethod<TData>(TestcaseFactory, Broker),

                // command providers
                new ActionCommandProvider<ICommand<TData>, TData>(
                    TestcaseFactory, Broker,
                    new CommandExecuteUnitTestCommand<TData>(),
                    CommandExecuteUnitTestCommand<TData>.SIGNATURE),

                // command data providers
                new SimpleCommandDataProvider<TData>(Broker,
                    CommandExecuteUnitTestCommand<TData>.SIGNATURE, _data),

                // port providers
                new DataPortProvider<IDataSource<TData>, TData>(
                    TestcaseFactory, Broker,
                    new DataSourceGeneratePortProvider<TData>()),

                // expectation providers
                new ExpectationProvider(Broker,
                    DataSourceGeneratePortProvider<TData>.SIGNATURE, _data),
            ];
        }
    }

    internal class CommandExecuteUnitTestCommand<TData>
        : IActionCommandAdaptor<ICommand<TData>, TData>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommand<TData>>(((Action<TData>)
            Instance<ICommand<TData>>().Execute).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public void Invoke(ICommand<TData> command, TData? input)
        {
            command.Execute(input);
        }
    }
}
