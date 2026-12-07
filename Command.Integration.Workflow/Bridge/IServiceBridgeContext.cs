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
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using Command.Integration.StateMachine.FiniteStateMachine;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge
{
    public interface IServiceBridgeContext
        : IModuleContext
    {
        TResource? GetResource<TResource>();

        void SetResource<TResource>(TResource resource);

        INameService GetNameService();

        ITerminationHandler GetTerminationHandler();

        IFSMInputHandler GetFSMInputHandler();

        ICommandClock GetCommandClock();

        MethodCallExpression GetCurrentTransition();

        void SetCurrentTransition(MethodCallExpression currentTransition);

        IServiceBridgeTerminal GetBridgeTerminal();

        void SetModuleName(string moduleName);

        string GetModuleName();

        IStateMachine GetStateMachine();
        void Reset();
        string? GetCurrentProtocol();
        void SetCurrentProtocol(string protocol);
    }
}
