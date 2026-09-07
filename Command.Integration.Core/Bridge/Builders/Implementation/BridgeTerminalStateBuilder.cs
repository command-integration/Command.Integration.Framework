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
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeTerminalStateBuilder(
        IBridgeBuilderContext context)
        : IBridgeTerminalStateBuilder
    {
        public IBridgeTerminalStateBuilder OnActivation(Action activationHandler)
        {
            context.AddSetting(typeof(void),
                nameof(OnActivation), activationHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder OnDeactivation(Action deactivationHandler)
        {
            context.AddSetting(typeof(void),
                nameof(OnDeactivation), deactivationHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder OnEntry(Action entryHandler)
        {
            context.AddSetting(typeof(void),
                nameof(OnEntry), entryHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder OnEntry(Action<MethodCallExpression> entryHandler)
        {
            context.AddSetting(typeof(void),
                $"{nameof(OnEntry)}Transition", entryHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder OnEntryFrom(MethodCallExpression transition, Action entryHandler)
        {
            context.AddSetting<Type, string, (MethodCallExpression, Action)>(
                typeof(void), nameof(OnEntryFrom), (transition, entryHandler));
            return this;
        }

        public IBridgeTerminalStateBuilder OnEntryFrom(MethodCallExpression transition, Action<MethodCallExpression> entryHandler)
        {
            context.AddSetting<Type, string, (MethodCallExpression, Action<MethodCallExpression>)>(
                typeof(void), $"{nameof(OnEntryFrom)}Transition", (transition, entryHandler));
            return this;
        }
    }
    internal class BridgeTerminalStateBuilder<TData>(
        IBridgeBuilderContext context)
        : IBridgeTerminalStateBuilder<TData>
    {
        public IBridgeTerminalStateBuilder<TData> OnActivation(Action activationHandler)
        {
            context.AddSetting(typeof(void),
                nameof(OnActivation), activationHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder<TData> OnDeactivation(Action deactivationHandler)
        {
            context.AddSetting(typeof(void),
                nameof(OnDeactivation), deactivationHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder<TData> OnEntry(Action entryHandler)
        {
            context.AddSetting(typeof(void),
                nameof(OnEntry), entryHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder<TData> OnEntry(
            Action<MethodCallExpression> entryHandler)
        {
            context.AddSetting(typeof(void),
                $"{nameof(OnEntry)}Transition", entryHandler);
            return this;
        }

        public IBridgeTerminalStateBuilder<TData> OnEntryFrom(MethodCallExpression transition, 
            Action entryHandler)
        {
            context.AddSetting<Type, string, (MethodCallExpression, Action)>(
                typeof(void), nameof(OnEntryFrom), (transition, entryHandler));
            return this;
        }

        public IBridgeTerminalStateBuilder<TData> OnEntryFrom(MethodCallExpression transition, 
            Action<MethodCallExpression> entryHandler)
        {
            context.AddSetting<Type, string, (MethodCallExpression, Action<MethodCallExpression>)>(
                typeof(void), $"{nameof(OnEntryFrom)}Transition", (transition, entryHandler));
            return this;
        }
    }
}
