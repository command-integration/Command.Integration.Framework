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
using Command.Integration.Core.Bridge;
using Command.Integration.Core.Context;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.StateMachine.FiniteStateMachine;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class ServiceBridgeContext(
        IContext context,
        IFSMInputHandler fSMInputHandler,
        ITerminationHandler terminationHandler,
        IEnvironmentContext environmentContext)
        : IServiceBridgeContext
    {
        private const string TRANSITION = "Transition";

        public ICommandClock GetCommandClock()
        {
            return environmentContext.GetModule<ICommandClock>();
        }

        public INameService GetNameService()
        {
            return environmentContext.GetModule<INameService>();
        }

        public TResource? GetResource<TResource>()
        {
            return context.Current<TResource>();
        }

        public IFSMInputHandler GetFSMInputHandler()
        {
            return fSMInputHandler;
        }

        public ITerminationHandler GetTerminationHandler()
        {
            return terminationHandler;
        }

        public void SetResource<TResource>(TResource resource)
        {
            if (!context.Write<Type, TResource>(resource))
            {
                context.Store(resource => typeof(TResource), resource);
            }
        }

        public void SetCurrentTransition(MethodCallExpression transition)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(
                context,
                typeof(IStateMachine),
                TRANSITION, transition);
        }

        public MethodCallExpression GetCurrentTransition()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, MethodCallExpression>(
                context,
                typeof(IStateMachine),
                TRANSITION)!;
        }

        public IServiceBridgeTerminal GetBridgeTerminal()
        {
            var moduleName = GetModuleName();
            return moduleName != null
                ? environmentContext.GetModule<IServiceBridgeTerminal>(
                    moduleName)
                : throw new InvalidOperationException(
                    $"No Module has been defined");
        }

        public void SetModuleName(string moduleName)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set<string, string>(
                context, typeof(string), BridgeConstants.MODULE_NAME, moduleName);
        }

        public string GetModuleName()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, string>(
                context, typeof(string), BridgeConstants.MODULE_NAME)
                ?? throw new InvalidOperationException(
                    $"No module was found.");
        }

        public IStateMachine GetStateMachine()
        {
            return environmentContext.GetModule<IStateMachine>();
        }

        public void Reset()
        {
            context.Reset();
        }

        public string? GetCurrentProtocol()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, string>(
                context, typeof(string), BridgeConstants.PROTOCOL);
        }

        public void SetCurrentProtocol(string protocol)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set<string, string>(
                context, typeof(string), BridgeConstants.PROTOCOL, protocol);
        }
    }
}
