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
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.Extensions;
using Microsoft.Extensions.DependencyInjection;



namespace Command.Integration.Framework.Test.Command.Integration.Core.UnitTests.Data
{
    public class TestTypeClass
    {
        public void ActionNoArgs() { }
        public int FuncNoArgs() { return default; }
        public void ActionWithIntArg(int id) { }
        public string FuncWithDate(DateTime date) { return nameof(DateTime); }
        public void ActionWithManyArgs(int id, DateTime birthDate, string name, string ocumpation) { }
        public void ActionWithManyArgsPermutation(string referee, DateTime hiredOn, string job, int years) { }
        public void ActionNoArgsSecond() { }
        public void ActionWithDate(DateTime retiresOn) { }
    }
    public class DataTypeFactoryFinderTestFixture
        : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();
        public DataTypeFactoryFinderTestFixture()
        {
            Services.AddCoreDataContextServices();
            Services.AddCoreDataStoreServices();
            Services.AddIntegrationCoreServices();
            Services.AddValidationEnvironment();
        }
    }

    public class DataTypeFactoryFinderTests
        : IClassFixture<DataTypeFactoryFinderTestFixture>, IDisposable
    {
        public void Dispose()
        {
            // Wipes the scoped services
            _testScope.Dispose();

            // Wipes the root container, destroying the "process-lifetime" singleton
            _testRootProvider.Dispose();
        }

        private readonly ServiceProvider _testRootProvider;
        private readonly IServiceScope _testScope;

        protected IServiceProvider Provider => _testScope.ServiceProvider;

        public DataTypeFactoryFinderTests(DataTypeFactoryFinderTestFixture fixture)
        {
            // 1. Build a completely isolated container root for THIS test
            _testRootProvider = fixture.Services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateScopes = true // Ensures your module's scope boundaries are strictly respected
            });

            // 2. Open the module's lifecycle scope for THIS test
            _testScope = _testRootProvider.CreateScope();

        }
        [Fact]
        public void TestActionNoArgs()
        {
            // test data
            var method1 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionNoArgs));
            var method2 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionNoArgsSecond));

            // fixture
            var context = Provider.GetRequiredService<IDataStoreContext>();
            // get generator
            var generator = context.GetDataTypeGenerator();

            // get sut
            var finder = context.GetDataTypeFactoryFinder();

            var primaryMap = generator.GenerateMap(context, method1);

            var success1 = finder.FindDataTypeFactory(context, method1, out var map1);

            var success2 = finder.FindDataTypeFactory(context, method2, out var map2);

            Assert.True(success1);
            Assert.True(success2);
            Assert.NotNull(map1);
            Assert.NotNull(map2);

            Assert.Equal(primaryMap.TargetDataType, map1.TargetDataType);
            Assert.Equal(primaryMap.TargetParameterNames, map1.TargetParameterNames);
            
            Assert.Equal(primaryMap.TargetDataType, map2.TargetDataType);
            Assert.Equal(primaryMap.TargetParameterNames, map2.TargetParameterNames);
        }

        [Fact]
        public void TestActionNoArgsWithArgs()
        {
            // test data
            var method1 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionNoArgs));
            var method2 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionWithIntArg));

            // fixture
            var context = Provider.GetRequiredService<IDataStoreContext>();
            // get generator
            var generator = context.GetDataTypeGenerator();

            // get sut
            var finder = context.GetDataTypeFactoryFinder();

            var primaryMap = generator.GenerateMap(context, method1);

            var success1 = finder.FindDataTypeFactory(context, method1, out var map1);

            var success2 = finder.FindDataTypeFactory(context, method2, out var map2);

            Assert.True(success1);
            Assert.False(success2);
            Assert.NotNull(map1);
            Assert.Null(map2);
            Assert.Equal(primaryMap.TargetDataType, map1.TargetDataType);
            Assert.Equal(primaryMap.TargetParameterNames, map1.TargetParameterNames);
        }

        [Fact]
        public void TestActionWithArgsNoArgs()
        {
            // test data
            var method1 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionWithIntArg));
            var method2 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionNoArgs));

            // fixture
            var context = Provider.GetRequiredService<IDataStoreContext>();
            // get generator
            var generator = context.GetDataTypeGenerator();

            // get sut
            var finder = context.GetDataTypeFactoryFinder();

            var primaryMap = generator.GenerateMap(context, method1);

            var success1 = finder.FindDataTypeFactory(context, method1, out var map1);

            var success2 = finder.FindDataTypeFactory(context, method2, out var map2);

            Assert.True(success1);
            Assert.False(success2);
            Assert.NotNull(map1);
            Assert.Null(map2);
            Assert.Equal(primaryMap.TargetDataType, map1.TargetDataType);
            Assert.Equal(primaryMap.TargetParameterNames, map1.TargetParameterNames);
        }
        [Fact]
        public void TestActionWithSameArgs()
        {
            // test data
            var method1 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.ActionWithDate));
            var method2 = typeof(TestTypeClass).GetMethod(nameof(TestTypeClass.FuncWithDate));

            // fixture
            var context = Provider.GetRequiredService<IDataStoreContext>();
            // get generator
            var generator = context.GetDataTypeGenerator();

            // get sut
            var finder = context.GetDataTypeFactoryFinder();

            var primaryMap = generator.GenerateMap(context, method1);

            var success1 = finder.FindDataTypeFactory(context, method1, out var map1);

            var success2 = finder.FindDataTypeFactory(context, method2, out var map2);

            Assert.True(success1);
            Assert.True(success2);
            Assert.NotNull(map1);
            Assert.NotNull(map2);
            Assert.Equal(primaryMap.TargetDataType, map1.TargetDataType);
            Assert.Equal(primaryMap.TargetParameterNames, map1.TargetParameterNames);
            Assert.Equal(primaryMap.TargetDataType, map2.TargetDataType);
            Assert.NotEqual(primaryMap.TargetParameterNames, map2.TargetParameterNames);
        }
    }
}
