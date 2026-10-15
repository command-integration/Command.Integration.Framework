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

using Command.Integration.Core.Utility;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class DelegateInvocationHandler
        : IDelegateInvocationHandler
    {
        public object? Create<TTarget, TDelegate>(IMappingFactoryContext context,
            TTarget target,
            params (string argumentName, Type argumentType, object source)[] arguments)
            where TDelegate : Delegate
        {
            var argumentList = GetInvocationList(context, typeof(TDelegate), arguments);
            var nameService = context.GetNameService();
            var delegateName = nameService.CreateName(typeof(TDelegate));
            var delegateFactory = (Func<TTarget,TDelegate>) context.GetDelegate(typeof(TDelegate), delegateName)!;
            var @delegate = delegateFactory(target);
            return @delegate.DynamicInvoke(argumentList);
        }

        public void Execute<TTarget, TDelegate>(IMappingFactoryContext context,
            TTarget target,
            params (string argumentName, Type argumentType, object source)[] arguments)
            where TDelegate : Delegate
        {
            var argumentList = GetInvocationList(context, typeof(TDelegate), arguments);
            var nameService = context.GetNameService();
            var delegateName = nameService.CreateName(typeof(TDelegate));
            var delegateFactory = (Func<TTarget,TDelegate>)context.GetDelegate(typeof(TDelegate), delegateName)!;
            var @delegate = delegateFactory(target);
            @delegate.DynamicInvoke(argumentList);
        }

        private object[] GetInvocationList(IMappingFactoryContext context, 
            Type delegateType,
            params (string argumentName, Type argumentType, object source)[] arguments) 
        {
            var nameService = context.GetNameService();
            var delegateName = nameService.CreateName(delegateType);
            var method = context.GetMethod(delegateType, delegateName);

            //// make sure that method exists (its delegate has been selected before any
            //// attempt is made to invoke it
            //ErrorManagementExtension.Create()
            //    .When(() => method == null)
            //    .Notify(ERRORS.INVALID_OPERATION, "Delegate", "invoked",
            //        "it has been registered through the Select method.")
            //    .Throw<InvalidOperationException>();

            var methodArguments = method!.GetParameters();
            var expectedArguments = methodArguments
                .Where(p=>!p.IsOptional)
                .Select(
                p => p.ParameterType);
            var expectedArgumentList = methodArguments
                .Where(p=>!p.IsOptional)
                .Select(p => $"{p.ParameterType.Name}-{p.Name!}");

            // we want to make sure that all arguments are sourced
            var expectedArgumentsSet = expectedArgumentList.ToHashSet();
            var providedArgumentsSet = arguments.Select(
                a => $"{a.argumentType.Name}-{a.argumentName}").ToHashSet();
            //ErrorManagementExtension.Create()
            //    .When(() => !expectedArgumentsSet.IsSubsetOf(providedArgumentsSet))
            //    .Notify(ERRORS.INVALID_OPERATION, "Delegate", "invoked",
            //        $"its argumentList {string.Join(",", expectedArgumentList)} " +
            //        "has been sourced")
            //    .Throw<InvalidOperationException>();

            // arrange the list of arguments in the order they appear in the delegates
            // method
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.
            (string argumentName, Type argumentType, object source)[] invocationArgumentList = [
                .. methodArguments.Select(a =>
                {
                    var argument = arguments.SingleOrDefault(
                        arg=>arg.argumentType == a.ParameterType && arg.argumentName == a.Name);
                        if(argument.argumentType != null){
                            return argument;
                        }
                    if(argument.argumentType == null && a.IsOptional)
                    {
                        return (a.Name, a.ParameterType, a.DefaultValue);
                    }
                    throw new InvalidOperationException();
                })];
#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.

            // sourcing the arguments
            return BridgeHelpers.BuildArgumentList(context, invocationArgumentList);
        }
    }
}
