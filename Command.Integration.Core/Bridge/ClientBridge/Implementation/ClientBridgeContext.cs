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

using Castle.DynamicProxy;
using Command.Integration.Core.Context;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class ClientBridgeContext(
        IServiceProvider provider,
        IContext context,
        IEnvironmentContext environment)
        : IClientBridgeContext
    {
        private readonly ProxyGenerator _proxyGenerator = new();
        private const string CURRENT_TRANSITION = "CurrentTransition";
        private const string CURRENT_STATE = "CurrentState";
        private const string SEQUENCE_COMPLETED = "SequenceCompleted";

        public ClientBridgeInterceptor GetBridgeInterceptor()
        {
            return provider.GetRequiredService<ClientBridgeInterceptor>();
        }

        public ICommandClock GetCommandClock()
        {
            return provider.GetRequiredService<ICommandClock>();
        }

        public IDataStoreService GetDataStoreService()
        {
            return environment.GetModule<IDataStoreService>();
        }

        public IServiceBridge GetServiceBridge()
        {
            return environment.GetModule<IServiceBridge>();
        }

        public IInputSequenceHandler GetInputSequenceHandler()
        {
            return provider.GetRequiredService<IInputSequenceHandler>();
        }

        public INameService GetNameService()
        {
            return environment.GetModule<INameService>();
        }

        public INonTerminalProxyHandler GetNonTerminalProxyHandler()
        {
            return provider.GetRequiredService<INonTerminalProxyHandler>();
        }

        public ProxyGenerator GetProxyGenerator()
        {
            return _proxyGenerator;
        }

        public IStartInputSequenceHandler GetStartInputSequenceHandler()
        {
            return provider.GetRequiredService<IStartInputSequenceHandler>();
        }

        public ITerminalInputHandler GetTerminalInputHandler()
        {
            return provider.GetRequiredService<ITerminalInputHandler>();
        }

        public IDataChannel<TData> GetChannel<TData>()
        {
            return environment.GetModule<IDataChannel<TData>>();
        }

        public void CreateStateMap(Func<Type, string> stateMap, Func<string, Type> stateInverseMap)
        {
            if(context.HasStorage<Func<Type,string>>()
                || context.HasStorage<Func<string,Type>>())
            {
                throw new InvalidOperationException("StateMap can only be stored once");
            }
            context.Store<Type, Func<Type, string>>(_ => typeof(Func<Type, string>), stateMap);
            context.Store<Type, Func<string,Type>>(_ => typeof(Func<string,Type>), stateInverseMap);
        }

        public void CreateTransitionMap(Func<MethodCallExpression, string> transitionMap, Func<string, MethodCallExpression> transitionInverseMap)
        {
            if (context.HasStorage<Func<MethodCallExpression, string>>()
                || context.HasStorage<Func<string, MethodCallExpression>>())
            {
                throw new InvalidOperationException("TransitionMap can only be stored once");
            }
            context.Store<Type, Func<MethodCallExpression, string>>(
                _ => typeof(Func<MethodCallExpression, string>), transitionMap);
            context.Store<Type, Func<string, MethodCallExpression>>(
                _ => typeof(Func<string, MethodCallExpression>), transitionInverseMap);
        }

        //public void SetSequenceCompleted(bool sequenceCompleted)
        //{
        //    var settings = context.GetStoredSettings<Type>();
        //    settings.Set(context, typeof(IClientBridge),
        //        SEQUENCE_COMPLETED, sequenceCompleted);
        //}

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

        public Func<Type, string> GetStateMap()
        {
            if (!context.HasStorage<Func<Type, string>>())
            {
                throw new InvalidOperationException("No StateMap has been set.");
            }
            return context.Current<Func<Type,string>>()!;
        }

        public Dictionary<string, MethodCallExpression[]> GetStateTransitions()
        {
            if (!context.HasStorage<Dictionary<string, MethodCallExpression[]>>())
            {
                throw new InvalidOperationException("No StateTransitionsLookup has been set.");
            }
            return context.Current<Dictionary<string, MethodCallExpression[]>>()!;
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

        public Func<MethodCallExpression, string> GetTransitionMap()
        {
            if (!context.HasStorage<Func<MethodCallExpression,string>>())
            {
                throw new InvalidOperationException(
                    "No TransitionMap has been stored.");
            }
            return context.Current<Func<MethodCallExpression,string>>()!;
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
            return provider.GetRequiredService<ICaptureTransitionHandler>();
        }

        public Func<string, MethodCallExpression> GetTransitionInverseMap()
        {
            if (!context.HasStorage<Func<string, MethodCallExpression>>())
            {
                throw new InvalidOperationException(
                    "No InverseTransitionMap has been stored.");
            }
            return context.Current<Func<string, MethodCallExpression>>()!;
        }
    }
}
