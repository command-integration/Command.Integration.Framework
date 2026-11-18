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
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Utility;
using Command.Integration.Framework.Test.TestSetup;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Linq.Expressions;
using Xunit.Abstractions;
using Xunit.Sdk;


namespace Command.Integration.Framework.Test.Command.Integration.Core.UnitTests.NameStore
{
    public class NameServiceTestFixture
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
            var expected = $"String_{
                NameServiceHelpers.GetFingerPrintHash(
                    [typeof(string).AssemblyQualifiedName ?? string.Empty])[0..16]}";
            
            // setup fixture
            // 3. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 4. run test
            var result = nameService.CreateName(stringType);

            // 5. verify
            Assert.Equal(expected, result);
        }

        [Fact]
        public void TestCreateUniqueGenericTypeName()
        {
            //test data
            Type action = typeof(Action);
            string[] actionFingerprint = [
                action.AssemblyQualifiedName ?? action.Name];
            Type openT1Action = typeof(Action<>);
            string[] openT1ActionFingerprint = [
                openT1Action.AssemblyQualifiedName ?? openT1Action.Name];
            Type openT1T2Action = typeof(Action<,>);
            string[] openT1T2ActionFingerprint = [
                openT1T2Action.AssemblyQualifiedName ?? openT1T2Action.Name];
            Type closedIntStringAction = typeof(Action<int, string>);
            string[] closedIntStringActionFingerprint = [
                closedIntStringAction.AssemblyQualifiedName ?? closedIntStringAction.Name];
            Type closedDoubleDateTimeAction = typeof(Action<double, DateTime>);
            string[] closedDoubleDateTimeActionFingerprint = [
                closedDoubleDateTimeAction.AssemblyQualifiedName ?? closedDoubleDateTimeAction.Name];
            
            string expectedActionName = $"{action.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(actionFingerprint)[..16]}";
            string expectedOpenT1ActionName = $"{openT1Action.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(openT1ActionFingerprint)[..16]}";
            string expectedOpenT1T2ActionName = $"{openT1T2Action.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(openT1T2ActionFingerprint)[..16]}";
            string expectedClosedIntStringActionName = $"{closedIntStringAction.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(closedIntStringActionFingerprint)[..16]}";
            string expectedClosedDoubleDateTimeActionName = $"{closedDoubleDateTimeAction.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(closedDoubleDateTimeActionFingerprint)[..16]}";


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
            Assert.Equal(expectedActionName,actionName);
            Assert.Equal(expectedOpenT1ActionName,openT1ActionName);
            Assert.Equal(expectedOpenT1T2ActionName, openT1T2ActionName);
            Assert.Equal(expectedClosedIntStringActionName, closedIntStringActionName);
            Assert.Equal(expectedClosedDoubleDateTimeActionName, closedDoubleDateTimeActionName);
            Assert.NotEqual(actionName, openT1ActionName);
            Assert.NotEqual(actionName,openT1T2ActionName);
            Assert.NotEqual(actionName, closedIntStringActionName);
            Assert.NotEqual(actionName, closedDoubleDateTimeActionName);
            Assert.NotEqual(openT1ActionName, openT1T2ActionName);
            Assert.NotEqual(openT1ActionName, closedIntStringActionName);
            Assert.NotEqual(openT1ActionName, closedDoubleDateTimeActionName);
            Assert.NotEqual(openT1T2ActionName, closedIntStringActionName);
            Assert.NotEqual(openT1T2ActionName, closedDoubleDateTimeActionName);
            Assert.NotEqual(closedIntStringActionName, closedDoubleDateTimeActionName);
        }

        [Fact]
        public void TestCreateMethodCallName()
        {
            // test data
            var testMethod = ((Expression<Func<TestInterface, Func<string,DateTime,AnotherTestInterface>>>)
                (i => i.TestMethod)).SelectMethodExpression();
            IEnumerable<string> testMethodSignature = ((IEnumerable<string>)[
                testMethod.Object!.Type.AssemblyQualifiedName ?? testMethod.Object!.Type.Name,
                ..NameServiceHelpers.GetArgumentList(testMethod.Method),
                ..NameServiceHelpers.GetGenericArguments(testMethod.Method)
            ]).Order();
            var expectedTestMethodName = $"{testMethod.Method.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(testMethodSignature)[0..16]}";

            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();

            // 2. run test
            var actualName = nameService.CreateName(testMethod);

            // 5. verify
            Assert.Equal(expectedTestMethodName, actualName);
        }

        [Fact]
        public void TestCreateUniqueMethodCallName()
        {
            // test data
            var testMethod1 = ((Expression<Func<TestInterface, Func<string,DateTime,AnotherTestInterface>>>)
                (i => i.TestMethod)).SelectMethodExpression();
            IEnumerable<string> testMethod1Signature = ((IEnumerable<string>)[
                testMethod1.Object!.Type.AssemblyQualifiedName ?? testMethod1.Object!.Type.Name,
                ..NameServiceHelpers.GetArgumentList(testMethod1.Method),
                ..NameServiceHelpers.GetGenericArguments(testMethod1.Method)
            ]).Order();
            var expectedName1 = $"{testMethod1.Method.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(testMethod1Signature)[0..16]}";

            var testMethod2 = ((Expression<Func<AnotherTestInterface, Action<string,DateTime>>>)
                (i  => i.TestMethod)).SelectMethodExpression();
            IEnumerable<string> testMethod2Signature = ((IEnumerable<string>)[
                testMethod2.Object!.Type.AssemblyQualifiedName ?? testMethod2.Object!.Type.Name,
                ..NameServiceHelpers.GetArgumentList(testMethod2.Method),
                ..NameServiceHelpers.GetGenericArguments(testMethod2.Method)
            ]).Order();
            var expectedName2 = $"{testMethod1.Method.Name}_" +
                $"{NameServiceHelpers.GetFingerPrintHash(testMethod2Signature)[0..16]}";

            // test fixture
            // 1. obtaining the sut
            var nameService = _provider.GetRequiredService<INameService>();
            
            // 2. run test
            var actualMethodName1 = nameService.CreateName(testMethod1);
            var actualMethodName2 = nameService.CreateName(testMethod2);

            // 3. verify
            Assert.Equal(expectedName1, actualMethodName1);
            Assert.Equal(expectedName2, actualMethodName2);
            Assert.NotEqual(expectedName1, expectedName2);
        }
    }
}
