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
using Command.Integration.Core;
using Command.Integration.Data;
using Command.Integration.Ends;
using Command.Integration.Service;
using MvalidationTest.TestCaseTests.TestResources;
using System.Linq.Expressions;
using TestCase.Core;
using TestCase.Core.DTO;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;

namespace MvalidationTest.Command.Integration.TestResources
{
    internal class CommandDataEventHandlerPortProvider<TData>
        : IConnectionAdapter<EventHandler<CommandDataEventArgs<TData>>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<EventHandler<CommandDataEventArgs<TData>>>(
                ((Action<object, CommandDataEventArgs<TData>>)
                Instance<EventHandler<CommandDataEventArgs<TData>>>().Invoke).Method
            );
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<EventHandler<CommandDataEventArgs<TData>>> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .ActionMethod<CommandDataEventData<TData>>(
                    (handler,data) => handler.Invoke(data.Sender, data.EventData));
        }

        public void Request()
        {
        }
    }

    internal class CommandDataCreatePortProvider<TData>
        : IConnectionAdapter<ICommandData<TData>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommandData<TData>>(((Action<TData, string>)
            Instance<ICommandData<TData>>().Create).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<ICommandData<TData>> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .ActionMethod<CommandDataAndName<TData>>(
                    (commandData,data) => commandData.Create(data.Data, data.Name));
        }

        public void Request()
        {
        }
    }

    internal class CommandDataConsumePortProvider<TData>
        : IConnectionAdapter<ICommandData<TData>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommandData<TData>>(((Func<string,TData?>)
            Instance<ICommandData<TData>>().Consume).Method);
        public static readonly string SIGNATURE = _signature;

        private readonly TData _data;
        public CommandDataConsumePortProvider(TData data)
        {
            _data = data;
        }
        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<ICommandData<TData>> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .Input(_data)
                .FuncMethod<string,TData?>((command,name) => command.Consume(name));
        }

        public void Request()
        {
        }
    }

    internal class DataSourceGeneratePortProvider<TData>
        : IConnectionAdapter<IDataSource<TData>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IDataSource<TData>>(((Action<TData>)
            Instance<IDataSource<TData>>().Generate).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IDataSource<TData>> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .ActionMethod<TData>((source,data) => source.Generate(data));
        }

        public void Request()
        {
        }
    }

    internal class SignalCreatePortProvider()
        : IConnectionAdapter<ICommand>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommand>(((Action)Instance<ICommand>()
            .Execute).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<ICommand> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .ActionMethod(command=>command.Execute());
        }

        public void Request()
        {
        }
    }

    internal class DataConsumerGetPortProvider<TReturn>
        : IConnectionAdapter<IDataConsumer<TReturn>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IDataConsumer<TReturn>>(((Func<TReturn?>)
            Instance<IDataConsumer<TReturn>>().Get).Method);
        public static readonly string SIGNATURE = _signature;

        private readonly TReturn _return;

        public DataConsumerGetPortProvider(TReturn @return)
        {
            _return = @return;
        }

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<global::Command.Integration.Ends.IDataConsumer<TReturn>> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .Input(_return)
                .FuncMethod((consumer => consumer.Get()));
        }

        public void Request()
        {
        }
    }

    //internal class ServiceConfiguratorPropertySetterPortProvider<TService,TProperty>
    //    : IConnectionAdapter<IServiceConfigurator<TService>>
    //    where TService : class
    //{
    //    private static readonly string _signature = InvocationHelpers
    //        .InvocationSignature<IServiceConfigurator<TService>>(
    //            ((Action<TService,Expression<Func<TService,TProperty>>, ICommand<TProperty>>)
    //            Instance<IServiceConfigurator<TService>>().PropertySetter).Method);
    //    public static readonly string SIGNATURE = _signature;

    //    public string Signature => SIGNATURE;

    //    public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IServiceConfigurator<TService>> connectionBuilder)
    //    {
    //        return (ConnectionPortDescriptor)connectionBuilder
    //            .ActionMethod<ServiceConfiguratorPropertySetterData<TService,TProperty>>(
    //                (configurator,data) => configurator.PropertySetter(
    //                    data.Service, data.PropertySelecter, data.PropertySetter));
    //    }

    //    public void Request()
    //    {
    //    }
    //}

    //internal class ServiceFactoryCreatePortProvider<TService>
    //    : IConnectionAdapter<IServiceFactory<TService>>
    //    where TService : class
    //{
    //    private static readonly string _signature = InvocationHelpers
    //        .InvocationSignature<IServiceFactory<TService>>(
    //            ((Func<TService>)Instance<IServiceFactory<TService>>().Create).Method);
    //    public static readonly string SIGNATURE = _signature;

    //    private readonly IRequiredService<TService> _servicProvider;

    //    public ServiceFactoryCreatePortProvider(
    //        ITestcaseFactory testcaseFactory, IBroker broker)
    //    {
    //        _servicProvider = testcaseFactory.CreateRequiredService<
    //            IServiceProvider<TService>, TService>(
    //            broker, ServiceProvider<TService>.SIGNATURE);
    //    }
    //    public string Signature => SIGNATURE;

    //    public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IServiceFactory<TService>> connectionBuilder)
    //    {
    //        return (ConnectionPortDescriptor)connectionBuilder
    //            .Input(_servicProvider.GetService())
    //            .FuncMethod(factory => factory.Create());
    //    }

    //    public void Request()
    //    {
    //        _servicProvider.Request();
    //    }
    //}

    internal class CommandExecuteDelegatePortProvider<TProperty>
        : IConnectionAdapter<ICommand<TProperty>>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<ICommand<TProperty>>(
                ((Action<TProperty>)Instance<ICommand<TProperty>>()
                .Execute).Method);
        public static readonly string SIGNATURE = _signature;

        private readonly Action<TProperty?> _propertySetter;

        public CommandExecuteDelegatePortProvider(
            Action<TProperty?> propertySetter)
        {
            _propertySetter = propertySetter;
        }
        public string Signature => _signature;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<ICommand<TProperty>> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .Input(_propertySetter)
                .PropertyGet<Action<TProperty?>>(command=>command.Execute);
        }

        public void Request()
        {
        }
    }
}
