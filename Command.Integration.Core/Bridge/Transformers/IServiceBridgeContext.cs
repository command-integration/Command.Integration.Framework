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
using Command.Integration.Core.Bridge.Transformers.Implementation;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Mapper.MappingFactory;
using Command.Integration.Core.NameStore;
using Stateless;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Transformers
{
    public interface IServiceBridgeContext
    {
        TResource? GetResource<TResource>();

        void SetResource<TResource>(TResource resource);

        INameService GetNameService();

        ITerminationHandler GetTerminationHandler();

        IFSMInputHandler GetFSMInputHandler();

        ICommandClock GetCommandClock();

        IDelegateExecutor<TDelegate> GetConfigurationHandler<TDelegate>()
            where TDelegate : Delegate;

        IEventConfigurationHandler GetEventConfigurationHandler();

        ICallbackCoordinatorInternal GetCallbackCoordinatorInternal();

        TEvent GetConfigurationEvent<TEvent>() where TEvent : notnull;

        WorkflowDomain.StateWNP GetStateWNPComposite();
        WorkflowDomain.StateWP GetStateWPComposite();
        WorkflowDomain.TransitionWNP GetTransitionWNPComposite();
        WorkflowDomain.TransitionWP GetTransitionWPComposite();
        IStatelessDriver GetStatelessDriver();
        ICallbackCoordinator GetCallbackCoordinator();
        ComponentEventBase<TTargetDelegate> GetEventHandler<TTargetDelegate>(
            IEventSinkSource<TTargetDelegate> composite, string componentId) 
            where TTargetDelegate: Delegate;
        IEnumerable<string> GetEventHandlerData(Type componentType, string componentId);
        public IEnumerable<ComponentEventBase<TTargetDelegate>> GetEventHandlers<
            TTargetDelegate>(IEventSinkSource<TTargetDelegate> composite)
            where TTargetDelegate : Delegate;
        void AddEventHandler<TTargetDelegate>(
            IEventSinkSource<TTargetDelegate> composite,
            string componentId,
            ComponentEventBase<TTargetDelegate> handler) where TTargetDelegate : Delegate;
        object GetEventComposite(Type eventType);
        void SetCurrentState(string state);
        string GetCurrentState();
        void SetCurrentTransition(string state);
        void SetTransitionMetadata(string transition, TransitionType transitionType, Queue<TransitionStage> transitionStages);
        TransitionType GetTransitionType(string transition);
        string GetCurrentTransition();
        Queue<TransitionStage> GetTransitionStage(string transition);
        WorkflowDomain.OnTransitionCompleted GetTTransitionCompleted();
        WorkflowDomain.OnTransitioned GetTTransitioned();
        WorkflowDomain.EntryFromWNP GetEntryFromWNPComposite();
        WorkflowDomain.EntryFromWP GetEntryFromWPComposite();
        IDataStoreService GetDataStoreService();
    }
}
