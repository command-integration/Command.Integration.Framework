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

using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class SourceValueExtractorVisitor
        : ISourceValueExtractorVisitor
    {
        public Func<object,object> FindSourceValueFactoryBody(
            Type sourceType,
            Expression sourceMapBody)
        {
            // since all parameters and output of our mapper is required
            // to of object type, we start with an object input and immediately convert
            // to the actual type
            var objSourceParameter = Expression.Parameter(typeof(object), "src");

            //conver to expected type
            var sourceParameter = Expression.Convert(objSourceParameter, sourceType);

            // recover the root of the path used to select the argument value together
            // with any additional parameters to replace hardcoded
            // (constant expressions) the selector has used to navigate to the source
            // values (dummy array index is a very good example)
            
            var visitor = new NullSafeExtractionVisitor(sourceParameter);
            visitor.Visit(sourceMapBody);


            // we assume addOnParams are boxed but we need to box the body
            //(var body, var addOnParams) = visitor.GetResultPipeline();
            var body = visitor.GetResultPipeline();

            var lambdaBody = Expression.Convert(body, typeof(object));

            //creating the lambda expression
            var lambda = Expression.Lambda<Func<object, object>>(
                lambdaBody, objSourceParameter);

            return lambda.Compile();
        }

        // if we call this overload, we know that the argument is of delegate type,
        // like Action<TTargetParam>, which is expected to invoke the related
        // a related source delegate like Action<TSourceParam>
        public Func<object, object> FindSourceValueFactoryBody(
            Type delegateArgumentType,
            Type sourceType,
            Expression sourceMapBody)
        {
            Type argumentDelegateParameterType = delegateArgumentType.GetGenericArguments()[0];
            // first we need to make sure that source supports a conversion method from
            // delegate's argument to the matching delegates argument type

            MethodInfo convertionMethodInfo = sourceType.GetMethod("Convert", [argumentDelegateParameterType])
                ?? throw new InvalidOperationException("Source is required to implement a Convert method");

            // if there is a call to a method on the source and we need to 
            // execute this method when the argument in the delegate is executed
            // we need to define an inner delegate
            MethodInfo sourceMethodInfo = sourceType.GetMethod("Handle")
                ?? throw new InvalidOperationException(
                    "Expected source delegate to match with argument couldn't be found.");

            // since all parameters and output of our mapper is required
            // to of object type, we start with an object input and immediately convert
            // to the actual type
            var objSourceParameter = Expression.Parameter(typeof(object), "src");
            ParameterExpression delegateParameter = Expression.Parameter(
                argumentDelegateParameterType, "argument");

            //conver to expected type
            var sourceParameter = Expression.Convert(objSourceParameter, sourceType);

            // recover the root of the path used to select the argument value together
            // with any additional parameters to replace hardcoded
            // (constant expressions) the selector has used to navigate to the source
            // values (dummy array index is a very good example)

            var visitor = new NullSafeExtractionVisitor(sourceParameter);
            visitor.Visit(sourceMapBody);


            // we assume addOnParams are boxed but we need to box the body
            //(var body, var addOnParams) = visitor.GetResultPipeline();
            var body = visitor.GetResultPipeline();

            // constructing the inner lambda expression (Action<TParam> argument) =>
            // ((Action<TSourceParam>)action)(covert(argument))

            MethodCallExpression delegateParamConversion = Expression.Call(sourceParameter, convertionMethodInfo, delegateParameter);
            MethodCallExpression sourceMethodCall = Expression.Call(sourceParameter, sourceMethodInfo, delegateParamConversion);
            LambdaExpression innerLambda = Expression.Lambda(delegateArgumentType, sourceMethodCall, delegateParameter);

            //  compile inner lambda to obtain delegateTargetArgument instance 
            MethodInfo compiledMethod = typeof(LambdaExpression).GetMethod(
                nameof(LambdaExpression.Compile), Type.EmptyTypes)!;
            MethodCallExpression compileCall = Expression.Call(
                Expression.Constant(innerLambda), compiledMethod);

            // Box it to match the Func<object,object> mapper
            UnaryExpression outerLambdaBody = Expression.Convert(compileCall, typeof(object));

            //creating the outer lambda expression which sould produce the required mapper
            var lambda = Expression.Lambda<Func<object, object>>(
                outerLambdaBody, objSourceParameter);

            return lambda.Compile();
        }


        private class NullSafeExtractionVisitor : ExpressionVisitor
        {
            private readonly Expression _newRootInstance;
            private Expression _currentPipeline;
            private bool _hasNullValueTypeProblem;

            public NullSafeExtractionVisitor(Expression newRootInstance)
            {
                _newRootInstance = newRootInstance;
                _currentPipeline = newRootInstance;
            }

            public Expression  GetResultPipeline()  => _currentPipeline;

            // Dispatcher: Intercepts property and field access
            protected override Expression VisitMember(MemberExpression node)
            {
                // Recursively visit down to the root parameter first
                Visit(node.Expression);

                // Wrap the current state of the pipeline with a null-check before reading the member
                _currentPipeline = CreateNullSafeStep(
                    _currentPipeline,
                    current => Expression.MakeMemberAccess(current, node.Member)
                );

                return node;
            }

            // Dispatcher: Intercepts function/method calls
            protected override Expression VisitMethodCall(MethodCallExpression node)
            {
                // If the compiler attempted to call Delegate.CreateDelegate
                if(node.Method.Name == nameof(Delegate.CreateDelegate))
                {
                    // Analyze arguments to extract the MethodInfo constant if hidden
                    // inside the parameters
                    foreach(var arg in node.Arguments)
                    {
                        Visit(arg);
                    }
                    return node;
                }

                // continue if the client referenced it directly as a method call
                // or preperty expression

                if (node.Object != null)
                {
                    Visit(node.Object);
                    _currentPipeline = CreateNullSafeStep(
                        _currentPipeline,
                        current => Expression.Call(current, node.Method, node.Arguments)
                    );
                }
                else
                {
                    // Handle static methods if they exist in your path
                    _currentPipeline = CreateNullSafeStep(
                        _currentPipeline,
                        current => Expression.Call(node.Method, node.Arguments)
                    );
                }

                return node;
            }

            // Dispatcher: Intercepts array indexing (e.g., array[0])
            protected override Expression VisitBinary(BinaryExpression node)
            {
                if (node.NodeType == ExpressionType.ArrayIndex)
                {
                    Visit(node.Left);
                    _currentPipeline = CreateNullSafeStep(
                        _currentPipeline,
                        current => Expression.ArrayIndex(current, node.Right)
                    );
                    return node;
                }

                return base.VisitBinary(node);
            }

            // Helper: Wraps an operation in a conditional (instance == null ? null : instance.Member)
            private Expression CreateNullSafeStep(Expression instance, Func<Expression, Expression> accessOperation)
            {
                // If the current object type is a ValueType (struct), it can't be null, so access directly
                if (instance.Type.IsValueType)
                {
                    return accessOperation(instance);
                }

                // Generate a unique variable to store intermediate evaluation (avoids double evaluation)
                var variable = Expression.Variable(instance.Type, "temp");
                var assign = Expression.Assign(variable, instance);

                // Define the operation if not null
                var access = accessOperation(variable);

                // Ensure the conditional branch types match (box value types to object if needed)
                var targetType = access.Type;
                Expression defaultValue = targetType.IsValueType
                    ? Expression.Default(targetType)
                    : Expression.Constant(null, targetType);

                var condition = Expression.Condition(
                    Expression.Equal(variable, Expression.Constant(null, instance.Type)),
                    defaultValue,
                    access
                );

                // Combine into a block: { temp = instance; temp == null ? default : temp.Member }
                return Expression.Block(new[] { variable }, assign, condition);
            }

            // Stops processing when hitting the original parameter block
            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node;
            }
        }
    }
}
