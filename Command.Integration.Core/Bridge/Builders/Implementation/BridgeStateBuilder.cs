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

using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeStateBuilder<TInterface>(
        IBridgeBuilderContext context)
        : IBridgeStateBuilder<TInterface>
        where TInterface : class, IState
    {
        public IBridgeStateBuilder<TInterface> OnActivate()
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnActivate(context,typeof(TInterface));
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnDeactivate()
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnDeactivate(context, typeof(TInterface));
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnEntry()
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnEntry(context, typeof(TInterface));
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnEntryWP()
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnEntryWP(context, typeof(TInterface));
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnExit()
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnExit(context, typeof(TInterface));
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnExitWP()
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnExitWP(context, typeof(TInterface));
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnEntryFrom(MethodCallExpression methodCall)
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnEntryFrom(context, typeof(TInterface), methodCall);
            return this;
        }

        public IBridgeStateBuilder<TInterface> OnEntryFromWP(MethodCallExpression methodCall)
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.OnEntryFromWP(context, typeof(TInterface), methodCall);
            return this;
        }

        public IBridgeTriggerBuilder Permit(MethodCallExpression transition)
        {
            context.CreateTransition(transition);
            return context.GetTriggerBuilder();
        }

        public IBridgeStateBuilder<TInterface> SubstateOf<TMaster>()
            where TMaster : class,IState
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.SubstateOf(context, typeof(TInterface), typeof(TMaster));
            return this;
        }
    }
}
