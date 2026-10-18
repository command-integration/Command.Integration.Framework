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


using Command.Integration.Core.Utility;
using Command.Integration.Core.Extensions;
using Microsoft.Extensions.DependencyInjection;
using MvalidationTest.TestSetup;
using Command.Integration.Core.Data;
using Command.Integration.Core.Proxy;
using MvalidationTest.Command.Integration.Core;
using Command.Integration.Environment.Extensions;
using Command.Integration.Validation.Extensions;

namespace Command.Integration.Framework.Test.Command.Integration.Core.IntegrationTests
{

    public class InterceptionTestFixture : TestFixtureBase
    {

        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddCoreNameStoreServices();
            services.AddCoreDataContextServices();
            services.AddCoreDataStoreServices();
            services.AddCoreProxyServices();
            services.AddTransient<IUserRegister, UserRegister>();
            services.AddValidationEnvironment();
            services.AddExceptionalConditionServices();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
        }
    }

    public class UserRegisterTestService(
        InterceptionTestFixture fixture)
        : IClassFixture<InterceptionTestFixture>
    {
        IServiceProvider Provider => fixture.ServiceProvider;

        // plan - compel the system to generate a proxy object, which leads
        // the generation of data classes handling calls from the proxy,
        // the  proxy-store is responsible for generating proxies
        // test case steps
        // 1. acquire the IProxyStore service
        // 2. call the CreateProxy<TService>(service, InterceptionType)
        //    to obtain the proxy.
        //    - InterceptionType defaults to  DataFlow (the only type the core
        //      provides out of the box
        // 3. call a method in the TService object on the proxy
        //    - The proxy obtained is designed to mimic a TService object
        // 4. acquire the IDataTypeStore service
        //    - IDataTypeStore knows which dynamic record type is used to capture
        //      data from the intercepted method call
        // 5. acquire a IDataConsumer<TData> (or IDataConsumer<TData> and
        //    IDataConsumer<TResult>) objects
        //    - when a call is intercepted the method's argument list is captured
        //      and passed onto IActionCommand<TData> or IFunction<TResult,TData>
        //      data services, depending on whether the method is an Action or a Func
        //      delegate
        //    - action-command and function then push the data to data channels using
        //      IDataSource<TData> services
        //    - IDataConsumer services are attached to the other end of the data channels
        //      and can be used to extract the data available in the channel
        [Fact]
        public void testDynamicRecordGeneration()
        {
            // test data
            int id = 1;
            string name = "Aschalew";
            string email = "aschalew@gmail.com";
         
            // setup fixture

            // 1. acquire data-type-store where storage of interception data is 
            // managed
            var dataTypeStore = Provider.GetRequiredService<IDataStoreService>();
            var method = typeof(IUserRegister).GetMethod(nameof(IUserRegister.Register));

            // 2. acquire sut
            var proxyGenerator = Provider.GetRequiredService<IPurposeProxyGenerator>();
            var userRegister = Provider.GetRequiredService<IUserRegister>();
            var proxy = proxyGenerator.Generate<IUserRegister>(userRegister);

            // run test case
            // 3. invoke the Register method of 
            proxy.Register(email, id, name);


            // 4. get data channel to which intercepted data was dispatched
            var channel = dataTypeStore.GetChannel(method);

            // 5. consume to fetch the last interception data
            var data = channel!.ConsumeDelegate("Basic Interception Test");
           
            // 6. using a presentation utility for the dynamically generated record
            // because there is no static (compile time) way we can access. Reflection
            // is the only option
            var actual = InterceptionDataPresentationHelper.InterceptedData(data!);

            Assert.Equal(id, actual.Id);
            Assert.Equal(name, actual.Name);
            Assert.Equal(email, actual.Email);
        }
    }
}
