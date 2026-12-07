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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation;
using Command.Integration.Validation.ExceptionBuilder;

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class ValidationConfigurationHandler
        : IValidationConfigurationHandler
    {
        public void CreateConfigurationData(
            IConfigurationContext context, Type validationRuleType,
            string clientId, string protocolId)
        {

            // 1. Create validation configuration data
            var moduleType = validationRuleType.BaseType!.GenericTypeArguments[0];
            var moduleRule = (IModuleValidationRule)Activator
                .CreateInstance(validationRuleType)!;
            var callRules = moduleRule.Create(context);

            // 2. Obtain client bridge
            IClientBridge clientBridge = context.GetClientBridge(clientId, protocolId);

            foreach (var configurationData in callRules)
            {
                var validationConfiguration 
                    = (ValidationConfigurationData)configurationData;

                // 3. Set validation target too the method in the validationConfiguration
                // data
                var targetState = clientBridge.Start<IValidation>()
                    .On(validationConfiguration.Method);

                // 4. Run the validation engine client protocol to compile the configured
                // validation rule
                var validationRule = validationConfiguration.RuleDescriptor(targetState);

                // 5. Cache the rule
                ValidationRulesCache.Add(validationConfiguration.Method, validationRule);

                // 6. Raise Validation Rule for IEnvironmentContext delivery
                ICallbackCoordinatorInternal callbackCoordinator = context
                    .GetCallbackCoordinator();
                var validationEvent = new ConfigurationDomain.OnValidationRuleDefined();

                callbackCoordinator.Dispatch(
                    validationEvent.EventMethod(),
                    [moduleType, validationConfiguration]);

                // 7. Clear IValidationRuleBuilder state in preparation for building the
                // next validation rule delegate
                IValidationRuleBuilder validationBuilder = context.GetValidationBuilder();
                validationBuilder.Clear();
            }
        }
    }
}
