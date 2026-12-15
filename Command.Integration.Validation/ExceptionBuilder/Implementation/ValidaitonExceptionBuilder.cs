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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Exceptions;
using Command.Integration.StateMachine;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    public class ValidationExceptionBuilder : IValidationRuleBuilder, IServiceBridgeTerminal,IDisposable
    {
        private readonly IExceptionBuilderContext _context;
        private readonly IServiceBridgeTerminal _terminal;
        public ValidationExceptionBuilder(IExceptionBuilderContext context)
        {
            _context = context;
            _terminal = new BuildExceptionTerminal(context);
        }

        public string Name => _context.GetName();

        public bool IsGate => true;

        public void OnOn(MethodInfo target) 
        {
            IOnOnHandler handler = _context.GetOnOnHandler();
            handler.On(_context, target);
        }

        public void OnForParameter(string parameterName)
        {
            var handler = _context.GetOnForParameterHander();
            handler.ForParameter(_context, parameterName);
        }

        public void OnThrowWhen(Type exception, string conditionId)
        {
            IOnThrowWhenHandler handler = _context.GetOnThrowWhenHandler();
            handler.OnThrowWhen(
                _context,
                exception,
                conditionId);
        }


        // forward with the  default exception (ArgumentException)
        public void OnThrowWhen(string conditionId)
        {
            OnThrowWhen(typeof(ArgumentException), conditionId);
        }

        public void OnThrowWhen(Type exception, string parameterName, string conditionId)
        {
            OnForParameter(parameterName);
            OnThrowWhen(exception, conditionId);
        }


        // forward with the  default exception (ArgumentException)
        public void OnThrowWhen(string parameterName, string conditionId)
        {
            OnThrowWhen(typeof(ArgumentException), parameterName, conditionId);
        }

        public void OnAnd()
        {
            IOnAndHandler handler = _context.GetOnAndHandler();
            handler.OnAnd(_context);
        }

        public void OnOr()
        {
            IOnOrHandler handler = _context.GetOnOrHandler();
            handler.OnOr(_context);
        }

        public void OnNot()
        {
            IOnNotHandler handler = _context.GetOnNotHandler();
            handler.OnNot(_context);
        }

        public void OnWithArgument(object? comparisonValue)
        {
            IOnWithArgumentHandler handler = _context.GetOnWithArgumentHandler();
            handler.Argument(_context, comparisonValue);
        }

        public void OnWithArgument(Type sourceModuleType, MethodInfo predicateMethod, 
            string[] parameterNames)
        {
            IOnWithArgumentHandler handler = _context.GetOnWithArgumentHandler();
            handler.Argument(_context, sourceModuleType, predicateMethod, parameterNames);
        }

        public void OnWithArgument(
            Type sourceModuleType, MethodInfo comparisonValueMethod)
        {
            IOnWithArgumentHandler handler = _context.GetOnWithArgumentHandler();
            handler.Argument(_context, sourceModuleType, comparisonValueMethod);
        }

        public void OnThrowWhen(Type openImplementationType, Type exception)
        {
            IOnThrowWhenHandler handler = _context.GetOnThrowWhenHandler();
            handler.OnThrowWhen(
                _context, openImplementationType, exception);
        }

        public void OnThrowWhen(Type openImplementationType)
        {
            OnThrowWhen(openImplementationType, typeof(ArgumentException));
        }

        public void 
            Subscribe()
        {

            var callbackCoordinator = _context.GetCallbackCoordinator();

            var eventMethodExpression = ((Expression<Func<IValidation, Func<MethodInfo, ITarget>>>)
                (v => v.On));

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IValidation,
                Func<MethodInfo, ITarget>, IValidationRuleBuilder, Action<MethodInfo>>(
                v => v.On, b => b.OnOn, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ITarget,
                Func<string, ICondition>, IValidationRuleBuilder, Action<string>>(
                    t => t.ForParameter, b => b.OnForParameter, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, ICondition>, IValidationRuleBuilder, Action<string>>(
                    t => t.ForParameter, b => b.OnForParameter, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<object, ICondition>, IValidationRuleBuilder, Action<object?>>(
                    c => c.WithArgument, b => b.OnWithArgument, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Type, MethodInfo, string[], ICondition>,
                IValidationRuleBuilder, Action<Type, MethodInfo, string[]>>(
                    t => t.WithArgument, b => b.OnWithArgument, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Type, MethodInfo, ICondition>,
                IValidationRuleBuilder, Action<Type, MethodInfo>>(
                    t => t.WithArgument, b => b.OnWithArgument, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<Type, string, IExpression>,
                IValidationRuleBuilder, Action<Type, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, IExpression>, IValidationRuleBuilder, Action<string>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ICondition,
                Func<Type, Type, IExpression>, IValidationRuleBuilder, Action<Type, Type>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ICondition,
                Func<Type, IExpression>, IValidationRuleBuilder, Action<Type>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ITarget,
                Func<Type, string, string, IExpression>,
                IValidationRuleBuilder, Action<Type, string, string>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, ITarget,
                Func<string, string, IExpression>,
                IValidationRuleBuilder, Action<string, string>>(
                    t => t.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<Type, string, IExpression>,
                IValidationRuleBuilder, Action<Type, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, IExpression>,
                IValidationRuleBuilder, Action<string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IOperator,
                Func<string, string, IExpression>, IValidationRuleBuilder,
                Action<string, string>>(
                    o => o.ThrowWhen, b => b.OnThrowWhen, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IExpression,
                Func<IOperator>, IValidationRuleBuilder, Action>(
                    o => o.Or, b => b.OnOr, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnEntryFrom, IExpression,
                Func<IOperator>, IValidationRuleBuilder, Action>(
                    o => o.And, b => b.OnAnd, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<ICondition>, IValidationRuleBuilder, Action>(
                    o => o.Not, b => b.OnNot, this);
        }

        public void Dispose()
        {
            var callbackCoordinator = _context.GetCallbackCoordinator();
            callbackCoordinator.Unsubscribe(this);
        }

        public void Clear()
        {
            _context.Clear();
        }

        public void Build()
        {
            _terminal.Build();
        }

        public TTerminal Build<TTerminal>() where TTerminal : class
        {
            return _terminal.Build<TTerminal>();
        }

        public TValue Create<TValue>() where TValue : struct
        {
            return _terminal.Create<TValue>();
        }
    }
}
