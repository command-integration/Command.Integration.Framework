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

using Command.Integration.Core.DTO;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeBuilderStateHandler
        : IBridgeBuilderStateHandler
    {
        public void OnActivate(IBridgeBuilderContext context, Type stateType)
        {
            context.AddSetting(stateType, 
                nameof(StateConfigurationData.OnActivate), 
                BridgeConstants.REQUIRED_EVENT);
        }

        public void OnDeactivate(IBridgeBuilderContext context, Type stateType)
        {
            context.AddSetting(stateType, 
                nameof(StateConfigurationData.OnDeactivate), 
                BridgeConstants.REQUIRED_EVENT);
        }

        public void OnEntry(IBridgeBuilderContext context, Type stateType)
        {
            context.AddSetting(stateType,
                nameof(StateConfigurationData.OnEntry), 
                BridgeConstants.REQUIRED_EVENT);
        }

        public void OnEntryWP(IBridgeBuilderContext context, Type stateType)
        {
            context.AddSetting(stateType,
                nameof(StateConfigurationData.OnEntryWP), 
                BridgeConstants.REQUIRED_EVENT);
        }

        public void OnExit(IBridgeBuilderContext context, Type stateType)
        {
            context.AddSetting(stateType, 
                nameof(StateConfigurationData.OnExit), 
                BridgeConstants.REQUIRED_EVENT);
        }

        public void OnExitWP(IBridgeBuilderContext context, Type stateType)
        {
            context.AddSetting(stateType,
                nameof(StateConfigurationData.OnExitWP), 
                BridgeConstants.REQUIRED_EVENT);
        }

        public void OnEntryFrom(IBridgeBuilderContext context,
            Type stateType, MethodCallExpression methodCall)
        {
            context.AddOnEntryFrom(stateType, methodCall);
        }

        public void OnEntryFromWP(IBridgeBuilderContext context,
            Type stateType, MethodCallExpression methodCall)
        {
            context.AddOnEntryFromWP(stateType, methodCall);
        }

        public void Permit(
            IBridgeBuilderContext context,
            MethodCallExpression transition)
        {
            context.CreateTransition(transition);
        }

        public void SubstateOf(IBridgeBuilderContext context, Type stateType, Type masterType)
        {
            context.AddSetting(stateType, nameof(StateConfigurationData.SubstateOf), masterType);
        }
    }
}
