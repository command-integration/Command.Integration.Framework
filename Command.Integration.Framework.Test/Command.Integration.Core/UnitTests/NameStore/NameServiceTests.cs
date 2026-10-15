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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Data;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.NameService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using MvalidationTest.TestSetup;
using System.Linq.Expressions;
using NameStoreMockFactory = MvalidationTest.TestSetup.MockFactory;


namespace MvalidationTest.Command.Integration.Core.UnitTests.Store
{
    public class NameServiceTestFixture
        : TestFixtureBase
    {
        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddCoreNameStoreServices();
            services.AddScoped<IMockFactory,NameStoreMockFactory>();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
            services.Replace(ServiceDescriptor.Scoped(_ => new Mock<INameStoreContext>().Object));
            services.Replace(ServiceDescriptor.Scoped(_ => new Mock<ITypeNameCreator>().Object));
            services.Replace(ServiceDescriptor.Scoped(_ => new Mock<IMethodCallNameCreator>().Object));
            services.Replace(ServiceDescriptor.Scoped(_ => new Mock<IDataTypeFactoryFinder>().Object));
        }
    }

    interface TestInterface
        : IState
    {
        AnotherTestInterface TestMethod(string name, DateTime dateofBirth);
    } 

    interface AnotherTestInterface
        :IState
    {
        void TestMethod<TData>(string name, TData data);
        TestInterface TestMethod(string name);
    }

    public class NameServiceTests(NameServiceTestFixture fixture) : IClassFixture<NameServiceTestFixture>
    {
        private readonly IServiceProvider _provider = fixture.ServiceProvider;

        [Fact]
        public void TestCreateTypeName()
        {
            //test data
            Type stringType = typeof(string);
            var expected = "String";
            
            // setup fixture
            // 1. configure the mock name-store-context service
            var context =_provider.GetRequiredService<INameStoreContext>();
            Mock.Get(context).Setup(m=>m.GetTypeNameCreator())
                .Returns(_provider.GetRequiredService<ITypeNameCreator>());

            // 2. configure the mock type-name-creator service
            var mockTypeNameCreator = _provider.GetRequiredService<ITypeNameCreator>();
            Mock.Get(mockTypeNameCreator).Setup(m => m.CreateTypeName(
                It.IsAny<INameStoreContext>(),
                It.IsAny<Type>())).Returns(expected);

            // 3. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 4. run test
            var result = nameService.CreateName(stringType);

            // 5. verify
            Assert.Equal(expected, result);
        }

        [Fact]
        public void TestCreateUniqueInNameSpaceTypeName()
        {
            //test data
            Type moqMockFactory = typeof(Moq.MockFactory);
            Type testSetupMockFactory = typeof(MvalidationTest.TestSetup.MockFactory);

            string moqMockFactoryName = "MockFactory";
            string testSetupMockFactoryName = "MvalidationTestMockFactory";

            // setup fixture
            // 1. configure the mock name-store-context service
            var context = _provider.GetRequiredService<INameStoreContext>();
            Mock.Get(context).Setup(m => m.GetTypeNameCreator())
                .Returns(_provider.GetRequiredService<ITypeNameCreator>());

            // 2. configure the mock type-name-creator service
            var mockTypeNameCreator = _provider.GetRequiredService<ITypeNameCreator>();
            Mock.Get(mockTypeNameCreator).Setup(m => m.CreateTypeName(
                It.IsAny<INameStoreContext>(),
                It.IsAny<Type>())).Returns(
                    (INameStoreContext _, Type type) =>
                    {
                        if (type == typeof(Moq.MockFactory))
                        {
                            return moqMockFactoryName;
                        }
                        return testSetupMockFactoryName;
                    }
                );

            // 3. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 4. run test
            var moqMockFactoryNameResult = nameService.CreateName(moqMockFactory);
            var testSetupMockFactoryNameResult = nameService.CreateName(testSetupMockFactory);

            // 5. verify
            Assert.Equal(moqMockFactoryName, moqMockFactoryNameResult);
            Assert.Equal(testSetupMockFactoryName, testSetupMockFactoryNameResult);
        }

        [Fact]
        public void TestCreateUniqueGenericTypeName()
        {
            //test data
            Type action = typeof(Action);
            Type openT1T2Action = typeof(Action<,>);
            Type openT1Action = typeof(Action<>);
            Type closedIntStringAction = typeof(Action<int, string>);
            Type closedDoubleDateTimeAction = typeof(Action<double, DateTime>);
            string expectedActionName ="Action";
            string expectedOpenT1ActionName = "SystemAction";
            string expectedOpenT1T2ActionName = "T1Action";
            string expectedClosedIntStringActionName = "Int32Action";
            string expectedClosedDoubleDateTimeActionName = "DateTimeAction";

            // 1. configure the mock name-store-context service
            var context = _provider.GetRequiredService<INameStoreContext>();
            Mock.Get(context).Setup(m => m.GetTypeNameCreator())
                .Returns(_provider.GetRequiredService<ITypeNameCreator>());

            // 2. configure the mock type-name-creator service
            var mockTypeNameCreator = _provider.GetRequiredService<ITypeNameCreator>();
            Mock.Get(mockTypeNameCreator).Setup(m => m.CreateTypeName(
                It.IsAny<INameStoreContext>(),
                It.IsAny<Type>())).Returns(
                    (INameStoreContext _, Type type) =>
                    {
                        if (type == action)
                            return expectedActionName;
                        if (type == openT1Action)
                            return expectedOpenT1ActionName;
                        if(type == openT1T2Action)
                            return expectedOpenT1T2ActionName;
                        if(type == closedIntStringAction)
                            return expectedClosedIntStringActionName;
                        return expectedClosedDoubleDateTimeActionName;
                    }
                );

            // 3. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();
            
            // 4. run test
            var actionName = nameService.CreateName(action);
            var openT1ActionName = nameService.CreateName(openT1Action);
            var openT1T2ActionName = nameService.CreateName(openT1T2Action);
            var closedIntStringActionName = nameService.CreateName(closedIntStringAction);
            var closedDoubleDateTimeActionName = nameService.CreateName(
                closedDoubleDateTimeAction);

            // 5. verify
            Assert.Equal(expectedActionName,actionName);
            Assert.Equal(expectedOpenT1ActionName,openT1ActionName);
            Assert.Equal(expectedOpenT1T2ActionName, openT1T2ActionName);
            Assert.Equal(expectedClosedIntStringActionName, closedIntStringActionName);
            Assert.Equal(expectedClosedDoubleDateTimeActionName, closedDoubleDateTimeActionName);
        }

        [Fact]
        public void TestCreateMethodCallName()
        {
            // test data
            var testMethod = ((Expression<Func<TestInterface, Func<string,DateTime,AnotherTestInterface>>>)
                (i => i.TestMethod)).SelectMethodExpression();

            // test fixture
            // 1. configure the mock name-store-context service
            var context = _provider.GetRequiredService<INameStoreContext>();
            Mock.Get(context).Setup(m => m.GetMethodCallNameCreator())
                .Returns(_provider.GetRequiredService<IMethodCallNameCreator>());

            // 2. configure the mock method-call-name-creator service
            var methodNameCreator = _provider.GetRequiredService<IMethodCallNameCreator>();
            Mock.Get(methodNameCreator).Setup(m => m.CreateMethodCallName(
                It.IsAny<INameStoreContext>(), It.IsAny<MethodCallExpression>()))
                .Returns((INameStoreContext _, MethodCallExpression call) 
                    => {
                        return call.Method.Name;
                    });

            // 3. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 4. run test
            var result = nameService.CreateName(testMethod);

            // 5. verify
            Assert.Equal(testMethod.Method.Name, result);
        }

        [Fact]
        public void TestCreateUniqueMethodCallName()
        {
            // test data
            var testMethod1 = ((Expression<Func<TestInterface, Func<string,DateTime,AnotherTestInterface>>>)
                (i => i.TestMethod)).SelectMethodExpression();
            var expectedName1 = testMethod1.Method.Name;

            var testMethod2 = ((Expression<Func<AnotherTestInterface, Action<string,DateTime>>>)
                (i  => i.TestMethod)).SelectMethodExpression();
            var expectedName2 = $"AnotherTestInterface{testMethod2.Method.Name}";

            // test fixture
            // 1. configure the mock name-store-context service
            var context = _provider.GetRequiredService<INameStoreContext>();
            Mock.Get(context).Setup(m => m.GetMethodCallNameCreator())
                .Returns(_provider.GetRequiredService<IMethodCallNameCreator>());


            // 2. configure the mock method-call-name-creator service
            var methodNameCreator = _provider.GetRequiredService<IMethodCallNameCreator>();
            Mock.Get(methodNameCreator).Setup(m => m.CreateMethodCallName(
                It.IsAny<INameStoreContext>(), It.IsAny<MethodCallExpression>()))
                .Returns((INameStoreContext _, MethodCallExpression call)
                    =>
                {
                    if (call == testMethod1)
                        return expectedName1;
                    return expectedName2;
                });

            // 3. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();
            
            // 4. run test
            var result1 = nameService.CreateName(testMethod1);
            var result2 = nameService.CreateName(testMethod2);

            // 5. verify
            Assert.Equal(expectedName1, result1);
            Assert.Equal(expectedName2, result2);

        }
    }
}
