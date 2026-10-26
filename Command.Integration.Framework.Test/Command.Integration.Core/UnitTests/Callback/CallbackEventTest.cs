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
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Test.Command.Integration.Core.UnitTests.Callback
{
    public class CallbackEventTestFixture : IDisposable
    {
        public void Dispose()
        {
        }
        public IServiceCollection Services { get; } = new ServiceCollection();

        public CallbackEventTestFixture()
        {
            Services.AddCoreCallbackCoordinationServices();
        }
    }
    public class CallbackEventTest : IClassFixture<CallbackEventTestFixture>
    {
        private readonly ServiceProvider _testRootProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _testRootProvider.Dispose();
            _testScope.Dispose();
        }

        protected IServiceProvider Provider => _testScope.ServiceProvider;

        public CallbackEventTest(CallbackEventTestFixture fixture)
        {
            _testRootProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true
                });
            _testScope = _testRootProvider.CreateScope();
        }

        //[Fact]
        //public void TestDeploy()
        //{
        //    // test data
        //    var coordinator = Provider.GetRequiredService<ICallbackCoordinator<Action<string>>>();
        //    coordinator.Deploy(new OnTransitioned());
        //    coordinator.Subscribe(new OnTransitioned(), t => { });
        //}
    }
}
