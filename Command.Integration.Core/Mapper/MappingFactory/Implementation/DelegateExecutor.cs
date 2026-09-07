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

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class DelegateExecutor<TDelegate>(IMappingFactoryContext context)
        : IDelegateExecutor<TDelegate>
        where TDelegate : Delegate
    {
        // use this if the delegate is of Func type
        public object? Create<TTarget>(TTarget instance, params (string argumentName, Type argumentType, object source)[] arguments)
        {
            var handler = context.GetDelegateInvocationHandler();
            return handler.Create<TTarget,TDelegate>(context, instance, arguments);
        }

        public void Execute<TTarget>(TTarget instance, params (string argumentName, Type argumentType, object source)[] arguments)
        {
            var handler = context.GetDelegateInvocationHandler();
            handler.Create<TTarget,TDelegate>(context, instance, arguments);
        }

        // Note that targetArgumentName is the method's parameter name representing
        // a value in the delegates execution argument list. Obviously the compiler
        // enforces uniqueness inside the delegate 
        public IDelegateExecutor<TDelegate> Map<TArgument, TSource>(
            string targetArgumentName, Expression<Func<TSource, TArgument>> mapper)
        {
            // MappingArgumentFactory converts the mapping by creating to a factory
            // method Func<TSource,TArgument) presented as Func<object,object>
            // effectively extracting the argument value from the source in accordance
            // the mapping specified by the client 
            var factory = context.GetMappingArgumentFactory();
            var function = factory.CreateMap(context,
                mapper.Parameters.Single(), mapper.Body);

            // we store the function to context to retrive it when we need to execute
            // the delegate
            context.AddMappingFunction(typeof(TSource), targetArgumentName, function);

            return this;
        }

        // this is an overload in which TArgument represents an action delegate
        // with no arguments (Action) or a single argument delegate Action<TParameter>
        public IDelegateExecutor<TDelegate> Map<TDelegateParameter, TSource, TSourceParameter>(
            string targetArgumentName, Expression<Func<TSource, Action<TSourceParameter>>> mapper)
            where TSource: class, IDelegateSource<TDelegateParameter,TSourceParameter>
        {
            // MappingArgumentFactory converts the mapping by creating to a factory
            // method Func<TSource,TArgument) presented as Func<object,object>
            // effectively extracting the argument value from the source in accordance
            // the mapping specified by the client 
            var factory = context.GetMappingArgumentFactory();
            var function = factory.CreateMap<TDelegateParameter, TSource, TSourceParameter>(
                context,mapper.Parameters.Single(), mapper.Body);

            // we store the function to context to retrieve it when we need to execute
            // the delegate
            context.AddMappingFunction(typeof(TSource), targetArgumentName, function);

            return this;
        }

        IDelegateExecutor<TDelegate> IDelegateExecutor<TDelegate>.Map<
            TTargetDelegate>(
                string targetArgumentName,
                IEventSinkSource<TTargetDelegate> sink)
        {
            // MappingArgumentFactory converts the mapping by creating to a factory
            // method Func<TSource,TArgument) presented as Func<object,object>
            // effectively extracting the argument value from the source in accordance
            // the mapping specified by the client 
            var factory = context.GetMappingArgumentFactory();
            var function = factory.CreateDelegateMap<TTargetDelegate>(
                context, sink);

            // we store the function to context to retrive it when we need to execute
            // the delegate
            context.AddMappingFunction(sink.GetType(), targetArgumentName, function);

            return this;
        }

        IDelegateExecutor<TDelegate> IDelegateExecutor<TDelegate>.Select<TTarget>(
            Expression<Func<TTarget, TDelegate>> selector)
        {
            // call the handler the selected delegate
            var handler = context.GetDelegateSelectionHandler();

            // discover and create a mapping to the generated data type sufficient
            // to store the data needed to invoke the delegate. Note that, the call to
            // data-store-service method ConfigureMethodCall to get a map is Idempotent.
            handler.ExtractMethodInfo(context,selector);

            return this;
        }
    }
}
