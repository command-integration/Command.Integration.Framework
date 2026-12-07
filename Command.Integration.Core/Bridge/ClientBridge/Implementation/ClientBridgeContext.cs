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

using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Time;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class ClientBridgeContext(
        IContext context,
        IInputSequenceHandler sequenceHandler,
        INonTerminalProxyHandler proxyHandler,
        ICaptureTransitionHandler captureTransitionHandler,
        ITerminalInputHandler terminalHandler,
        IEnvironmentContext environment)
        : IClientBridgeContext, IDisposable
    {
        private const string CURRENT_TRANSITION = "CurrentTransition";
        private const string CURRENT_STATE = "CurrentState";
        private const string SEQUENCE_COMPLETED = "SequenceCompleted";

        public ICommandClock GetCommandClock()
        {
            return environment.GetModule<ICommandClock>();
        }

        public IServiceBridge GetServiceBridge()
        {
            // formulate the lease for the pooled IServiceBridge service
            var data = GetConfigurationSetting();
            var nameService = GetNameService();
            var protocolId = nameService.CreateName(
                data.StartState, data.NonTerminalStates);
            
            return environment.GetModule<IServiceBridge>(protocolId);
        }

        public IInputSequenceHandler GetInputSequenceHandler()
        {
            return sequenceHandler;
        }

        public INameService GetNameService()
        {
            return environment.GetModule<INameService>();
        }

        public INonTerminalProxyHandler GetNonTerminalProxyHandler()
        {
            return proxyHandler;
        }

        public void SetMaximumLength(int maximumSequenceLength)
        {
            if (context.HasStorage<int>())
            {
                throw new InvalidOperationException(
                    "MaximumSequenceLength can only be stored once");
            }
            context.Store(_ => typeof(int), maximumSequenceLength);
        }

        public void SetStartState(Type startState)
        {
            if (context.HasStorage<Type>())
            {
                throw new InvalidOperationException(
                    "StartState can only be stored once");
            }
            context.Store(_ => typeof(Type), startState);
        }

        public void SetStateTransitions(Dictionary<string, MethodCallExpression[]> stateTransitionsLookup)
        {
            if (context.HasStorage<Dictionary<string, MethodCallExpression[]>>())
            {
                throw new InvalidOperationException(
                    "State Transitions Lookup can only be stored once");
            }
            context.Store(
                _ => typeof(Dictionary<string, MethodCallExpression[]>), 
                stateTransitionsLookup);
        }

        public Type GetStartState()
        {
            if (!context.HasStorage<Type>())
            {
                throw new InvalidOperationException(
                    "No Start State has been stored.");
            }
            return context.Current<Type>()!;
        }

        public void SetCurrentState(Type state)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(context, typeof(IClientBridge),
                CURRENT_STATE, state);
        }

        public Type GetCurrentState()
        {
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, Type>(
                context, typeof(IClientBridge), CURRENT_STATE)
                ?? throw new InvalidOperationException("Current State has not been set yet.");
        }

        public void SetConfigurationSetting(ClientBridgeConfiguration data)
        {
            if (context.HasStorage<ClientBridgeConfiguration>())
            {
                throw new InvalidOperationException("ClientBridgeConfiguration can be stored only once.");
            }
            context.Store(_ => typeof(ClientBridgeConfiguration), data);
        }

        public ClientBridgeConfiguration GetConfigurationSetting()
        {
            if(!context.HasStorage<ClientBridgeConfiguration>())
                throw new InvalidOperationException(
                    "No ClientBridgeConfiguration has been stored.");
            return context.Current<ClientBridgeConfiguration>()!;
        }

        public int GetMaximumSequenceLength()
        {
            if(!context.HasStorage<int>())
            {
                throw new InvalidOperationException(
                    "No MaximumSequenceLength has been stored.");
            }
            return context.Current<int>()!;
        }

        public void SetCurrentTransition(MethodCallExpression currentTransition)
        {
            var settings = context.GetStoredSettings<Type>();
            settings.Set(context, typeof(MethodCallExpression),
                CURRENT_TRANSITION, currentTransition);
        }

        public MethodCallExpression GetCurrentTransition()
        {
            var setting = context.GetStoredSettings<Type>();
            return setting.GetSetting<string, MethodCallExpression>(
                context, typeof(MethodCallExpression), CURRENT_TRANSITION)
                ?? throw new InvalidOperationException(
                    $"{CURRENT_TRANSITION} has not been set yet.");
        }

        public ICaptureTransitionHandler GetCaptureTransitionHandler()
        {
            return captureTransitionHandler;
        }

        public object? GetProxy(Type returnType)
        {
            var nameService = GetNameService();
            var stateName = nameService.CreateName(returnType);
            var settings = context.GetStoredSettings<Type>();
            return settings.GetSetting<string, object>(
                context, typeof(IClientBridge), stateName);
        }

        public void AddProxy(Type stateType, object proxy)
        {
            var nameService = GetNameService();
            var stateName = nameService.CreateName(stateType);

            var settings = context.GetStoredSettings<Type>();
            if (settings.GetSetting<string, object>(
                context, typeof(IClientBridge), stateName) == null)
            {
                settings.Add(
                    context, typeof(IClientBridge), stateName, proxy);
            }
        }

        public void RemoveAllProxies()
        {
            if(context.HasStorage<StoredSettingData<Type, string, object>>())
            {
                context.RemoveStorage<(Type,string),StoredSettingData<Type,string,object>>();
            }            
        }

        public void Dispose()
        {
            RemoveAllProxies();
        }

        public ITerminalInputHandler GetTerminalInputHandler()
        {
            return terminalHandler;
        }

        public IDataChannel<FSMInput> GetChannel()
        {
            return environment.GetModule<IDataChannel<FSMInput>>();
        }

        public string? GetProtocol()
        {
            var nameService = GetNameService();
            try
            {
                var data = GetConfigurationSetting();
                return (data != null)
                    ? nameService.CreateName(data.StartState,
                        data.NonTerminalStates)
                    : null;
            }
            catch {  return null; }
        }

        public void Reset()
        {            
            RemoveAllProxies();
            context.Reset();
        }
    }
}
