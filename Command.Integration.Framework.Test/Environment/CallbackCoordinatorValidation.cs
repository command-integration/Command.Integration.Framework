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

using Command.Integration.Framework.Testing.Shared.EnvironmentTests;
using Command.Integration.Framework.Testing.Shared.TestFixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Test.Experiment
{
    public class CallbackCoordinatorValidation
        :IClassFixture<SharedEnvironmentFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;

        public void Dispose()
        {
            //_rootServiceProvider.Dispose();
            //_testScope.Dispose();
        }
        public CallbackCoordinatorValidation(SharedEnvironmentFixture fixture)
        {
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions()
                {
                    ValidateScopes = true
                }
            );
            _testScope = _rootServiceProvider.CreateScope();
        }

        private IServiceProvider Provider => _rootServiceProvider; //_testScope.ServiceProvider;

        [Theory]
        [InlineData([1,"Name"])]
        [InlineData([1])]
        public void TestCallbackCoordinatorInternalValidation(
            params object[] payload)
        {
            // arrange
            var scenario = new CallbackCoordinatorInternalValidationScenario(
                payload);
            Type? expectedExceptionType = (payload.Length == 2)
                ?null : typeof(InvalidOperationException);
            string? expectedExceptionMessage = (payload.Length == 2)
                ?null : "Values of 'methodCall','arguments' are inconsistent."; 

            scenario.Initialize(Provider);

            // act
            Type? actualExceptionType = null;
            string? actualExceptionMessage = null;
            try
            {
                scenario.Execute();
            }
            catch (Exception ex)
            {
                actualExceptionType = ex.GetType();
                actualExceptionMessage = ex.Message;
            }

            //verify
            Assert.Equal(expectedExceptionType, actualExceptionType );
            Assert.Equal(expectedExceptionMessage, actualExceptionMessage );
        }
    }
}
