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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.Time;
using Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown;
using Command.Integration.Framework.Testing.Shared.TestFixtures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PhoneCallSample.PhoneCall;
using PhoneCallSample.Protocol;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Test.Command.Integration.Core.IntegrationTests
{
    public class IntegratedPhoneCall
        : IClassFixture<SharedWorkflowFixture>, IDisposable
    {
        private readonly ServiceProvider _rootServiceProvider;
        private readonly IServiceScope _testScope;
        public void Dispose()
        {
            _rootServiceProvider.Dispose();
            _testScope.Dispose();
        }

        public IntegratedPhoneCall(SharedWorkflowFixture fixture)
        {
            _rootServiceProvider = fixture.Services.BuildServiceProvider(
                new ServiceProviderOptions()
                {
                    ValidateScopes = true
                }
            );
            _testScope = _rootServiceProvider.CreateScope();
        }

        private IServiceProvider Provider => _testScope.ServiceProvider;

        //-----------------------------------------------------------------------------
        //----- Description - A successful phone call is the process in which a caller
        //      holds a complete telephone conversation 
        //-----------------------------------------------------------------------------
        //      Preconditions
        //      - a callee (name/phoneNo) to dial to
        //      - callee answers the call
        //      - the caller doesn't hurl the phone on the  wall
        //-----------------------------------------------------------------------------
        //      Postconditions
        //      - call lasts for a certain amount of time (not zero)
        //      - phone is OffHook
        //------------------------------------------------------------------------------
        //      Test Steps
        //      1. setup mockCommandTime with test time signatures
        //      2. acquire an IBridgeBuilder service
        //      3. call CreateWithStartState method with DiscoveryOption.Complete option 
        //      4. call OnTransitioned method with callback Action<MethodCallExpression>
        //      5. on the IRinging state call OnEntryFrom with callback Action<string>
        //      6. on the IConnected state
        //         - call OnEntry with callback Action<MethodCallExpression>
        //         _ call OnExit with callback Action<MethodCallExpression>
        //         - call OnEntryFrom with MuteMicrophone and callback
        //           Action<MethodCallExpression>
        //         - call OnEntryFrom with UnmuteMicrophone and callback
        //           Action<MethodCallExpression>
        //         - call OnEntryFrom with SetVolume and callback
        //           Action<int,MethodCallExpression>
        //      7. on the IOnHold state call SubStateOf with IConnected state
        //      8. call BuildClient to acquire the IClientBridge sut
        //      9. on sut call the sequence 
        //          - CallDialed(callee)
        //          - CallConnected
        //          - SetVolume(volume)
        //          - MuteMicrophone()
        //          - PlaceOnHold()
        //          - TakeOffHold()
        //          - UnmuteMicrophone()
        //          - LeftMessage()
        //      10.  acquire IDataStoreService
        //      11. acquire the input sequence channel by calling the GetChannel method
        //          on data-store-service
        //      12  call Consume on the channel to populate an input sequence list
        //      13  create Queue<FMSInput> with inputSequence ordered by
        //            FMSInput.TimeStamp
        //      14  verify the result from 13 is equal to expected
        //______________________________________________________________________________

        [Fact]
        public void TestSuccessfulCall()
        {
            // arrange
            var scenario = new PhoneCallMediationScenario();

            scenario.Initialize();

            // act
            scenario.Execute();
        }
    }
}
