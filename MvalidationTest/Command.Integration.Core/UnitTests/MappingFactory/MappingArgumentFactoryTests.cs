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


using Microsoft.Extensions.DependencyInjection;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.Mapper.MappingFactory;
using Command.Integration.Core.Bridge;
using Command.Integration.Core.NameService;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Test.Command.Integration.Core.UnitTests.MappingFactory
{
    public class MappingArgumentFactoryTestFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public MappingArgumentFactoryTestFixture() 
        {
            Services.AddCoreDataContextServices();
            Services.AddCoreNameStoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreMappingFactoryServices();
        }
    }
    public class MappingArgumentFactoryTests
        : IClassFixture<MappingArgumentFactoryTestFixture>, IDisposable
    {

        private readonly ServiceProvider _testRootProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _testRootProvider.Dispose();
            _testScope.Dispose();
        }

        protected IServiceProvider Provider => _testScope.ServiceProvider;

        public MappingArgumentFactoryTests(MappingArgumentFactoryTestFixture fixture)
        {
            _testRootProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true
                });
            _testScope = _testRootProvider.CreateScope();
        }

        [Fact]
        public void TestDelegateSelectionStep()
        {
            // test data
            var delegateSelector = (Expression<Func<ITestMappingTarget,Func<string, int, string>>>)(s => s.Generate);
            var expectedMethod = delegateSelector.SelectMethodExpression().Method;
            var delegateType = typeof(Func<string, int, string>);
            var nameService = Provider.GetRequiredService<INameService>();
            var delegateName = nameService.CreateName(delegateType);

            // test fixture
            //  1. obtain the sut
            var executor = Provider.GetRequiredService<IDelegateExecutor<Func<string, int, string>>>();

            //  2. associated context
            var context = Provider.GetRequiredService<IMappingFactoryContext>();


            //  3. select delegate
            executor.Select(delegateSelector);

            //  3. verify
            var methodExtracted = context.GetMethod(delegateType, delegateName);
            Assert.Equal(expectedMethod, methodExtracted);
        }

        [Fact]
        public void TestMapping()
        {
            // test data
            var srcInstance = new TestSource("SomeName", "somename@domain.com");
            var msgInstance = new TestMessage(DateTime.Now, "This is greetings");
            object[] expectedResult = [srcInstance.Name,msgInstance.Content];

            //  1. obtain the sut
            IInvocationArgumentMapper<TestTarget> mapper = Provider.GetRequiredService<
                IInvocationArgumentMapper<TestTarget>>();

            //  2. CreateMapping
            object?[] actualResult = mapper.Map<TestSource, string>(
                (TestTarget t) => t.Receipient, (TestSource s) => s.Name
            ).Map<TestMessage, string>(
                    (TestTarget t) => t.Message, (TestMessage m) => m.Content
            ).CreateArguments(                
                (string.Empty, typeof(string),srcInstance),
                (string.Empty, typeof(string),msgInstance));

            //  3. verify
            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void TestMappingWithArray()
        {
            // test data
            var srcInstance = new TestUsers([12,13]);
            var msgInstance = new TestMessage(DateTime.Now, "This is greetings");
            object[] expectedResult = [srcInstance.UserIds[0], msgInstance.Content];

            //  1. obtain the sut
            IInvocationArgumentMapper<TestArraySourcedTarget> mapper = Provider.GetRequiredService<
                IInvocationArgumentMapper<TestArraySourcedTarget>>();

            //  2. CreateMapping
            object?[] actualResult = mapper.Map(
                (TestArraySourcedTarget t) => t.ReceipientId, (TestUsers s) => s.UserIds[0]
            ).Map<TestMessage, string>(
                    (TestArraySourcedTarget t) => t.Message, (TestMessage m) => m.Content
            ).CreateArguments(
                (string.Empty, typeof(int), srcInstance),
                (string.Empty, typeof(string), msgInstance));

            //  3. verify
            Assert.Equal(expectedResult, actualResult);
        }
        [Fact]
        public void TestCreate()
        {
            // test data
            var testSourceInstance = new TestSource("Name", "name@domain.com");
            var testUserInstance = new TestUser(12);
            var mappingTargetInstance = new TestMappingTarget();
            var expected = $"{testSourceInstance.Name}-{testUserInstance.UserId}";
            // test fixture
            //  1. obtain sut
            var creator = Provider.GetRequiredService<IDelegateExecutor<Func<string, int, string>>>();

            //  2. select delegate
            creator.Select<TestMappingTarget>(t => t.Generate);

            //  3. map its arguments
            creator.Map<string, TestSource>("name", s => s.Name);
            creator.Map<int, TestUser>("id", u => u.UserId);

            //  4. execute
            var result = creator.Create(mappingTargetInstance,("name", typeof(string), testSourceInstance),
                ("id", typeof(int), testUserInstance));

            // 5. verify
            Assert.IsType<string>(result);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void TestDelegateMapping() 
        {
            // test data
            Func<object,object> expectedFunction = (object src) => 
            {
                return (object argument) =>
                {
                    ((TestHandlerSource)src).Handle(
                        ((TestHandlerSource)src).Convert(
                            (string)argument));
                };
            };

            //test fixture
            //  1. obtain the sut
            IDelegateExecutor<Action<string>> executor = Provider.GetRequiredService<
                IDelegateExecutor<Action<string>>>();

            //  2. obtain the context where the mapping is stored
            IMappingFactoryContext context = Provider.GetRequiredService<
                IMappingFactoryContext>();

            //  3. also the name servie to create the argumentTypeName
            INameService nameService = Provider.GetRequiredService<INameService>();
            
            // run test
            //  4. CreateMapping
            executor.Map<string,TestHandlerSource,int>(
                "targetHandler",t=>t.Handle);

            //  verify
            //  5. fetch the resulting mapping function
            var argumentTypeName = nameService.CreateName(typeof(Action<string>));
            var mappingFunction = context.GetMappingFunction(
                typeof(TestHandlerSource), "targetHandler")!;

            // comparing by the result they produce on the same input
            // for the purpose we will use different sources
            var srcInstanceExpected = new TestHandlerSource();
            var srcInstanceActual = new TestHandlerSource();
            var expectedDelegate = (Action<string>)expectedFunction(srcInstanceExpected);
            var actualDelegate = (Action<string>)mappingFunction(srcInstanceActual);

            expectedDelegate("123456789012");
            var expectedResult = srcInstanceExpected.Length;

            actualDelegate("123456789012");
            var actualResult = srcInstanceActual.Length;

            Assert.Equal(expectedResult, actualResult);
        }
    }

    public record TestSource(string Name, string Email);
    public record TestMessage(DateTime ReceiptTime, string Content);
    public record TestUser(int UserId);
    public record TestUsers(int[] UserIds);

    public class TestTarget
    {
        public string Receipient {  get; set; }
        public string Message { get; set; }
    }

    public class TestArraySourcedTarget
    {
        public int ReceipientId { get; set; }
        public string Message { get; set; }
    }

    public class TestHandlerSource
        : IDelegateSource<string, int>
    {
        public int Length { get; private set; }
        public int Convert(string delegateParameter)
        {
            return delegateParameter?.Length ?? 0;
        }

        public void Handle(int methodCall)
        {
            Length = methodCall;
        }
    }
    public interface ITestMappingTarget
        : IState
    {
        public string Generate(string name, int id);

        public ITestMappingTarget ConfigureHandler(Action<string> targetHandler);
    }

    public class TestMappingTarget
        : ITestMappingTarget
    {
        public Action<string>? Handler { get; private set; } = null;
        public ITestMappingTarget ConfigureHandler(Action<string> targetHandler)
        {
            Handler = targetHandler;
            return this;
        }

        public void End()
        {
        }

        public string Generate(string name, int id)
        {
            return $"{name}-{id}";
        }
    }
}
