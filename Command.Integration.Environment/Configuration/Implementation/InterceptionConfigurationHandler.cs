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

using Command.Integration.Core;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Builder;
using Command.Integration.Environment.DTO;

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class InterceptionConfigurationHandler
        : IInterceptionConfigurationHandler
    {
        public void CreateConfigurationData(
            IConfigurationContext context, 
            IEnumerable<InterceptionConfigurationData> dataCollection)
        {
            foreach (var data in dataCollection)
            {
                // Raise interception gateway event for IEnvironmentContext delivery
                var nameService = context.GetNameService();
                ICallbackCoordinatorInternal callbackCoordinator = context
                    .GetCallbackCoordinator();
                var interceptionGatewayEvent = new ConfigurationDomain
                    .OnInterceptionGatewayDiscovered();

                var protocolId = nameService.CreateName(data.ModuleType);

                callbackCoordinator.Dispatch(
                    interceptionGatewayEvent.EventMethod(),
                    [
                        protocolId,
                        new InterceptionGatewaySetting(
                            nameService.CreateName(data.ModuleType),
                        data.ActionSequence())
                    ]);
            }
        }
    }
}
