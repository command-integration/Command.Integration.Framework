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

using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation.ExceptionBuilder;

namespace Command.Integration.Environment.Configuration
{
    public interface IConfigurationContext
    {
        IBridgeBuilder GetBridgeBuilder();
        ICallbackCoordinationContext GetCallbackCoordinationContext();
        ICallbackCoordinatorInternal GetCallbackCoordinator();
        IClientBridge GetClientBridge(string clientId, string protocolId);
        IInterceptionConfigurationHandler GetInterceptionConfigurationHandler();
        INameService GetNameService();
        IValidationRuleBuilder GetValidationBuilder();
        IValidationConfigurationHandler GetValidationConfigurationHandler();
    }
}
