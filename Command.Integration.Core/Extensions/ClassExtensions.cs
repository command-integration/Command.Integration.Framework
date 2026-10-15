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
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Extensions
{
    public static class ClassExtensions
    {
        public static MethodCallExpression SelectMethodExpression<TClass,TDelegate>(
            this Expression<Func<TClass,TDelegate>> methodSelector)
            where TClass : class
            where TDelegate : Delegate
        {
            // remove any wrapper around the MethodGroup's MethodCallExpression
            Expression body = methodSelector.Body;
            if(body is UnaryExpression unary 
                && unary.NodeType == ExpressionType.Convert)
            {
                body = unary.Operand;
            }

            // since C# represent method groups in an expression tree as
            // a factory call to CreateDelegate
            if(body is MethodCallExpression createDelegate
               && createDelegate.Method.Name == nameof(MethodInfo.CreateDelegate))
            {
                //the last argument of the method is a constant expression
                //with MethodInfo
                if(createDelegate.Object is ConstantExpression methodConstant
                    && methodConstant.Value is MethodInfo targetMethod)
                {
                    ParameterExpression instanceParam = Expression.Parameter(
                        typeof(TClass), ExtensionConstants.METHODCALL_EXPRESSION_PARAMETER_NAME);
                    ParameterExpression[] methodParams = [.. targetMethod.GetParameters()
                        .Select(p=>Expression.Parameter(p.ParameterType, p.Name))];
                    return Expression.Call(instanceParam, targetMethod, methodParams);
                }
            }
            throw new ArgumentException(nameof(methodSelector) +
                " shall be a delegate, obtained by a direct method group selection.");
        }

        public static Type ToActionDelegate(this MethodCallExpression methodCall, out bool isTerminal)
        {
            if (methodCall == null) throw new ArgumentNullException(nameof(methodCall));

            MethodInfo targetMethod = methodCall.Method;
            Type returnType = targetMethod.ReturnType;

            // Determine if this is a terminal state or a standard state transition
            // It is terminal if it returns void, or returns a type that DOES NOT implement IFluentState
            isTerminal = returnType == typeof(void) || !typeof(IState).IsAssignableFrom(returnType);

            ParameterInfo[] parameters = targetMethod.GetParameters();

            // 1. Generate matching input parameters for the new Action delegate
            ParameterExpression[] lambdaParameters = parameters
                .Select(p => Expression.Parameter(p.ParameterType, p.Name))
                .ToArray();

            // 2. Dynamically determine the matching Action<> generic variant
            Type actionType;
            if (parameters.Length == 0)
            {
                actionType = typeof(Action);
            }
            else
            {
                Type[] typeArgs = parameters.Select(p => p.ParameterType).ToArray();
                actionType = Expression.GetActionType(typeArgs);
            }

            return actionType;
        }
        public static bool IsRecord(this Type type)
        {
            if(type == null)
            {
                return false;
            }

            var hasEqualityContract = type.GetProperty("EqualityContract",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                ?.GetMethod?.GetBaseDefinition()?.DeclaringType == type;

            var hasCloneMethod = type.GetMethods(BindingFlags.Instance | BindingFlags.Public
                | BindingFlags.NonPublic).Any(m => m.Name == "<Clone>$");

            return hasEqualityContract || hasCloneMethod;
        }

    }
}
