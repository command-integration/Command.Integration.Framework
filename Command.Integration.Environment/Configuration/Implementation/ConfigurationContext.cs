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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.NameService;
using Command.Integration.Validation.ExceptionBuilder;

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class ConfigurationContext(
        IValidationConfigurationHandler validationConfigurationHandler,
        IInterceptionConfigurationHandler interceptionConfigurationHandler,
        IEnvironmentContext environmentContext)
        : IConfigurationContext
    {
        public IBridgeBuilder GetBridgeBuilder()
        {
            return environmentContext.GetModule<IBridgeBuilder>();
        }

        public ICallbackCoordinationContext GetCallbackCoordinationContext()
        {
            return environmentContext.GetModule<ICallbackCoordinationContext>();
        }

        public ICallbackCoordinatorInternal GetCallbackCoordinator()
        {
            return environmentContext.GetModule<ICallbackCoordinatorInternal>();
        }

        public IClientBridge GetClientBridge(string clientId, string protocolId)
        {
            return environmentContext.GetModule<IClientBridge>(clientId, protocolId);
        }

        public IInterceptionConfigurationHandler GetInterceptionConfigurationHandler()
        {
            return interceptionConfigurationHandler;
        }

        public INameService GetNameService()
        {
            return environmentContext.GetModule<INameService>();
        }

        public IValidationRuleBuilder GetValidationBuilder()
        {
            return environmentContext.GetModule<IValidationRuleBuilder>();
        }

        public IValidationConfigurationHandler GetValidationConfigurationHandler()
        {
            return validationConfigurationHandler;
        }
    }
}
