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

using Command.Integration.Core;
using Command.Integration.Data;
using Command.Integration.Data.Implementation;
using ErrorManagement;
using MvalidationTest.TestCaseTests.TestResources;
using TestCase.Core;
using TestCase.Core.DTO;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;

namespace MvalidationTest.Command.Integration.TestResources
{
    internal class CommandDataFactoryMethod<TData>
        : IFactoryMethodProvider<ICommandData<TData>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommandData<TData>>();
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        private readonly IBroker _broker;
        
        private ICommandData<TData>? _commandData;
        public CommandDataFactoryMethod(IBroker broker)
        {
            _broker = broker;
        }

        public ICommandData<TData> Create(params object[] args)
        {
            return new CommandData<TData>();
        }

        public void Provide()
        {
            _broker.AddProvision(
                new Provision() 
                {
                    Provider = this,
                    Signature = Signature,
                    TargetType = typeof(ICommandData<TData>)
                });
        }

        public void Build(Type targetType)
        {
            _commandData = Create();
        }

        public object? GetService(Type targetType)
        {
            return _commandData;
        }
    }

    internal class CommandDataExtension<TData>
        : ExtensionBase<ICommandData<TData>>
    {
        private readonly CommandDataEventArgs<TData> _eventData;
        public CommandDataExtension(
            ITestcaseFactory testcaseFactory, IBroker broker,
            CommandDataEventArgs<TData> eventData
            ) : base(testcaseFactory, broker)
        {
            _eventData = eventData;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [
                // service providers
                new ServiceProvider<EventHandler<CommandDataEventArgs<TData>>>(
                    TestcaseFactory, Broker),

                // factory method
                new CommandDataFactoryMethod<TData>(Broker),

                // command providers
                new ActionCommandProvider<
                    ICommandData<TData>,
                    EventHandler<CommandDataEventArgs<TData>>>(
                    TestcaseFactory, Broker,
                    new CommandDataSubscribeCreatedEventUnitTestCommand<TData>(),
                    ServiceDataProvider<EventHandler<CommandDataEventArgs<TData>>>.SIGNATURE),

                new ActionCommandProvider<
                    ICommandData<TData>,
                    CommandDataAndName<TData>>(
                    TestcaseFactory, Broker,
                    new CommandDataCreateUnitTestCommand<TData>(),
                    CommandDataCreateUnitTestCommand<TData>.SIGNATURE),

                new FuncCommandProvider<ICommandData<TData>, string, TData>(
                    TestcaseFactory, Broker,
                    new CommandDataConsumeUnitTestCommand<TData>(),
                    CommandDataConsumeUnitTestCommand<TData>.SIGNATURE,
                    CommandDataConsumeStateVariable<TData>.SIGNATURE),

                // command data providers
                new ServiceDataProvider<EventHandler<CommandDataEventArgs<TData>>>(
                    TestcaseFactory, Broker),

                new SimpleCommandDataProvider<TData>(Broker,
                    CommandDataCreateUnitTestCommand<TData>.SIGNATURE,
                    _eventData.Data),

                new SimpleCommandDataProvider<string>(Broker,
                    CommandDataConsumeUnitTestCommand<TData>.SIGNATURE,
                    _eventData.Publisher),

                // port providers
                new DataPortProvider<
                    EventHandler<CommandDataEventArgs<TData>>,
                    CommandDataEventData<TData>>(
                    TestcaseFactory, Broker, new CommandDataEventHandlerPortProvider<TData>()),

                // state variable providers
                new StateVariableProvider<TData>(Broker,
                    CommandDataConsumeStateVariable<TData>.SIGNATURE),

                // expectation providers
                new OUTExpectationProvider<ICommandData<TData>>(
                    TestcaseFactory, Broker, CommandDataFactoryMethod<TData>.SIGNATURE,
                    CommandDataFactoryMethod<TData>.SIGNATURE),

                new CompositeExpectationProvider<CommandDataEventData<TData>>(
                    Broker,CommandDataEventHandlerPortProvider<TData>.SIGNATURE,
                    CompositeDataBuilder<CommandDataEventData<TData>>
                        .Create(TestcaseFactory, Broker, (object?[] parts) => new CommandDataEventData<TData>(
                            (ICommandData<TData>)parts[0]!,
                            _eventData))
                        .Add<IExpectationDataProvider>(
                            CommandDataFactoryMethod<TData>.SIGNATURE)
                        .Build()),

                new ExpectationProvider(Broker, 
                    CommandDataConsumeStateVariable<TData>.SIGNATURE, _eventData),
            ];
        }
    }

    internal class CommandDataSubscribeCreatedEventUnitTestCommand<TData>
        : IActionCommandAdaptor<
            ICommandData<TData>,
            EventHandler<CommandDataEventArgs<TData>>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommandData<TData>>(
                typeof(ICommandData<TData>)
                    .GetEvent(nameof(ICommandData<TData>.Created))!
            );
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public void Invoke(ICommandData<TData> commandData, 
            EventHandler<CommandDataEventArgs<TData>>? input)
        {
            ErrorManagementExtension.Create()
                .When(() => input == null)
                .Notify(ERRORS.IS_REQUIRED, nameof(input))
                .Throw<ArgumentException>();

            commandData.Created += input!;
        }
    }

    internal class CommandDataCreateUnitTestCommand<TData>
        : IActionCommandAdaptor<ICommandData<TData>, CommandDataAndName<TData>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommandData<TData>>(
                ((Action<TData?, string>)Instance<ICommandData<TData>>()
                .Create).Method
            );
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public void Invoke(ICommandData<TData> commandData, CommandDataAndName<TData> input)
        {
            commandData.Create(input.Data, input.Name);
        }
    }

    internal static class CommandDataConsumeStateVariable<TData>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<TData>();
        public static readonly string SIGNATURE = _signature;
    }

    internal class CommandDataConsumeUnitTestCommand<TData>
        : IFuncCommandAdaptor<
            ICommandData<TData>,
            string, 
            TData>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<TData>(((Func<string, TData?>)
            Instance<ICommandData<TData>>().Consume).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public TData? Invoke(ICommandData<TData> commandData, string input)
        {
            ErrorManagementExtension.Create()
                .When(()=>string.IsNullOrEmpty(input))
                .Notify(ERRORS.IS_REQUIRED, nameof(input))
                .Throw<ArgumentException>();

            return commandData.Consume(input);
        }
    }
}
