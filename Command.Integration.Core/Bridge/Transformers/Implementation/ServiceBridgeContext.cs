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

using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.Transformers.DTO;
using Command.Integration.Core.Bridge.Transformers.EventBase;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Mapper.MappingFactory;
using Command.Integration.Core.NameStore;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System.Linq.Expressions;
using static Command.Integration.Core.Bridge.Transformers.Implementation.WorkflowDomain;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{
    internal class ServiceBridgeContext(
        IContext context,
        IServiceProvider serviceProvider)
        : IServiceBridgeContext
    {
        private const string STATE = "State";
        private const string TRANSITION = "Transition";
        private const string TRANSITION_TYPE = "TransitionType";
        private const string TRANSITION_STAGE = "TransitionStage";

        public ICommandClock GetCommandClock()
        {
            return serviceProvider.GetRequiredService<ICommandClock>();
        }

        IDelegateExecutor<TDelegate> IServiceBridgeContext
            .GetConfigurationHandler<TDelegate>()
        {
            return serviceProvider.GetRequiredService<IDelegateExecutor<TDelegate>>();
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

        public IEventConfigurationHandler GetEventConfigurationHandler()
        {
            return serviceProvider.GetRequiredService<IEventConfigurationHandler>();
        }

        public ICallbackCoordinatorInternal GetCallbackCoordinatorInternal()
        {
            return serviceProvider.GetRequiredService<ICallbackCoordinatorInternal>();
        }

        public TEvent GetConfigurationEvent<TEvent>()
            where TEvent : notnull
        {
            return serviceProvider.GetRequiredService<TEvent>();
        }

        public WorkflowDomain.StateWNP GetStateWNPComposite()
        {
            return serviceProvider.GetRequiredService<
                WorkflowDomain.StateWNP>();
        }

        public WorkflowDomain.StateWP GetStateWPComposite()
        {
            return serviceProvider.GetRequiredService<
                WorkflowDomain.StateWP>();
        }

        public WorkflowDomain.TransitionWNP GetTransitionWNPComposite()
        {
            return serviceProvider.GetRequiredService<
                WorkflowDomain.TransitionWNP>();
        }

        public WorkflowDomain.TransitionWP GetTransitionWPComposite()
        {
            return serviceProvider.GetRequiredService<
                WorkflowDomain.TransitionWP>();
        }

        public IStatelessDriver GetStatelessDriver()
        {
            return serviceProvider.GetRequiredService<IStatelessDriver>();
        }

        public ICallbackCoordinator GetCallbackCoordinator()
        {
            return serviceProvider.GetRequiredService<ICallbackCoordinator>();
        }

        public ComponentEventBase<TTargetDelegate> GetEventHandler<TTargetDelegate>(
            IEventSinkSource<TTargetDelegate> composite, string componentId)
            where TTargetDelegate : Delegate
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, ComponentEventBase<TTargetDelegate>>(
                context, composite.GetType(), componentId)!;
        }

        public IEnumerable<string> GetEventHandlerData(Type componentType, string componentId)
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetAllSettings<string,string>(context,t=>t.Equals(componentType))
                .Select(kvp=>kvp.Value);
        }

        public IEnumerable<ComponentEventBase<TTargetDelegate>> GetEventHandlers<
            TTargetDelegate>(IEventSinkSource<TTargetDelegate> composite)
            where TTargetDelegate : Delegate
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetAllSettings<string, ComponentEventBase<TTargetDelegate>>(
                context, t => t == composite.GetType())
                .Select(kvp => kvp.Value);
        }

        public void AddEventHandler<TTargetDelegate>(
            IEventSinkSource<TTargetDelegate> composite,
            string componentId, 
            ComponentEventBase<TTargetDelegate> handler) where TTargetDelegate : Delegate
        {
            var settings = context.GetStoredSettings<Type>();
            if(settings.GetSetting<string,ComponentEventBase<TTargetDelegate>>(context,
                composite.GetType(), componentId) == null)
            {
                settings.CreateSetting(context, composite.GetType(), componentId, handler);
            }
            settings.Add<string,string>(context, handler.GetType(), componentId, handler.Data);
        }

        public object GetEventComposite(Type eventType)
        {
            return serviceProvider.GetRequiredService(eventType);
        }

        public void SetCurrentState(string state)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.CreateSetting<string, string>(
                context,
                typeof(StateMachine<string, string>),
                STATE, state);
        }

        public string GetCurrentState()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string,string>(
                context,
                typeof(StateMachine<string,string>),
                STATE)!;
        }

        public void SetCurrentTransition(string transition)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.CreateSetting(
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
        public WorkflowDomain.OnTransitionCompleted GetTTransitionCompleted()
        {
            return serviceProvider.GetRequiredService<WorkflowDomain.OnTransitionCompleted>();
        }

        public WorkflowDomain.OnTransitioned GetTTransitioned()
        {
            return serviceProvider.GetRequiredService<WorkflowDomain.OnTransitioned>();
        }

        public void SetTransitionMetadata(
            string transition, TransitionType transitionType, Queue<TransitionStage> transitionStages)
        {
            var settings = context.GetStoredSettings<string>();
            settings.Add(context, transition, TRANSITION_TYPE, transitionType);
            settings.Add(context, transition, TRANSITION_STAGE, transitionStages);
        }

        public TransitionType GetTransitionType(string transition)
        {
            var settings = context.GetStoredSettings<string>();
            return settings.GetSetting<string,TransitionType>(
                context, transition, TRANSITION_TYPE);
        }

        public Queue<TransitionStage>? GetTransitionStage(string transition)
        {
            var settings = context.GetStoredSettings<string>();
            return settings.GetSetting<string,Queue<TransitionStage>>(
                context, transition, TRANSITION_STAGE);
        }

        public WorkflowDomain.EntryFromWNP GetEntryFromWNPComposite()
        {
            return serviceProvider.GetRequiredService<EntryFromWNP>();
        }

        public WorkflowDomain.EntryFromWP GetEntryFromWPComposite()
        {
            return serviceProvider.GetRequiredService<EntryFromWP>();
        }

        public IDataStoreService GetDataStoreService()
        {
            return serviceProvider.GetRequiredService<IDataStoreService>();
        }
    }
}
