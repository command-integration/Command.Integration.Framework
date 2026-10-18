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
using Command.Integration.Validation.DTO;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class ExceptionBuildHandler
        : IExceptionBuildHandler
    {
        public Func<MethodInfo, object?[], Exception> Build(
            IExceptionBuilderContext context,
            IServiceScopeFactory scopeFactory)
        {
            // 1. Get state data
            ExceptionBuilderState state = context.GetExceptionBuilderState();
            
            // 2. get exceptional conditions builder context
            var conditionBuilderContext = context.GetExceptionalConditionBuilderContext();

            // 3. define input parameters
            var methodParameter = Expression.Parameter(typeof(MethodInfo), "method");
            var argumentsParameter = Expression.Parameter(typeof(object?[]), "args");

            // 4. create a variable to store the first exception encountered
            var exceptionVariable = Expression.Variable(typeof(Exception),"exception");
            var initExceptionExpression = Expression.Assign(
                exceptionVariable,
                Expression.Constant(null, typeof(Exception)));

            // 5. create a variable to store evaluation of the evolving rule
            var validationVariable = Expression.Variable(typeof(bool), "validation");
            var initValidationExpression = Expression.Assign(
                validationVariable,
                Expression.Constant(true));

            // 6. each proposition is resolved and evaluated. Then 
            // it is applied to the validation rule with appropriate
            // logical connectors
            MethodInfo genericFactoryMethod = typeof(ExceptionBuilderHelpers)
                .GetMethod(nameof(ExceptionBuilderHelpers.GetExceptionCondition),
                    BindingFlags.Static | BindingFlags.Public)!;

            MethodInfo isValidMethod = typeof(IValidationRule)
                .GetMethod(nameof(IValidationRule.IsValid))!;


            var conditionExpressions = state.ExceptionalConditions
                .Select(condition => CreateExceptionalConditionLambda(
                    context,genericFactoryMethod, isValidMethod, 
                    condition, methodParameter, argumentsParameter,
                    validationVariable, exceptionVariable));

            // create the validation rule delegate function and store it to the
            // ValidationRule delegates cache

            // create lambda expression body
            BlockExpression lambdaBody;
            lambdaBody = Expression.Block(
                [exceptionVariable, validationVariable],
                [
                    // initialize the exception variable
                    initExceptionExpression,

                    // declare validation variable
                    validationVariable,

                    // initialize the validation variable
                    initValidationExpression,

                    // spread the validity test expressions
                    .. conditionExpressions.Select(l=>
                        Expression.Assign(
                            exceptionVariable,
                            Expression.Invoke(
                                l,
                                methodParameter, 
                                argumentsParameter
                            )
                        )
                    ).ToArray(),

                    // return exception
                    exceptionVariable
                ]
            );

            // create the validation rule
            return Expression.Lambda<Func<MethodInfo, object?[], Exception>>(
                    lambdaBody, 
                    methodParameter, 
                    argumentsParameter)
                .Compile();

            // store to validation rules cache
            //ValidationRulesCache.Add(state.ValidationTarget, validationRuleDelegate);
        }

        private Expression<Func<MethodInfo, object?[], Exception>> 
            CreateExceptionalConditionLambda(
                IExceptionBuilderContext context,
                MethodInfo genericFactoryMethod,
                MethodInfo isValidMethod,
                ExceptionalConditionNode condition,
                ParameterExpression methodParameter,
                ParameterExpression argumentsParameter,
                ParameterExpression validationVariable,
                ParameterExpression exceptionVariable
            )
        {
            // 6. each proposition is resolved and evaluated. Then 
            // it is applied to the validation rule with appropriate logical connectors

            // define local variables
            ParameterExpression exceptionalCondition = Expression.Variable(
                typeof(IExceptionalCondition<>).MakeGenericType(condition.ExceptionType),
                "condition"
            );
            ParameterExpression isValidCondition = Expression.Variable(typeof(bool), "isValid");

            // close the generic factory method with the specific exception type
            var factoryMethod = genericFactoryMethod.MakeGenericMethod(condition.ExceptionType);

            // acquire the ExceptionType(string message) constructor
            var exceptionConstructor = condition.ExceptionType
            .GetConstructor([typeof(string)])!;

            // 1. check if there is any negation operator and apply it to the
            // isValidCondition local variable
            var negationExpression = Expression.Constant(condition.HasNot, typeof(bool));

            BlockExpression conditionInnerLambdaBody = Expression.Block(
                // local variables
                [exceptionalCondition, isValidCondition],

                // call the factory method, create lambda expression on it and invoke the lambda
                // to obtain the desired IExceptionalCondition service, which would be stored
                // in the exceptionCondition variable
                Expression.Assign(
                    exceptionalCondition,
                    Expression.Invoke(
                        Expression.Lambda(
                            Expression.Call(
                                factoryMethod,
                                Expression.Constant(context),
                                Expression.Constant(condition.ConditionId)
                            )
                        )
                    )
                ),

                // evaluate the condition with the input parameters by calling its IsValid method
                // store the result in the isValidCondition local variable
                Expression.Assign(
                    isValidCondition,
                    Expression.Invoke(
                        Expression.Lambda(
                            Expression.Call(
                                exceptionalCondition,
                                isValidMethod,
                                methodParameter,
                                argumentsParameter
                            )
                        )
                    )
                ),

                // flip the proposition validity if there is negation
                Expression.IfThen(
                    negationExpression,
                    Expression.Assign(
                        isValidCondition,
                        Expression.Not(isValidCondition)
                    )
                ),

                // 2. apply the proposition to validation rule with the appropriate connector            
                Expression.IfThenElse(
                    Expression.Constant(condition.HasOr),
                    Expression.OrAssign(validationVariable, isValidCondition),
                    Expression.AndAssign(validationVariable, isValidCondition)
                ),

                // test validationVariable to detect if it has changed to false,
                // if so we have encountered the first invalid proposition
                Expression.IfThen(
                    // the condition for the encounter of the first invalid proposition
                    Expression.And(
                        Expression.Equal(
                            exceptionVariable,
                            Expression.Constant(null, typeof(Exception))
                        ),
                        Expression.IsFalse(validationVariable)
                    ),

                    // when the first invalid proposition is detected create an exception
                    // and store it to exception variable. Not the error message reflect
                    // whether or not the negation operator has been applied
                    Expression.Assign(
                        exceptionVariable,
                        Expression.Convert(
                            Expression.New(
                                exceptionConstructor,
                                Expression.Condition(
                                    negationExpression,
                                    Expression.Property(
                                        exceptionalCondition,
                                        nameof(IExceptionalCondition<Exception>.NegativeMessage)
                                    ),
                                    Expression.Property(
                                        exceptionalCondition,
                                        nameof(IExceptionalCondition<Exception>.Message)
                                    )
                                )
                            ),
                            typeof(Exception)
                        )
                    )
                ),

                // make sure the returned value is of Exception Type
                exceptionVariable

            // end of lambda body block
            );

            // create step's lambda
            return Expression.Lambda<Func<MethodInfo, object?[], Exception?>>(
                conditionInnerLambdaBody, methodParameter, argumentsParameter)!;

        }
    }
}
