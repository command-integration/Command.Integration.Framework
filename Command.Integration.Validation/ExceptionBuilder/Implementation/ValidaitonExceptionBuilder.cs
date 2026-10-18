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
using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class ValidationExceptionBuilder(IExceptionBuilderContext context)
        : IValidationRuleBuilder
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
    }
}
