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

using Command.Integration.Core.Bridge.Builders;
using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using ErrorManagement;
using Microsoft.Extensions.DependencyInjection;
using System.IO.Compression;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    // ---------------------------------------------------------------------------------
    //  DOCUMENTATION
    // ---------------------------------------------------------------------------------
    // types are stored in KeyValuePair<Type,(TypeSettings)> storage
    // type settings are any parameters associated with type
    // these are OnEntry,OnExit, ..., entryTransitions
    // in order to keep them individually managable let's separate
    // them into individual storage, thus for each type we have
    // Type and KeyValuePair<Type,Setting1>, ...,
    // KeyValuePair<Type, SettingN> storages.
    // This means we have one list storage for all Types: we add
    // (not write) to maintain the list
    // since a maximum of one attribute is associated to a type
    // we maintain a single value storage: we write (not add)
    // attibute values. If there is no storage for a particular
    // setting, the attributes default value (null) is assumed
    // transitions are more complex, because they have their own
    // attributes (transition aware OnEntry and OnExit, and OnEntryFrom)
    // Further more they are defined as one-to-many relationship
    // on states, which may also have guards defined on them
    // for this reason transitions are defined on their own list storage
    // Here is the process for maintenance of storage for FSM configuration
    // We shall create three separate storage subsystems.
    // 1. the master bridge-context subsystem
    //      - maintains overall FSM state
    //      - serves as facade to the bridge context (abstraction of the
    //        bridge context)
    //      - coordinates storage operations affecting the state-context
    //        and transition-context subsystems
    // 2. the state bridge-context subsystem
    //      - maintains state specific storage independetly
    //      - supports SubstateOf, Permit
    //      - supports transition agnostic callback OnActivate, OnDeactivate,
    //        OnEntry, OnExit
    // 3. the transition bridge-context subsyste,
    //      - maintains transition specirif storage independently
    //      - supports AddTransition, Permit, AddGuard operations
    //      - supports transition aware callbacks: AddOnEntryFrom, 
    //----------------------------------------------------------------------------------
    ///TODO: Consolidate SampleBridgeBuilderContext documentation
    //----------------------------------------------------------------------------------
    internal class BridgeBuilderContext(IServiceProvider provider)
        : IBridgeBuilderContext
    {
        public const string START_STATE = "StartState";
        private readonly IContext _context = provider.GetRequiredService<IContext>();
        private readonly INameService _nameService = 
            provider.GetRequiredService<INameService>();
        private readonly IBridgeBulderStateContext _stateContext = 
            provider.GetRequiredService<IBridgeBulderStateContext>();
        private readonly IBridgeBuilderTransitionContext _transitionContext =
            provider.GetRequiredService<IBridgeBuilderTransitionContext>();

        public void AddTerminal(Type stateType)
        {
            _stateContext.CreateState(_context, stateType, true);
        }

        public void CreateOnTransitionCompleted(string name)
        {
            CreateWorkflowIfDoesnotExist();
            var settings = _context.GetStoredSettings<string>();
            settings.Add(_context, string.Empty, name, BridgeConstants.REQUIRED_EVENT);
        }

        public void CreateOnTransitioned(string name)
        {
            CreateWorkflowIfDoesnotExist();
            var settings = _context.GetStoredSettings<string>();
            settings.Add(_context, string.Empty, name, BridgeConstants.REQUIRED_EVENT);
        }

        public Type[] GetAllTerminalStates()
        {
            return [..
                _stateContext.GetAllTerminalStates(_context)];
        }
        public Type[] GetAllNonTerminalStates()
        {
            return [..
                _stateContext.GetAllNonTerminalStates(_context)];
        }

        public IBridgeTriggerBuilder GetTriggerBuilder()
        {
            return provider.GetRequiredService<IBridgeTriggerBuilder>();
        }

        void IBridgeBuilderContext.AddNonTerminal(Type nonTerminalType)
        {
            _stateContext.CreateState(_context, nonTerminalType);
        }

        void IBridgeBuilderContext.CreateStartState(Type startState)
        {
            CreateWorkflowIfDoesnotExist();
            
            // adding to workflow
            var settings = _context.GetStoredSettings<string>();
            settings.CreateSetting(
                _context, string.Empty,
                START_STATE, startState);

            // assuming this is where the start state (as non-terminal) is created;
            _stateContext.CreateState(_context, startState);
        }

        public IBridgeStateBuilder<TInterface> GetNonTerminalStateBuilder<TInterface>()
        where TInterface : class, IState
        {
            return provider.GetRequiredService<IBridgeStateBuilder<TInterface>>();
        }
        public IBridgeTerminalStateBuilder<TData> GetTerminalStateBuilder<TData>()
        {
            return provider.GetRequiredService<
                IBridgeTerminalStateBuilder<TData>>();
        }
        public IBridgeTerminalStateBuilder GetTerminalStateBuilder()
        {
            return provider.GetRequiredService<
                IBridgeTerminalStateBuilder>();
        }

        private void CreateWorkflowIfDoesnotExist()
        {
            //we need only one such record. it is only used
            //to setup settings
            if (!_context.HasStorage<WorkflowConfigurationData?>())
            {
                _context.Store<string,WorkflowConfigurationData?>(
                    key => string.Empty,
                    null);
            }
        }

        public TSetting? GetSetting<TKey, TParameter, TSetting>(
            TKey key, TParameter parameter)
            where TKey : notnull
        {
            if (typeof(TKey) == typeof(string))
            {
                var settings = _context.GetStoredSettings<TKey>();
                return settings.GetSetting<TParameter, TSetting>(
                    _context, key, parameter);
            }
            if (typeof(TKey) == typeof(Type))
            {
                return _stateContext.GetSetting<TParameter, TSetting>(
                    _context, (key as Type)!, parameter);
            }
            if(typeof(TKey) == typeof(MethodCallExpression))
            {
                return _transitionContext.GetSetting<TParameter, TSetting>(
                    _context, (key as MethodCallExpression)!, parameter);
            }
            throw new NotSupportedException(
                $"Supported TKey types are {typeof(Type).GetFullName()} " +
                $" and {typeof(string).GetFullName()}.");
        }

        public void AddSetting<TKey, TParameter, TSetting>(TKey key, TParameter parameter,
            TSetting setting) where TKey : notnull
        {
            CreateWorkflowIfDoesnotExist();
            var settings = _context.GetStoredSettings<TKey>();
            settings.CreateSetting(_context, key, parameter, setting);
        }

        public void CreateTransition(MethodCallExpression transition)
        {
            var transitionName = _nameService.CreateName(transition);
            _stateContext.PermitTransition(
                _context,transitionName,transition);
            _transitionContext.CreateTransition(
                _context,transitionName,transition);
        }

        public INameService GetNameService()
        {
            return provider.GetRequiredService<INameService>();
        }

        public void AddGuard(
            MethodCallExpression transition, 
            Func<bool> condition)
        {
            var parameter = nameof(TriggerConfigurationData.Guard);
            _transitionContext.AddSetting(
                _context, transition, parameter,condition);
        }

        public void AddGuardWP(
            MethodCallExpression transition, 
            Func<object[], bool> condition)
        {
            var parameter = nameof(TriggerConfigurationData.Guard);
            _transitionContext.AddSetting(
                _context, transition, parameter,condition);
        }

        public MethodCallExpression[] GetAllTriggers()
        {
            return [.._transitionContext.GetAll(_context)];
        }

        public MethodCallExpression[] GetStateTransitions(Type stateType)
        {
            return [.._stateContext.GetTransitons(
                _context, stateType)];
        }

        public IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TKey, TParameter, 
            TSetting>(TKey key) where TKey : notnull
        {
            if (typeof(TKey) == typeof(string))
            {
                var settings = _context.GetStoredSettings<string>();
                return settings.GetAllSettings<TParameter, TSetting>(
                    _context, k => k == string.Empty);
            }
            if (typeof(TKey) == typeof(Type))
            {
                return _stateContext.GetAllSettings<TParameter, TSetting>(
                    _context, (Type)(object)key);
            }
            throw new NotSupportedException(
                $"Supported TKey types are {typeof(Type).GetFullName()} " +
                $" and {typeof(string).GetFullName()}.");
        }

        public Func<bool>? GetGuard(MethodCallExpression transition)
        {
            var nameService = GetNameService();
            var transitionName = nameService.CreateName(transition);
            return _transitionContext.GetSetting<string, Func<bool>>(
                _context, transition, transitionName);
        }
        public Func<object[], bool>? GetGuardWP(MethodCallExpression transition)
        {
            var nameService = GetNameService();
            var transitionName = nameService.CreateName(transition);
            return _transitionContext.GetSetting<string,Func<object[], bool>>(
                _context, transition, transitionName);
        }

        public IBridgeBuilderStateHandler GetBridgeBuilderStateHandler()
        {
            return provider.GetRequiredService<IBridgeBuilderStateHandler>();
        }

        public IBridgeBuilderHandler GetBridgeBuilderHandler()
        {
            return provider.GetRequiredService<IBridgeBuilderHandler>();
        }

        public void SetMaximumSequenceLength(int maximumSequenceLength)
        {
            CreateWorkflowIfDoesnotExist();

            // adding to workflow
            var settings = _context.GetStoredSettings<string>();
            settings.CreateSetting(
                _context, string.Empty,
                nameof(ClientBridgeConfiguration.MaximumSequenceLength), 
                maximumSequenceLength);

        }

        IFSMDiscoverer<TState> IBridgeBuilderContext.GetFSMDiscoverer<TState>()
        {
            return provider.GetRequiredService<IFSMDiscoverer<TState>>();
        }

        public void CreateTransition(MethodCallExpression transition,
            Action<MethodCallExpression> transitionEventHandler)
        {
            var nameService = GetNameService();
            _transitionContext.AddSetting(_context, transition, 
                nameof(TriggerConfigurationData.OnTransitionWP),
                transitionEventHandler);
        }

        public void CreateTransition(MethodCallExpression transition, 
            Action transitionEventHandler)
        {
            var nameService = GetNameService();
            var transitionName = nameService.CreateName(transition);
            _transitionContext.CreateTransition(_context,transitionName,
                transition);
            _transitionContext.AddSetting(_context, transition,
                transitionName, transitionEventHandler);
        }

        public void AddOnTransitionWP(MethodCallExpression methodCall)
        {
            var name = nameof(TriggerConfigurationData.OnTransitionWP);
            _transitionContext.AddSetting(_context, methodCall,
                name, BridgeConstants.REQUIRED_EVENT);
        }

        public void AddOnTransition(MethodCallExpression methodCall)
        {
            var name = nameof(TriggerConfigurationData.OnTransition);
            _transitionContext.AddSetting(_context, methodCall, name,
                BridgeConstants.REQUIRED_EVENT);
        }

        public bool HasCallback(MethodCallExpression transition, string name)
        {
            var settings = _context.GetStoredSettings<MethodCallExpression>();
            var transtionSettings = settings.GetAllSettings<string, string>(
                _context,Comparer(transition));
            return transtionSettings.Any(kvp =>kvp.Key == name);
        }

        public bool HasCallback(string name)
        {
            var settings = _context.GetStoredSettings<string>();
            return settings.GetAllSettings<string,string>(_context, _ => true)
                .Any(kvp => kvp.Key == name);
        }

        public bool HasCallback(Type stateType, string name)
        {
            var settings = _context.GetStoredSettings<Type>();
            return settings.GetAllSettings<string, string>(
                _context, s => s == stateType).Any(kvp => kvp.Key == name);
        }

        public void AddOnEntryFrom(Type stateType, MethodCallExpression methodCall)
        {
            var name = nameof(StateConfigurationData.OnEntryFrom);
            _stateContext.AddSetting(_context, stateType, name, methodCall);
        }

        public void AddOnEntryFromWP(Type stateType, MethodCallExpression methodCall)
        {
            var name = nameof(StateConfigurationData.OnEntryFromWP);
            _stateContext.AddSetting(_context, stateType, methodCall,name);
        }

        private Func<MethodCallExpression,bool> Comparer(MethodCallExpression desiredMethodCall)
        {
            return methodCall =>
            {
                var desiredParameters = desiredMethodCall.Method.GetParameters();
                var methodCallParameters = methodCall.Method.GetParameters();
                return methodCall.Object!.Type == desiredMethodCall.Object!.Type
                    && methodCall.Method.ReturnType == desiredMethodCall.Method.ReturnType
                    && methodCall.Method == desiredMethodCall.Method;
                    //&& methodCallParameters.Length == desiredParameters.Length
                    //&& methodCallParameters.Zip(desiredParameters).All(
                    //    zip => zip.First.Name == zip.Second.Name
                    //    && zip.First.ParameterType == zip.Second.ParameterType);
            };
        }
    }
}
