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


using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Utility;
using Command.Integration.Framework.Test.Command.Integration.Core.UnitTests.NameStore;
using Command.Integration.Framework.Test.TestSetup;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Test.Command.Integration.Core.IntegrationTests
{
    public class NameServiceTestsFixture
        : TestFixtureBase
    {
        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddIntegrationCoreServices();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
            
        }
    }

    record Record(string Name, DateTime DateofBirth);
    class TestMethodClass
    {
        public void NoArgMethod1() { }
        public void NoArgMethod2() { }

        public DateTime WithArgs1(int day, string month, decimal hour) { return DateTime.Now;  }
        public long WithArgs2(int day, string month, decimal hour) { return DateTime.Now.Ticks; }
    }
    public class NameServiceTests(NameServiceTestsFixture fixture) : IClassFixture<NameServiceTestsFixture>
    {
        private readonly IServiceProvider _provider = fixture.ServiceProvider;

        [Fact]
        public void TestCreateTypeName()
        {
            //test data
            Type stringType = typeof(string);
            string hash = NameServiceHelpers.GetFingerPrintHash(
                [stringType.AssemblyQualifiedName!])[..16];
            var expected = $"{stringType.Name}_{hash}";

            // setup fixture
            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 2. run test
            var result = nameService.CreateName(stringType);

            // 3. verify
            Assert.Equal(expected, result);
        }


        [Fact]
        public void TestCreateUniqueInNameSpaceTypeName()
        {
            //test data
            Type moqMockFactory = typeof(Moq.MockFactory);
            Type testSetupMockFactory = typeof(MockFactory);

            var moqMockFactoryHash = NameServiceHelpers.GetFingerPrintHash(
                [moqMockFactory.AssemblyQualifiedName!])[..16];
            var testSetupMockFactoryHash = NameServiceHelpers.GetFingerPrintHash(
                [testSetupMockFactory.AssemblyQualifiedName!])[..16];

            string expectedMoqMockFactoryName = $"{moqMockFactory.Name}_{moqMockFactoryHash}";
            string expectedTestSetupMockFactoryName = $"{testSetupMockFactory.Name}_{testSetupMockFactoryHash}";

            // setup fixture
            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 2. run test
            var moqMockFactoryNameResult = nameService.CreateName(moqMockFactory);
            var testSetupMockFactoryNameResult = nameService.CreateName(testSetupMockFactory);

            // 3. verify
            Assert.Equal(expectedMoqMockFactoryName, moqMockFactoryNameResult);
            Assert.Equal(expectedTestSetupMockFactoryName, testSetupMockFactoryNameResult);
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
            string actionHash = NameServiceHelpers.GetFingerPrintHash([
                action.AssemblyQualifiedName!])[..16];
            string expectedActionName = $"{action.Name}_{actionHash}";
            string openT1ActionHash = NameServiceHelpers.GetFingerPrintHash([
                openT1Action.AssemblyQualifiedName!])[..16];
            string expectedOpenT1ActionName = $"{openT1Action.Name}_{openT1ActionHash}";
            string openT1T2ActionHash = NameServiceHelpers.GetFingerPrintHash([
                openT1T2Action.AssemblyQualifiedName!])[..16];
            string expectedOpenT1T2ActionName = $"{openT1T2Action.Name}_{openT1T2ActionHash}";
            string closedIntStringActionHash = NameServiceHelpers.GetFingerPrintHash([
                closedIntStringAction.AssemblyQualifiedName!])[..16];
            string expectedClosedIntStringActionName = $"{closedIntStringAction.Name}_{closedIntStringActionHash}";
            string closedDoubleDateTimeActionHash = NameServiceHelpers.GetFingerPrintHash([
                closedDoubleDateTimeAction.AssemblyQualifiedName!])[..16];
            string expectedClosedDoubleDateTimeActionName = $"{closedDoubleDateTimeAction.Name}_{closedDoubleDateTimeActionHash}";

            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 2. run test
            var actionName = nameService.CreateName(action);
            var openT1ActionName = nameService.CreateName(openT1Action);
            var openT1T2ActionName = nameService.CreateName(openT1T2Action);
            var closedIntStringActionName = nameService.CreateName(closedIntStringAction);
            var closedDoubleDateTimeActionName = nameService.CreateName(
                closedDoubleDateTimeAction);

            // 3. verify
            Assert.Equal(expectedActionName, actionName);
            Assert.Equal(expectedOpenT1ActionName, openT1ActionName);
            Assert.Equal(expectedOpenT1T2ActionName, openT1T2ActionName);
            Assert.Equal(expectedClosedIntStringActionName, closedIntStringActionName);
            Assert.Equal(expectedClosedDoubleDateTimeActionName, closedDoubleDateTimeActionName);
        }

        [Fact]
        public void TestCreateMethodCallName()
        {
            // test data
            var testMethod = ((Expression<Func<TestInterface, Func<string, DateTime, AnotherTestInterface>>>)
                (i => i.TestMethod)).SelectMethodExpression();
            IEnumerable<string> testMethodFingerPrint = [
                typeof(TestInterface).AssemblyQualifiedName!,
                ..NameServiceHelpers.GetArgumentList(testMethod.Method),
                ..NameServiceHelpers.GetGenericArguments(testMethod.Method)];
            var testMethodHash = NameServiceHelpers.GetFingerPrintHash([..
                testMethodFingerPrint.Order()])[..16];
            var expectedTestMethodName = $"{testMethod.Method.Name}_{testMethodHash}"; 

            // test fixture
            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 2. run test
            var result = nameService.CreateName(testMethod);

            // 3. verify
            Assert.Equal(expectedTestMethodName, result);
        }

        [Fact]
        public void TestCreateUniqueMethodCallName()
        {
            // test data
            var testMethod1 = ((Expression<Func<TestInterface, Func<string, DateTime, AnotherTestInterface>>>)
                (i => i.TestMethod)).SelectMethodExpression();
            IEnumerable<string> testMethodFingerPrint = [
                typeof(TestInterface).AssemblyQualifiedName!,
                ..NameServiceHelpers.GetArgumentList(testMethod1.Method),
                ..NameServiceHelpers.GetGenericArguments(testMethod1.Method)
            ];
            var testMethod1Hash = NameServiceHelpers.GetFingerPrintHash([..
                testMethodFingerPrint.Order()])[..16];
            var expectedName1 = $"{testMethod1.Method.Name}_{testMethod1Hash}";

            var testMethod2 = ((Expression<Func<AnotherTestInterface, Action<string, DateTime>>>)
                (i => i.TestMethod)).SelectMethodExpression();
            IEnumerable<string> testMethod2Fingerprint = [
                typeof(AnotherTestInterface).AssemblyQualifiedName!,
                 ..NameServiceHelpers.GetArgumentList(testMethod2.Method),
                 ..NameServiceHelpers.GetGenericArguments(testMethod2.Method)];
            var testMethod2Hash = NameServiceHelpers.GetFingerPrintHash([..
                testMethod2Fingerprint.Order()])[..16];
            var expectedName2 = $"{testMethod2.Method.Name}_{testMethod2Hash}";

            // test fixture
            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 2. run test
            var result1 = nameService.CreateName(testMethod1);
            var result2 = nameService.CreateName(testMethod2);

            // 3. verify
            Assert.Equal(expectedName1, result1);
            Assert.Equal(expectedName2, result2);
        }

        [Fact]
        public void TestMethodsThatDifferOnlyByNam()
        {
            var testActionMethod1 = ((Expression<Func<TestMethodClass, Action>>)
                (t=>t.NoArgMethod1)).SelectMethodExpression();
            var testActionMethod2 = ((Expression<Func<TestMethodClass, Action>>)
                (t => t.NoArgMethod2)).SelectMethodExpression();

            var testFuncMethod1 = ((Expression<Func<TestMethodClass, Func<int, string, decimal, DateTime>>>)
                (t => t.WithArgs1)).SelectMethodExpression();
            var testFuncMethod2 = ((Expression<Func<TestMethodClass, Func<int, string, decimal, long>>>)
                (t => t.WithArgs2)).SelectMethodExpression();

            var nameService = _provider.GetRequiredService<INameService> ();

            var actionName1 = nameService.CreateName(testActionMethod1);
            var actionName2 = nameService.CreateName(testActionMethod2);

            var funcName1 = nameService.CreateName(testFuncMethod1);
            var funcName2 = nameService.CreateName(testFuncMethod2);

            Assert.NotEqual(actionName1, actionName2);
            Assert.NotEqual(funcName1, funcName2);
        }
    }
}
