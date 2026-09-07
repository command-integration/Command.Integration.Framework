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
using Command.Integration.Core.DTO;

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
        IServiceProvider serviceProvider,
        IBridgeBuilderContext context)
        : IBridgeBuilder
    {
        IBridgeStateBuilder<TInterface> IBridgeBuilder.ConfigureState<TInterface>()
        {
            var stateBuilder = context.GetNonTerminalStateBuilder<TInterface>();
            return stateBuilder;
        }

        public IBridgeBuilder OnTransitioned()
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.OnTransitioned(context);
            return this;
        }

        public IBridgeBuilder OnTransitionCompleted()
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.OnTransitionCompleted(context);
            return this;
        }

        void IBridgeBuilder.Create<TStart>(DiscoveryOption option, int maximumSequenceLength)
        {
            IFSMDiscoverer<TStart> discoverer = context.GetFSMDiscoverer<TStart>();
            discoverer.Discover(context, option);

            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.SetMaximumSequenceLength(context, maximumSequenceLength);
        }

        IBridgeBuilder IBridgeBuilder.Create<TStart>()
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.AddNonTerminal(context, typeof(TStart));
            return this;
        }

        public IBridgeTerminalStateBuilder ConfigureTerminalState()
        {
            return context.GetTerminalStateBuilder();
        }

        public IBridgeTerminalStateBuilder<TData> ConfigureTerminalState<TData>()
        {
            return context.GetTerminalStateBuilder<TData>();
        }

        IBridgeBuilder IBridgeBuilder.AddNonTerminal<TInterface>()
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.AddNonTerminal(context, typeof(TInterface));
            return this;
        }

        public IBridgeBuilder AddTerminalState<TData>()
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.AddTerminal(context, typeof(TData));
            return this;
        }

        IBridgeBuilder IBridgeBuilder.AddTerminalState()
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.AddTerminal(context, typeof(void));
            return this;
        }

        public IBridgeBuilder SetMaximumSequenceLength(int maximumSequenceLength)
        {
            IBridgeBuilderHandler handler = context.GetBridgeBuilderHandler();
            handler.SetMaximumSequenceLength(context, maximumSequenceLength);
            return this;
        }

        public IBridgeTriggerBuilder ConfigureTransition()
        {
            var triggerBuilder = context.GetTriggerBuilder();
            return triggerBuilder;
        }
    }
}
