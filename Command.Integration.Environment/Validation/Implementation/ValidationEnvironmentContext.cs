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
using Command.Integration.Core.Context;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Proxy;
using Command.Integration.Validation.ExceptionBuilder;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Validation.Implementation
{
    internal class ValidationEnvironmentContext(
        IServiceProvider provider,
        IContext context,
        INameService nameService)
        : IValidationEnvironmentContext
    {
        public IBridgeBuilder GetBridgeBuilder()
        {
            return provider.GetRequiredService<IBridgeBuilder>();
        }

        public ICallbackCoordinator GetCallbackCoordinator()
        {
            return provider.GetRequiredService<ICallbackCoordinator>();
        }

        public IClientBridge? GetClientBridge()
        {
            if (context.HasStorage<IClientBridge>())
            {
                return context.Read<Type, IClientBridge>(typeof(IClientBridge))!;
            }
            return null;
        }

        public IBuilder GetServiceBuilder()
        {
            return provider.GetRequiredService<IBuilder>();
        }

        public IValidationRuleBuilder GetValidationRuleBuilder()
        {
            return provider.GetRequiredService<IValidationRuleBuilder>();
        }

        public IValidationRuleHandler GetValidationRuleHandler()
        {
            return provider.GetRequiredService<IValidationRuleHandler>();
        }

        public IValidationWorkflowHandler GetValidationWorkflowHandler()
        {
            return provider.GetRequiredService<IValidationWorkflowHandler>();
        }

        public void SetClientBridge(IClientBridge bridge)
        {
            if (!context.HasStorage<IClientBridge>())
            {
                context.Store(_ => typeof(IClientBridge), bridge);
            }
            else
            {
                context.Write<Type, IClientBridge>(bridge);
            }
        }

        public IEnumerable<IModuleValidationRule> GetModuleValidationRules()
        {
            return provider.GetRequiredService<IEnumerable<IModuleValidationRule>>();
        }

        public void RemoveClientBridge()
        {
            var clientBridge = GetClientBridge();
            if(clientBridge != null)
            {
                context.RemoveStorage<Type, IClientBridge>();
            }
        }
    }
}
