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
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class SinkDelegateExtractor(IServiceProvider rootProvider)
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
            MethodInfo convertMethod = interfaceType.GetMethod(nameof(IEventSinkSource<Delegate>.Convert))!;
            MethodInfo handleMethod = interfaceType.GetMethod(nameof(IEventSinkSource<Delegate>.Handle))!;

            // 4. THE MASTER STROKE: Invoke the runtime resolver method instead of a constant closure.
            // We call a static or instance helper that fetches the fresh transient event from the current scope.
            MethodInfo resolverMethod = typeof(SinkDelegateExtractor)
                .GetMethod(nameof(ResolveAndExecutePipeline), BindingFlags.Static | BindingFlags.NonPublic)!;

            // Generates the IL execution body: 
            // ResolveAndExecutePipeline(rootProvider, transientEventType, runtimeArray, convertMethod, handleMethod)
            MethodCallExpression runtimeExecutionBlock = Expression.Call(
                resolverMethod,
                Expression.Constant(rootProvider),
                Expression.Constant(eventType),
                runtimeArrayExpression,
                Expression.Constant(convertMethod),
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


        // This stable pipeline engine runs at runtime whenever a server event fires
        private static void ResolveAndExecutePipeline(
            IServiceProvider provider,
            Type eventType,
            object[] rawArgs,
            MethodInfo convert,
            MethodInfo handle)
        {
            // Create an isolated runtime scope for long-lived/stateful server safety
            using (var scope = provider.CreateScope())
            {
                // 1. Resolve a pristine, fresh instance of your transient event class
                object transientEventInstance = scope.ServiceProvider.GetRequiredService(eventType);

                // 2. Run your universal array-to-array transformations natively
                object[] convertedArgs = (object[])convert.Invoke(transientEventInstance, new object[] { rawArgs })!;

                // 3. Push it directly to the handler -> central dispatcher
                handle.Invoke(transientEventInstance, new object[] { convertedArgs });
            } // Clean up! The transient event is safely disposed here, preventing memory leaks.
        }
    }
}
