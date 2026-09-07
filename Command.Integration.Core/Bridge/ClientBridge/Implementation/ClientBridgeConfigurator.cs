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
using Command.Integration.Core.Bridge.Builder.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using ErrorManagement;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class ClientBridgeConfigurator(IBridgeBuilderContext context)
        : IConfigurator<ClientBridge>
    {
        void IConfigurator<ClientBridge>.Configure(ClientBridge clientBridge)
        {
            // get the configuration setting containing the workflow configuration data
            var setting = CreateClientConfigurationSetting();
            clientBridge.Configure(setting);
        }
        private ConfigurationSetting CreateClientConfigurationSetting()
        {
            // retrieving pieces of data required to build the workflow configuration
            // data
            //  1.  states 
            Type[] terminalStates = context.GetAllTerminalStates();
            Type[] nonTerminalStates = context.GetAllNonTerminalStates();
            Type startState = context.GetSetting<string, string, Type>(
                string.Empty,
                BridgeBuilderContext.START_STATE)!;

            //  2. transitions
            MethodCallExpression[] transitions = context.GetAllTriggers();

            //  3. maximum allowed sequence length
            int maximumSequenceLength = context.GetSetting<string, string, int>(
                string.Empty,
                nameof(ClientBridgeConfiguration.MaximumSequenceLength));

            //  4. check valid maximum sequence length
            ErrorManagementExtension.Create()
                .When(() => maximumSequenceLength <= 0)
                .Notify(ERRORS.SHOULD_BE, nameof(maximumSequenceLength), "positive.")
                .Throw<ArgumentException>();

            // assembling client bridge condiguration
            //  5. client bridge configuration data
            ClientBridgeConfiguration clientConfiguration =
                new(terminalStates, nonTerminalStates,
                    startState, transitions, maximumSequenceLength);

            // 6. check the validity of the configuration data :
            //    - an FSM should have a start state,
            //    - an FSM should have at least one terminal state,
            //    - an FSM should have at least one transition,

            //  7. create and return configuration setting
            
            return  clientConfiguration;
        }
    }
}
