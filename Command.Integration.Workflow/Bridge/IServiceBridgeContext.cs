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
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Command.Integration.Workflow.Bridge.EventBase;

namespace Command.Integration.Workflow.Bridge
{
    public interface IServiceBridgeContext
    {
        TResource? GetResource<TResource>();

        void SetResource<TResource>(TResource resource);

        INameService GetNameService();

        ITerminationHandler GetTerminationHandler();

        IFSMInputHandler GetFSMInputHandler();

        ICommandClock GetCommandClock();

        ICallbackCoordinatorInternal GetCallbackCoordinatorInternal();

        IStateEventHandler GetOnExit();

        IStateEventHandler GetOnEntry();

        ITransitionEventHandler GetOnEntryFrom();

        IStateEventHandler GetOnActivate();

        IStateEventHandler GetOnDeactivate();

        IStatelessDriver GetStatelessDriver();

        ICallbackCoordinator GetCallbackCoordinator();

        void SetCurrentState(string state);

        string GetCurrentState();

        void SetCurrentTransition(string state);

        string GetCurrentTransition();

        ITransitionEventHandler GetOnTransitionCompleted();

        ITransitionEventHandler GetOnTransitioned();

        ITransitionEventHandler GetOnInternal();

        IDataStoreService GetDataStoreService();

        IServiceBridgeTerminal GetBridgeTerminal();

        void SetModuleName(string moduleName);

        string GetModuleName();

        IReentryTransitionFilter GetReentryTransitionFilter();

        TransitionStage GetTransitionStage();

        void SetTransitionStage(TransitionStage transitionStage);

        bool GetReentryFlag();

        void SetReentryFlag(bool flag);
    }
}
