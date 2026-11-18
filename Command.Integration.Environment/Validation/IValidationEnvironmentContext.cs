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
using Command.Integration.Core.Builder;
using Command.Integration.Validation.ExceptionBuilder;

namespace Command.Integration.Environment.Validation
{
    public interface IValidationEnvironmentContext
    {
        IBridgeBuilder GetBridgeBuilder();

        ICallbackCoordinator GetCallbackCoordinator();

        IClientBridge? GetClientBridge();

        IBuilder GetServiceBuilder();

        IValidationRuleBuilder GetValidationRuleBuilder();

        IValidationRuleHandler GetValidationRuleHandler();

        IValidationWorkflowHandler GetValidationWorkflowHandler();

        void SetClientBridge(IClientBridge bridge);

        IEnumerable<IModuleValidationRule> GetModuleValidationRules();

        void RemoveClientBridge();
    }
}