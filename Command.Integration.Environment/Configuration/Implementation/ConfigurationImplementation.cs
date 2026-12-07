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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation.ExceptionBuilder;

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class ConfigurationImplementation(
        IConfigurationContext context)
        : IConfiguration
    {
        public void Configure()
        {
            var catalog = DomainConfigurationScanner.ScanAppDomain();
            var vConfigHandler = context.GetValidationConfigurationHandler();
            var iConfigHandler = context.GetInterceptionConfigurationHandler();
            var strategies = catalog.GatewayStrategyTypes
                .Select(x => (InterceptionGatewayStrategyBase)Activator.CreateInstance(x)!);
            foreach (var strategy in strategies)
            {
                var configDataCollection = strategy.Create()
                    .Select(d => (InterceptionConfigurationData)d);
                iConfigHandler.CreateConfigurationData(
                    context, configDataCollection);
            }

            // we need only 1 protocol to build all the configured validation rules
            string clientId, protocolId;
            CreateValidationRuleProtocol(out clientId, out protocolId);

            foreach ((_, var ruleType) in catalog.ValidationRuleTypes)
            {
                vConfigHandler.CreateConfigurationData(context, ruleType, clientId, protocolId);
            }
        }

        private void CreateValidationRuleProtocol(out string clientId, out string protocolId)
        {
            // 1. The module plays the role of client agent for the validation rule engine
            INameService nameService = context.GetNameService();
            clientId = nameService.CreateName(typeof(IConfiguration));
            protocolId = nameService.CreateName(
                typeof(IValidation),
                [
                    typeof(IValidation),
                        typeof(ITarget),
                        typeof(ICondition),
                        typeof(IExpression),
                        typeof(IOperator)
                ]);

            // 2. Building a bridge to the validation engine
            var moduleName = ConfigurationConstants.EXCEPTION_BUILDER;
            IBridgeBuilder bridgeBuilder = context.GetBridgeBuilder();
            bridgeBuilder.CreateModule(moduleName);
            bridgeBuilder.Create<IValidation>(DiscoveryOption.Complete, 100);
            bridgeBuilder.Build();

            // 3. Get IValidationBuilder Subscribe to the required WorkflowDomain events.
            IValidationRuleBuilder validationBuilder = context.GetValidationBuilder();
            validationBuilder.Subscribe();

            // 4. Obtain a client bridge
            IClientBridge clientBridge = context.GetClientBridge(clientId, protocolId);
        }
    }
}
