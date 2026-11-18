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

using Command.Integration.Core.Bridge.Builders;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Utility;

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    // We shall implement IBridgeBuilder as a use-case handler facade to the
    // bridge building sub-system. The workflow associate with the use-case
    // will be hardcoded into the subsystem's logic, for now.
    // we shall create a confined scope in which each instance of a use-case
    // is executed. When the use-case completes, by building the desired bridge,
    // we release every resource in the scope.
    //
    // The general flow of a typical use case is hierarchical
    // but reasonably linear and confined within the subsystem,
    // until the final product is produced and needs to configured.
    // child nodes are (IBridgeStateBuilder, ITriggerBuilder) are
    // designed to be stateless, by introducing IBridgeBuilderContext
    // for storing data. We shall grab IBridge using its factory so that
    // it shall live beyond our scope

    internal class BridgeBuilder(
        IBridgeBuilderContext context)
        : IBridgeBuilder
    {
        public IBridgeBuilder Guard(Func<bool> guard)
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.AddGuard(context, guard);
            return this;
        }

        void IBridgeBuilder.Create<TStart>(DiscoveryOption option, int maximumSequenceLength)
        {
            IFSMDiscoverer discoverer = context.GetFSMDiscoverer();
            discoverer.Discover(context, option, typeof(TStart));

            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.SetMaximumSequenceLength(context, maximumSequenceLength);
        }

        public IBridgeTriggerBuilder ConfigureTransition()
        {
            var triggerBuilder = context.GetTriggerBuilder();
            return triggerBuilder;
        }

        public IBridgeBuilder SetMaximumSequenceLength(int maximumSequenceLength)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => maximumSequenceLength <= 0)
            //    .Notify(ERRORS.SHOULD_BE, nameof(maximumSequenceLength), "positive.")
            //    .Throw<ArgumentException>();

            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.SetMaximumSequenceLength(context, maximumSequenceLength);
            return this;
        }

        public IBridgeBuilder CreateModule(string moduleName)
        {
            context.CreateModule(moduleName);
            return this;
        }

        public void Build()
        {
            var setting = context.GetWorkflowConfigurationData();
            ICallbackCoordinatorInternal callbackCoordinator =  context.GetCallbackCoordinatorInternal();
            var nameService = context.GetNameService();
            var protocolId = nameService.CreateName(setting.StartState, setting.NonTerminalStates);
            var configurationEvent = new ConfigurationDomain.OnConfigSettingReady();
            callbackCoordinator.Dispatch(
                configurationEvent.EventMethod(),
                [protocolId, setting]);
        }
    }
}
