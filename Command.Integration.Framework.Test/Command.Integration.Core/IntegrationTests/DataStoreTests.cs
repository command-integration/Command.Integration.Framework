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


using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Proxy;
using Command.Integration.Environment.Extensions;
using Command.Integration.Framework.Test.TestSetup;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Test.Command.Integration.Core.IntegrationTests
{
    public class DataStoreTestFixture : TestFixtureBase
    {
        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddIntegrationCoreServices();
            services.AddCoreDataContextServices();
            services.AddCoreDataStoreServices();
            services.AddCoreProxyServices();
            services.AddValidationEnvironment();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
        }
    }

    public interface IDummyService
    {
        void FirstTestClass(string someArgument, int anotherArgument);
        void FirstTestClassPermuted(int age, string name);
        void SecondTestClass(string someArgument, DateTime anotherArgument);
    }

    // we are only interested to create a proxy wrapping this class
    public class DummyService : IDummyService
    {
        public void FirstTestClassPermuted(int age, string name)
        {
        }

        public void FirstTestClass(string someArgument, int anotherArgument)
        {
        }

        public void SecondTestClass(string someArgument, DateTime anotherArgument)
        { 
        
        }
    }
    //------------------------------------------------------------
    // (relates to another subsystem)SYSTEM DESCRIPTION 
    //------------------------------------------------------------
    // Frequently services contain configurable  parameters
    // that can't be .NET DI injected (via constructor). Sometimes
    // it is  desirable components to be reconfigured while running
    // to address this configuration problem  the frame introduces
    // a configuration network.
    // 1.   IConfigurator object, which plays the role of configuration
    //      change agent. It is associated with a set of configuration
    //      parameters. Example: command-name (ICommand and IDataSource
    //      have this parameter which needs to be set outside the DI
    // 2.   IConfigurationStore object plays the role of a repository
    //      where Configurators deposit the change in a configuration
    //      parameter.
    // 3.   IConfigurationVisitor object (upon acceptance) visits each
    //      configurable item with a IConfigurationAction object
    // 4.   IConfigurable objects are those hosting the configuration
    //      parameter and should implement the appropriate action method
    //      for the IConfigurationAction object to call
    // 5.   In some build scenarios IProductFactory objects could use
    // 6.   configuration-parameters to create (transient) services

    public class DataStoreTests(
    DataStoreTestFixture fixture) 
    : IClassFixture<DataStoreTestFixture> 
    {
        IServiceProvider Provider => fixture.ServiceProvider;

        //---------------------------------------------------------------
        // Relates to another test case
        //---------------------------------------------------------------
        // preconditions
        //      - configuration parameter is command-name
        //      - test value "TestMethod" from a test service, because
        //      their name is associated with an intercepted method
        //      - both are scoped objects (a single instance through out the test)
        // postcondition     
        //      - IActionCommand.Name should be "test command name"
        //      - IDataSource.Name should be "test command name"
        //----------------------------------------------------------------
        //  test case steps
        //---------------------------------------------------------------
        // 1.   acquire IConfigurator service (scoped), which requires the
        //      IConfigurationStore 
        //      
        // 2.   call the CreateParameter with 'command-name' parameter of
        //      default value "test command name". (In real life scenario
        //      this would be done by configuration services, reading
        //      configuration values)
        //
        // 3.   acquire IBuilder<TProduct> service (transient) where TProduct
        //      is IConfigurable type)  - it's purpose is to initialize services.
        //      It loads (1) the product abstract factory 
        //      which has a generic Create<TProduct> (2) IConfigurator service, with
        //      whatever current values of configuration parameters.
        // 4.   call Build() with IActionCommand and IDataSource services.
        //      - both are scoped services
        //      - In real life scenarios this is done services like IDataFlow objects
        //      associated with an interceptor object.
        //      - This triggers a call to the Create method of the
        //      IBuilderFactory and the Configure method of the IConfigurator
        //      services.
        //      - in response IConfigurator applies directly applies the configuration
        //      mechanism (without involving the IConfigurationStore service)
        //      - it call the accept method of product's IConfigurable method, with each of it's
        //      configuration parameters using a specialized initialization visitor service.
        //      loaded with the particular configuration parameter's configuration
        // 5.   acquire the command and data-source objects using command and
        //      the ICommandAndDataFactory service
        // 6.   Verify their actual names match to the test name

        [Fact]
        public void TestDatastoreWithInterception()
        {
            // test data
            var method = typeof(IDummyService).GetMethod(nameof(IDummyService.FirstTestClass));
            object?[] callArgument = ["Argument", 15];

            // setup fixture
            // 1. acquire a proxy 
            var proxyGenerator = Provider.GetRequiredService<IPurposeProxyGenerator>();
            var dummyService = new DummyService();
            var proxy = proxyGenerator.Generate<IDummyService>(dummyService);

            // 2. acquire sut
            var dataService = Provider.GetRequiredService<IDataStoreService>();

            // run test
            // 3. configure method to prepare for its interception
            MethodToDataFactoryMapping dataFactoryMap = dataService.ConfigureMethodCall(method);

            // 4. run the method on the proxy
            proxy.FirstTestClass("Argument", 15);

            // 5. get the channel to which the captured data is produced
            var channel = (IDataChannel)Provider.GetRequiredService(
                typeof(IDataChannel<>).MakeGenericType(dataFactoryMap.TargetDataType));

            // 6. consume the capture from the channel
            var consumedData = channel.ConsumeDelegate("DataStore With Interception");

            // 7. Use mapping to present data
            object?[] result = dataFactoryMap.DataPresenter(consumedData!);
            
            //verify
            Assert.Equal(callArgument, result);
        }

        [Fact]
        public void TestMethodPayloadRecordEquivalence()
        {

            var method1 = typeof(IDummyService).GetMethod(nameof(IDummyService.FirstTestClass))!;
            var method2 = typeof(IDummyService).GetMethod(nameof(IDummyService.FirstTestClassPermuted))!;
            var method3 = typeof(IDummyService).GetMethod(nameof(IDummyService.SecondTestClass))!;
            
            var nameService = Provider.GetRequiredService<INameService>();
            var dataStore = Provider.GetRequiredService<IDataStoreService>();

            var methodName1 = nameService.CreateArgumentPermutationClassName(method1);
            var methodName2 = nameService.CreateArgumentPermutationClassName(method2);
            var methodName3 = nameService.CreateArgumentPermutationClassName(method3);

            var mapping1 = dataStore.ConfigureMethodCall(method1)!;
            var mapping2 = dataStore.ConfigureMethodCall(method2)!;
            var mapping3 = dataStore.ConfigureMethodCall(method3)!;
            Assert.Equal(mapping1.TargetDataType, mapping2.TargetDataType);
            Assert.NotEqual(mapping1.TargetDataType, mapping3.TargetDataType);
            
        }
        [Fact]
        public void TestInterceptionsWithSharedData()
        {
            // test data
            var method1 = typeof(IDummyService).GetMethod(nameof(IDummyService.FirstTestClass));

            object?[] callArgument1 = ["Argument", 15];

            var method2 = typeof(IDummyService).GetMethod(nameof(IDummyService.FirstTestClassPermuted));

            object?[] callArgument2 = [25, "Fullname"];

            // setup fixture

            // 1. acquire a proxy 
            var proxyGenerator = Provider.GetRequiredService<IPurposeProxyGenerator>();
            var dummyService = new DummyService();
            var proxy = proxyGenerator.Generate<IDummyService>(dummyService);

            // 2. acquire sut
            var dataService = Provider.GetRequiredService<IDataStoreService>();

            // run test
            // 3. configure method to prepare for its interception
            MethodToDataFactoryMapping dataFactoryMap1 = dataService
                .ConfigureMethodCall(method1);

            // 4. configure an other method with the permutation of the same
            // data
            MethodToDataFactoryMapping dataFactoryMap2 = dataService
                .ConfigureMethodCall(method2);

            // 5. call the methods on the proxy expecting the captured data
            // will be routed to the same channel because the same recotd type
            // is used 
            proxy.FirstTestClass("Argument", 15);
            proxy.FirstTestClassPermuted(25, "Fullname");

            // 6. get the channel to which the captured data are produced
            var channel = (IDataChannel)Provider.GetRequiredService(
                typeof(IDataChannel<>).MakeGenericType(dataFactoryMap1.TargetDataType));

            // 7. consume the capture from the channel
            var consumedData1 = channel.ConsumeDelegate("DataStore From Method1");
            var consumedData2 = channel.ConsumeDelegate("DataStore From Method2");

            // 8. Use mapping to present data
            object?[] result1 = dataFactoryMap1.DataPresenter(consumedData1!);

            // 9. different presentation for different permutation
            object?[] result2 = dataFactoryMap2.DataPresenter(consumedData2!);
            
            //verify
            Assert.Equal(callArgument1, result1);
            Assert.Equal(callArgument2, result2);
        }
    }
}
