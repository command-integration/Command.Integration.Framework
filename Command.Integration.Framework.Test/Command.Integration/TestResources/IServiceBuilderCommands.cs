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
using Command.Integration.Service;
using Command.Integration.Service.Implementation;
using ErrorManagement;
using MvalidationTest.Command.Integration.UnitTests;
using System.Linq.Expressions;
using TestCase.Core;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;

namespace MvalidationTest.Command.Integration.TestResources
{
    internal class ServiceBuilderFactoryMethod<TService>
        : IFactoryMethodProvider<IServiceBuilder<TService>>, IRequester
        where TService : class
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IServiceBuilder<TService>>(
                typeof(IServiceFactory<TService>));
        public static readonly string SIGNATURE = _signature;

        private readonly IBroker _broker;
        private readonly IRequiredService<IServiceFactory<TService>> _serviceFactoryProvider;
        private readonly IRequiredService<IServiceConfigurator<TService>> _serviceConfiguratorProvider;

        private IServiceBuilder<TService>? _serviceBuilder;

        public ServiceBuilderFactoryMethod(
            ITestcaseFactory testcaseFactory,
            IBroker broker)
        {
            _broker = broker;
            _serviceFactoryProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IServiceFactory<TService>>,  IServiceFactory<TService>>(
                broker, ServiceProvider<IServiceFactory<TService>>.SIGNATURE );
            _serviceConfiguratorProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IServiceConfigurator<TService>>, IServiceConfigurator<TService>>(
                broker, ServiceProvider<IServiceConfigurator<TService>>.SIGNATURE);
        }

        public string Signature => SIGNATURE;

        public void Build(Type targetType)
        {
            _serviceBuilder = Create();
        }

        public IServiceBuilder<TService> Create(params object[] args)
        {
            return new ServiceBuilder<TService>(
                _serviceFactoryProvider.GetService(),
                _serviceConfiguratorProvider.GetService());
        }

        public object? GetService(Type targetType)
        {
            ErrorManagementExtension.Create()
                .When(()=>_serviceBuilder == null)
                .Notify(ERRORS.SERVICE_BUILD_STAGE_PENDING, nameof(IServiceBuilder<TService>))
                .Throw<InvalidOperationException>();

            return _serviceBuilder;
        }

        public void Provide()
        {
            _broker.AddProvision(
                new TestCase.Core.DTO.Provision()
                { 
                    Provider = this,
                    Signature = Signature,
                    TargetType = typeof(IServiceBuilder<TService>)
                });
        }

        public void Request()
        {
            _serviceFactoryProvider.Request();
            _serviceConfiguratorProvider.Request();
        }
    }

    internal class ServiceBuilderCommonExtension<TService>
        : ExtensionBase<IServiceBuilder<TService>>
        where TService : class
    {
        public ServiceBuilderCommonExtension(
            ITestcaseFactory testcaseFactory, IBroker broker) : base(testcaseFactory, broker)
        {

        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [
                
                // service providers
                new ServiceProvider<IServiceFactory<TService>>(TestcaseFactory, Broker),

                new ServiceProvider<IServiceConfigurator<TService>>(TestcaseFactory, Broker),

                new ServiceProvider<TService>(TestcaseFactory, Broker),

                // factory method providers
                new ServiceBuilderFactoryMethod<TService>(TestcaseFactory,Broker),

                // command providers
                new FuncCommandProvider<
                    IServiceBuilder<TService>,
                    IServiceWrapper<TService>>(
                    TestcaseFactory, Broker,
                    new ServiceBuilderBuildUnitTestCommand<TService>(),
                    ServiceBuilderServiceStateVariable<TService>.SIGNATURE),

                //new SignalPortProvider<IServiceFactory<TService>>(
                //    TestcaseFactory, Broker,
                //    new ServiceFactoryCreatePortProvider<TService>(TestcaseFactory,Broker)),

                // state variable providers
                new StateVariableProvider<TService>(Broker,
                    ServiceBuilderServiceStateVariable<TService>.SIGNATURE),

                // expectation providers
                new ServiceExpectationProvider<TService>(
                    TestcaseFactory, Broker,
                    ServiceBuilderServiceStateVariable<TService>.SIGNATURE)
            ];
        }
    }

    internal class ServiceBuilderPropertySetterExtension<TService,TProperty>
        : ExtensionBase<TService>
        where TService : class
    {
        private readonly Expression<Func<TService, TProperty>> _propertySelecter;

        public ServiceBuilderPropertySetterExtension(
            ITestcaseFactory testcaseFactory, IBroker broker,
            Expression<Func<TService, TProperty>> propertySelecter) : base(testcaseFactory, broker)
        {
            _propertySelecter = propertySelecter;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [

                // service providers
                new ServiceProvider<ICommand<TProperty>>(TestcaseFactory, Broker),

                // command providers
                //new FuncCommandProvider<
                //    IServiceBuilder<TService>,
                //    ServiceBuilderPropertySetterData<TService,TProperty>,
                //    IServiceBuilder<TService>>(
                //    TestcaseFactory, Broker,
                //    new ServiceBuilderAddPropertySetterUnitTestCommand<TService,TProperty>(),
                //    ServiceBuilderAddPropertySetterUnitTestCommand<TService,TProperty>.SIGNATURE,
                //    ServiceBuilderServiceBuilderStateVariable<TService>.SIGNATURE),

                // command data providers
                new ServiceDataProvider<TService>(TestcaseFactory, Broker),

                new ServiceDataProvider<ICommand<TProperty>>(TestcaseFactory,Broker),

                //new CompositeCommandDataProvider<ServiceBuilderPropertySetterData<TService,TProperty>>(
                //        Broker, ServiceBuilderAddPropertySetterUnitTestCommand<TService,TProperty>.SIGNATURE,
                //        CompositeDataBuilder<ServiceBuilderPropertySetterData<TService,TProperty>>
                //        .Create(TestcaseFactory,Broker, (object?[] parts) =>
                //            new ServiceBuilderPropertySetterData<TService, TProperty>(
                //                (Expression<Func<TService, TProperty>>)parts[0]!,
                //                (ICommand<TProperty>)parts[1]!))
                //        .Add(_propertySelecter)
                //        .Add<ICommand<TProperty>, ICommandDataProvider<ICommand<TProperty>>>(
                //            ServiceDataProvider<ICommand<TProperty>>.SIGNATURE)
                //        .Build()),

                // port providers
                //new DataPortProvider<IServiceConfigurator<TService>, 
                //ServiceConfiguratorPropertySetterData<TService, TProperty>>(
                //    TestcaseFactory, Broker,
                //    new ServiceConfiguratorPropertySetterPortProvider<TService,TProperty>()),

                // state variable providers
                new StateVariableProvider<IServiceBuilder<TService>>(
                    Broker, ServiceBuilderServiceBuilderStateVariable<TService>.SIGNATURE),

                // expectation providers
                new ServiceExpectationProvider<ICommand<TProperty>>(
                    TestcaseFactory,Broker,ServiceProvider<ICommand<TProperty>>.SIGNATURE),

                new ServiceExpectationProvider<TService>(
                    TestcaseFactory, Broker, ServiceProvider<TService>.SIGNATURE),

                //new CompositeExpectationProvider<
                //    ServiceConfiguratorPropertySetterData<TService, TProperty>>(
                //    Broker,ServiceConfiguratorPropertySetterPortProvider<TService,TProperty>.SIGNATURE,
                //    CompositeDataBuilder<ServiceConfiguratorPropertySetterData<TService, TProperty>>
                //    .Create(TestcaseFactory, Broker, (object?[] parts) =>
                //        new ServiceConfiguratorPropertySetterData<TService, TProperty>(
                //            (TService)parts[0]!,
                //            (Expression<Func<TService,TProperty>>)parts[1]!,
                //            (ICommand<TProperty>)parts[2]!))
                //    .Add<IExpectationDataProvider>(
                //        ServiceProvider<TService>.SIGNATURE)
                //    .Add(_propertySelecter)
                //    .Add<IExpectationDataProvider>(
                //        ServiceProvider<ICommand<TProperty>>.SIGNATURE)
                //    .Build()),

                new OUTExpectationProvider<IServiceBuilder<TService>>(
                    TestcaseFactory, Broker, 
                    ServiceBuilderServiceBuilderStateVariable<TService>.SIGNATURE,
                    ServiceBuilderFactoryMethod<TService>.SIGNATURE),
            ];
        }
    }

    internal static class ServiceBuilderServiceStateVariable<TService>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<TService>();
        public static readonly string SIGNATURE = _signature;
    }

    internal class ServiceBuilderBuildUnitTestCommand<TService>
        : IFuncCommandAdaptor<IServiceBuilder<TService>, IServiceWrapper<TService>>
        where TService : class
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IServiceBuilder<TService>>(
            ((Func<IServiceWrapper<TService>>)Instance<IServiceBuilder<TService>>().Build).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public IServiceWrapper<TService>? Invoke(IServiceBuilder<TService> builder)
        {
            return builder.Build();
        }
    }

    internal static class ServiceBuilderServiceBuilderStateVariable<TService>
        where TService : class
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IServiceBuilder<TService>>();
        public static readonly string SIGNATURE = _signature;
    }

    //internal class ServiceBuilderAddPropertySetterUnitTestCommand<TService, TProperty>
    //    : IFuncCommandAdaptor<
    //        IServiceBuilder<TService>,
    //        ServiceBuilderPropertySetterData<TService, TProperty>,
    //        IServiceBuilder<TService>>
    //    where TService : class
    //{
    //    private static readonly string _signature = InvocationHelpers
    //        .InvocationSignature<IServiceBuilder<TService>>(
    //            ((Func<
    //                Expression<Func<TService,TProperty>>,
    //                ICommand<TProperty>,
    //                IServiceBuilder<TService>>)
    //            Instance<IServiceBuilder<TService>>().AddPropertySetter).Method);
    //    public static readonly string SIGNATURE = _signature;

    //    public string Signature => SIGNATURE;

    //    public IServiceBuilder<TService>? Invoke(IServiceBuilder<TService> builder, 
    //        ServiceBuilderPropertySetterData<TService, TProperty>? input)
    //    {
    //        ErrorManagementExtension.Create()
    //            .When(() => input == null)
    //            .Notify(ERRORS.IS_REQUIRED, nameof(input))
    //            .Throw<ArgumentException>();

    //        return builder.AddPropertySetter(input!.PropertySelecter, input.PropertySetter);
    //    }
    //}
}
