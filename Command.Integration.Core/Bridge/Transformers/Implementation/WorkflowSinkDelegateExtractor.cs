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
using Command.Integration.Core.Bridge.Transformers.DTO;
using Command.Integration.Core.Mapper.MappingFactory;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{
    internal class WorkflowSinkDelegateExtractor(
        IServiceBridgeContext context, 
        IServiceScopeFactory scopeFactory)
        : ISinkDelegateExtractor
    {
        TTargetDelegate ISinkDelegateExtractor.CreateSinkDelegateFactory<
            TTargetDelegate>(Type eventType)
        {
            MethodInfo invokeMethod = typeof(TTargetDelegate).GetMethod("Invoke")
                ?? throw new InvalidOperationException("Invalid target delegate.");

            // 1. Capture the server's runtime arguments (e.g., Transition t)
            ParameterExpression[] serverParams = [..invokeMethod.GetParameters()
                .Select(p => Expression.Parameter(p.ParameterType, p.Name))];

            // 2. Box the server arguments into a flat object[] array expression
            Expression[] boxedServerArgs = [..serverParams
                .Select(p => Expression.Convert(p, typeof(object)))];
            NewArrayExpression runtimeArrayExpression = Expression.NewArrayInit(typeof(object), boxedServerArgs);

            // 3. Resolve the unified methods on the interface, NOT a constant instance
            Type interfaceType = typeof(IEventSinkSource<>).MakeGenericType(typeof(TTargetDelegate));
            MethodInfo handleMethod = interfaceType.GetMethod(nameof(IEventSinkSource<TTargetDelegate>.Handle))!;

            // 4. We shall resolve, at runtime the sink handling the callback. and get its handler
            //    to provide the delegate that will be called when the target delegate is invocked
            MethodInfo resolverMethod = typeof(WorkflowSinkDelegateExtractor)
                .GetMethod(nameof(GetSourceDelegateFactory), 
                BindingFlags.Static | BindingFlags.NonPublic)!;

            // Generates the IL execution body: 
            // ResolveAndExecutePipeline(rootProvider, transientEventType, runtimeArray, convertMethod, handleMethod)
            MethodCallExpression runtimeExecutionBlock = Expression.Call(
                resolverMethod,
                Expression.Constant(eventType),
                runtimeArrayExpression,
                Expression.Constant(context),
                Expression.Constant(scopeFactory),
                Expression.Constant(handleMethod)
            );

            // 5. Compile the outer lambda that Stateless/Servers hold onto permanently
            LambdaExpression outerServerLambda = Expression.Lambda(
                typeof(TTargetDelegate),
                runtimeExecutionBlock,
                serverParams
            );

            return (TTargetDelegate)outerServerLambda.Compile();
        }


        private static void GetSourceDelegateFactory(
            Type eventType,
            object[] rawArgs,
            IServiceBridgeContext context,
            IServiceScopeFactory scopeFactory,
            MethodInfo handleMethod)
        {
            // During configuration there are to facts that could be established
            //  -   Whether or not the handler is a composite handler and what type of
            //      event (state, transition, withpayload, guarded, internal), the is
            //      sufficient to determine the component
            //  -   Whether or not the callback has a payload or not. The detail of the
            //      payload is only determined at runtime, as it depends on the exact
            //      trnsition that caused the event
            
            //  1.  Determine if the handler is composite
            //      Note that all our event classes are drived from some base class.
            //      specifically event composits inherit the abstract CompositeEventBase
            //      which we know is generic, with staticaly closed generic argument,
            //      provided in the definition of eventType.
            bool inheritedFromGeneric = eventType.BaseType != null
                && eventType.BaseType.IsGenericType;
            var eventDelegate = eventType.BaseType?.GenericTypeArguments[0] ?? null;
            if (inheritedFromGeneric && typeof(IEventComposite<>)
                .MakeGenericType(eventDelegate!).IsAssignableFrom(eventType.BaseType!))
            {
                //  1.  acquire the composite from context
                var composite = context.GetEventComposite(eventType);

                var retObject = handleMethod.Invoke(composite, [rawArgs])!;
            }
            else
            {
                // this is a machine wide event and knows how to handle it self
                // its handler is resolved inside a temporary scope
                GetTransientDelegatFactory(eventType, rawArgs, scopeFactory, handleMethod);
            }
        }

        // configuration time process is needed to produce a handler delegate to map with the event
        // source.

        // targetDelegateArgs is a flattened argument list of a handler the event source expects
        // scopeFactory is used to resolve IEventSourceSink within short lived scope. Since it
        // only lasts the call the IEventSourceSink object should not maintain data for porposees
        // outside this scope
        private static void GetTransientDelegatFactory(
            Type targetType,
            object[] rawArgs,
            IServiceScopeFactory scopeFactory,
            MethodInfo handleMethod)
        {
            using(var scope = scopeFactory.CreateScope())
            {
                // resolve the IEventSinkSource transient service, to invke convert and handle
                // methods
                var sink = scope.ServiceProvider.GetRequiredService(targetType);

                //  now invoke the handler congiguration context to produce the
                //  expected target delegate
                var retObject = handleMethod.Invoke(sink, [rawArgs])!;
            }
        }
    }
}
