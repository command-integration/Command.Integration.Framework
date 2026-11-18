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

using Command.Integration.Core.Exceptions;
using Command.Integration.StateMachine;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    public class ValidationExceptionBuilder(IExceptionBuilderContext context)
        : IValidationRuleBuilder,IDisposable
    {
        public void OnOn(MethodInfo target) 
        { 
            IOnOnHandler handler = context.GetOnOnHandler();
            handler.On(context, target);
        }

        public void OnForParameter(string parameterName)
        {
            IOnForParameterHandler handler = context.GetOnForParameterHander();
            handler.ForParameter(context, parameterName);
        }

        public void OnThrowWhen(Type exception, string conditionId)
        {
            IOnThrowWhenHandler handler = context.GetOnThrowWhenHandler();
            handler.OnThrowWhen(
                context,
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
            IOnAndHandler handler = context.GetOnAndHandler();
            handler.OnAnd(context);
        }

        public void OnOr()
        {
            IOnOrHandler handler = context.GetOnOrHandler();
            handler.OnOr(context);
        }

        public void OnNot()
        {
            IOnNotHandler handler = context.GetOnNotHandler();
            handler.OnNot(context);
        }

        public void OnWithArgument(Type argumentType, object? argument)
        {
            IOnWithArgumentHandler handler = context.GetOnWithArgumentHandler();
            handler.Argument(context,argumentType, argument);
        }

        public void OnWithArgument(Func<object?[],bool> predicate, 
            string[] parameterNames)
        {
            IOnWithArgumentHandler handler = context.GetOnWithArgumentHandler();
            handler.Argument(context, predicate, parameterNames);
        }

        public void OnWithArgument(Type stateType, Type argumentType, 
            object state, string stateDelegateName, string stateArgumentPath)
        {
            IOnWithArgumentHandler handler = context.GetOnWithArgumentHandler();
            handler.Argument(context, stateType, argumentType, 
                state, stateDelegateName, stateArgumentPath);
        }

        public void OnThrowWhen(Type openImplementationType, Type exception)
        {
            IOnThrowWhenHandler handler = context.GetOnThrowWhenHandler();
            handler.OnThrowWhen(
                context, openImplementationType, exception);
        }

        public void OnThrowWhen(Type openImplementationType)
        {
            OnThrowWhen(openImplementationType, typeof(ArgumentException));
        }

        public void Subscribe()
        {
            var callbackCoordinator = context.GetCallbackCoordinator();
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
                Func<Type, object, ICondition>, IValidationRuleBuilder, Action<Type, object?>>(
                    c => c.WithArgument, b => b.OnWithArgument, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Type, Type, object, string, string, ICondition>,
                IValidationRuleBuilder, Action<Type, Type, object, string, string>>(
                    t => t.WithArgument, b => b.OnWithArgument, this);

            callbackCoordinator.Subscribe<
                WorkflowDomain.OnInternal, ICondition,
                Func<Func<object?[], bool>, string[], ICondition>,
                IValidationRuleBuilder, Action<Func<object?[], bool>, string[]>>(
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
            var callbackCoordinator = context.GetCallbackCoordinator();
            callbackCoordinator.Unsubscribe(this);
        }
    }
}
