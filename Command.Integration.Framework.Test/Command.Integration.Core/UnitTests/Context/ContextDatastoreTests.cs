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
using Command.Integration.Core.Context;
using Command.Integration.Framework.Test.TestSetup;

namespace Command.Integration.Framework.Test.Command.Integration.Core.UnitTests.Context
{
    public class ContextDatastoreTestFixture
       : TestFixtureBase
    {
        public override void Dispose()
        {
        }

        protected override void AddServices(ServiceCollection services)
        {
            services.AddCoreDataContextServices();
            services.AddCoreDataStoreServices();
        }

        protected override void ReplaceServices(ServiceCollection services)
        {
        }
    }
    public class ContextDatastoreTests(ContextDatastoreTestFixture fixture) : IClassFixture<ContextDatastoreTestFixture> 
    {
        IServiceProvider _provider = fixture.ServiceProvider;

        [Fact]
        public void TestGetAllWithPredicate()
        {
            // test data
            (Type action,string name) = (typeof(Action), "Action");
            (Type openT1Action, string openT1ActionName) = (
                typeof(Action<>), "SystemAction");
            (Type openT1T2Action, string openT1T2ActionName) = (
                typeof(Action<,,>), "T1Action");
            (Type closedIntStringAction, string closedIntStringActionName) = (
                typeof(Action<int, string>),"Int32Action");
            (Type closedDoubleDateTimeAction, string closedDoubleDateTimeActionName) = (
                typeof(Action<double, DateTime>), "DateTimeAction");

            var context = _provider.GetRequiredService<IContext>();
            context.Store(data => data.Key, 
                KeyValuePair.Create(action, name));
            context.Write<Type,KeyValuePair<Type,string>>(
                KeyValuePair.Create(openT1Action, openT1ActionName));
            context.Write<Type,KeyValuePair<Type,string>>(
                KeyValuePair.Create(openT1T2Action, openT1T2ActionName));
            context.Write<Type,KeyValuePair<Type,string>>(
                KeyValuePair.Create(
                    closedIntStringAction,
                    closedIntStringActionName));
            context.Write<Type,KeyValuePair<Type,string>>(
                KeyValuePair.Create(
                    closedDoubleDateTimeAction,
                    closedDoubleDateTimeActionName));

            var getAll = context.GetAll<Type, KeyValuePair<Type, string>>();
            var getAllAction = context.GetAll<Type, KeyValuePair<Type, string>>(
                    name => name.Value.EndsWith("Action"));
            Assert.Equal(getAll, getAllAction);

        }
    }
}
