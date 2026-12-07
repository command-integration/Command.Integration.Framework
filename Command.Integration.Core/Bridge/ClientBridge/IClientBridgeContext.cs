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
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.ClientBridge
{
    public interface IClientBridgeContext
        : IModuleContext
    {
        ICommandClock GetCommandClock();
        IServiceBridge GetServiceBridge();
        IInputSequenceHandler GetInputSequenceHandler();
        INameService GetNameService();
        INonTerminalProxyHandler GetNonTerminalProxyHandler();
        ITerminalInputHandler GetTerminalInputHandler();
        void SetMaximumLength(int maximumSequenceLength);
        void SetStartState(Type startState);
        void SetStateTransitions(Dictionary<string, MethodCallExpression[]> stateTransitionsLookup);
        Type GetStartState();
        void SetCurrentState(Type state);
        Type GetCurrentState();
        void SetConfigurationSetting(ClientBridgeConfiguration data);
        ClientBridgeConfiguration GetConfigurationSetting();
        int GetMaximumSequenceLength();
        void SetCurrentTransition(MethodCallExpression currentTransition);
        MethodCallExpression GetCurrentTransition();
        ICaptureTransitionHandler GetCaptureTransitionHandler();
        object? GetProxy(Type returnType);
        void AddProxy(Type stateType, object proxy);
        void RemoveAllProxies();
        IDataChannel<FSMInput> GetChannel();
        string? GetProtocol();
        void Reset();
    }
}
