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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Command.Integration.Workflow.Bridge.EventBase;
using Microsoft.Extensions.DependencyInjection;
using Stateless;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class ServiceBridgeContext(
        IContext context,
        IServiceProvider serviceProvider)
        : IServiceBridgeContext
    {
        private const string STATE = "State";
        private const string TRANSITION = "Transition";
        private const string REENTRY_FLAG = "ReentryFlag";
        private const string TRANSITION_STAGE = "TransitionStage";

        public ICommandClock GetCommandClock()
        {
            return serviceProvider.GetRequiredService<ICommandClock>();
        }

        public INameService GetNameService()
        {
            return serviceProvider.GetRequiredService<INameService>();
        }

        public TResource? GetResource<TResource>()
        {
            return context.Current<TResource>();
        }

        public IFSMInputHandler GetFSMInputHandler()
        {
            return serviceProvider.GetRequiredService<IFSMInputHandler>();
        }

        public ITerminationHandler GetTerminationHandler()
        {
            return serviceProvider.GetRequiredService<ITerminationHandler>();
        }

        public void SetResource<TResource>(TResource resource)
        {
            if (!context.Write<Type, TResource>(resource))
            {
                context.Store(resource => typeof(TResource), resource);
            }
        }

        public ICallbackCoordinatorInternal GetCallbackCoordinatorInternal()
        {
            return serviceProvider.GetRequiredService<ICallbackCoordinatorInternal>();
        }

        public IStatelessDriver GetStatelessDriver()
        {
            return serviceProvider.GetRequiredService<IStatelessDriver>();
        }

        public ICallbackCoordinator GetCallbackCoordinator()
        {
            return serviceProvider.GetRequiredService<ICallbackCoordinator>();
        }

        public void SetCurrentState(string state)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set<string, string>(
                context,
                typeof(StateMachine<string, string>),
                STATE, state);
        }

        public string GetCurrentState()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, string>(
                context,
                typeof(StateMachine<string, string>),
                STATE)!;
        }

        public void SetCurrentTransition(string transition)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(
                context,
                typeof(StateMachine<string, string>),
                TRANSITION, transition);
        }

        public string GetCurrentTransition()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, string>(
                context,
                typeof(StateMachine<string, string>),
                TRANSITION)!;
        }
        public ITransitionEventHandler GetOnTransitionCompleted()
        {
            return serviceProvider.GetRequiredKeyedService<ITransitionEventHandler>(
                typeof(WorkflowDomain.OnTransitionCompleted));
        }

        public ITransitionEventHandler GetOnTransitioned()
        {
            return serviceProvider.GetRequiredKeyedService<ITransitionEventHandler>(
                typeof(WorkflowDomain.OnTransitioned));
        }

        public IDataStoreService GetDataStoreService()
        {
            return serviceProvider.GetRequiredService<IDataStoreService>();
        }

        public IServiceBridgeTerminal GetBridgeTerminal()
        {
            var moduleName = GetModuleName();
            return moduleName != null
                ? serviceProvider.GetRequiredKeyedService<IServiceBridgeTerminal>(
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

        public IReentryTransitionFilter GetReentryTransitionFilter()
        {
            return serviceProvider.GetRequiredService<
                IReentryTransitionFilter>();
        }

        public IStateEventHandler GetOnExit()
        {
            return serviceProvider.GetRequiredKeyedService<IStateEventHandler>(
                typeof(WorkflowDomain.OnExit));
        }

        public IStateEventHandler GetOnEntry()
        {
            return serviceProvider.GetRequiredKeyedService<IStateEventHandler>(
                typeof(WorkflowDomain.OnEntry));
        }

        public ITransitionEventHandler GetOnEntryFrom()
        {
            return serviceProvider.GetRequiredKeyedService<ITransitionEventHandler>(
                typeof(WorkflowDomain.OnEntryFrom));
        }

        public IStateEventHandler GetOnActivate()
        {
            return serviceProvider.GetRequiredKeyedService<IStateEventHandler>(
                typeof(WorkflowDomain.OnActivate));
        }

        public IStateEventHandler GetOnDeactivate()
        {
            return serviceProvider.GetRequiredKeyedService<IStateEventHandler>(
                typeof(WorkflowDomain.OnDeactivate));
        }

        public ITransitionEventHandler GetOnInternal()
        {
            return serviceProvider.GetRequiredKeyedService<ITransitionEventHandler>(
                typeof(WorkflowDomain.OnInternal));
        }

        public TransitionStage GetTransitionStage()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, TransitionStage>(
                context, typeof(string), TRANSITION_STAGE);
        }

        public void SetTransitionStage(TransitionStage transitionStage)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set<string, TransitionStage>(
                context, typeof(string), TRANSITION_STAGE, transitionStage);
        }

        public bool GetReentryFlag()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, bool>(
                context, typeof(string), REENTRY_FLAG);
        }

        public void SetReentryFlag(bool flag)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(context, typeof(string), REENTRY_FLAG, flag);
        }
    }
}
