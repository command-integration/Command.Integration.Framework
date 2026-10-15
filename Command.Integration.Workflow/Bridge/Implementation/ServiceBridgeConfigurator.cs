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
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    public class ServiceBridgeConfigurator(
        IBridgeBuilderContext context)
        : IConfigurator<ServiceBridge>, IConfigurationContext
    {
        public void SetConfigurationContext(object configurationContext)
        {
            if (configurationContext is IBridgeBuilderContext context)
            {
                Context = context;
            }
            else
            {
                throw new InvalidOperationException(
                    $"{nameof(ClientBridge)} uses only {nameof(IBridgeBuilderContext)}.");
            }
        }
        public void Configure(ServiceBridge product)
        {
            var setting = Context!.GetWorkflowConfigurationData();
            product.Configure(setting);
        }

        private IBridgeBuilderContext? Context { get; set; }

    }
}
