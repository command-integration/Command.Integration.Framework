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
using Command.Integration.Core.Builder;
using Command.Integration.Core.Proxy;
using ErrorManagement.ExceptionBuilder;
using System.Reflection;

namespace Command.Integration.Environment.Validation
{
    public interface IValidationEnvironmentContext
    {
        void AddValidationTarget<TService>()
            where TService : class;

        IBridgeBuilder GetBridgeBuilder();

        ICallbackCoordinator GetCallbackCoordinator();

        IClientBridge? GetClientBridge();

        IValidationFilterHandler GetCreateValidationFilterHandler();

        IPurposeProxyGenerator GetPurposeProxyGenerator();

        IBuilder GetServiceBuilder();

        IValidationRuleBuilder GetValidationRuleBuilder();

        IValidationRuleHandler GetValidationRuleHandler();

        IValidationWorkflowHandler GetValidationWorkflowHandler();

        void SetClientBridge(IClientBridge bridge);

        Type? GetValidationTargetType(Type serviceType);

        object GetValidationTarget(Type serviceType);

        IValidationEnvironmentHandler GetValidationEnvironmentHandler();
        void SetTargetMethod(MethodInfo method);
        MethodInfo GetTargetMethod();
    }
}