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
using Command.Integration.Core.DTO;
using ErrorManagement;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builders.Implementation
{
    internal class BridgeBuilderHandler
        : IBridgeBuilderHandler
    {
        public void AddNonTerminal(IBridgeBuilderContext context, Type stateType)
        {
            context.AddNonTerminal(stateType);
        }

        public void AddTerminal(IBridgeBuilderContext context, Type stateType)
        {
            context.AddTerminal(stateType);
        }

        public void CreateStartState(IBridgeBuilderContext context, Type stateType)
        {
            context.CreateStartState(stateType);
        }

        public void OnTransitionCompleted(IBridgeBuilderContext context)
        {
            context.CreateOnTransitionCompleted(
                nameof(WorkflowConfigurationData.OnTransitionCompleted));            
        }

        public void OnTransitioned(IBridgeBuilderContext context)
        {
            context.CreateOnTransitioned(
                nameof(WorkflowConfigurationData.OnTransitioned));
        }

        public void SetMaximumSequenceLength(IBridgeBuilderContext context, int maximumSequenceLength)
        {
            ErrorManagementExtension.Create()
                .When(() => maximumSequenceLength <= 0)
                .Notify(ERRORS.SHOULD_BE, nameof(maximumSequenceLength), "positive.")
                .Throw<ArgumentException>();

            context.SetMaximumSequenceLength(maximumSequenceLength);
        }
    }
}
