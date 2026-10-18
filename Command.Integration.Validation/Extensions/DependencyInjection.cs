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
using Command.Integration.Validation.ExceptionalConditions;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Command.Integration.Validation.ExceptionalConditions.Builders.Implementation;
using Command.Integration.Validation.ExceptionBuilder;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Validation.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddExceptionalConditionServices(
            this IServiceCollection services)
        {
            // exceptional condition builders
            services.AddTransient<IDelegateSelector, DelegateSelector>();
            services.AddTransient<IParameterSelector, ParameterSelector>();
            services.AddTransient<IArgumentBuilder, ArgumentBuilder>();
            services.AddTransient<IDelegateSelectorInternal, DelegateSelectorInternal>();
            services.AddSingleton<IExceptionalConditionBuilderContext, ExceptionalConditionBuilderContext>();
            services.AddTransient<IOnHandler, OnHandler>();
            services.AddTransient<IWithParameterHandler, WithParameterHandler>();
            services.AddTransient<IArgumentHandler,ArgumentHandler>();
            services.AddTransient<IBuildHandler, BuildHandler>();
            services.AddTransient<IExceptionalConditionBuildHandler, ExceptionalConditionBuildHandler>();

            // validation bridge service terminal
            services.AddTransient<BuildExceptionTerminal>();
            services.AddTransient<IExceptionBuildHandler, ExceptionBuildHandler>();
            services.AddSingleton<IValidationRuleBuilder, ValidationExceptionBuilder>();
            services.AddSingleton<IExceptionBuilderContext, ExceptionBuilderContext>();
            services.AddTransient<IOnForParameterHandler, OnForParameterHandler>();
            services.AddTransient<IOnAndHandler, OnAndHandler>();
            services.AddTransient<IOnNotHandler, OnNotHandler>();
            services.AddTransient<IOnOnHandler, OnOnHandler>();
            services.AddTransient<IOnOrHandler, OnOrHandler>();
            services.AddTransient<IOnThrowWhenHandler, OnThrowWhenHandler>();
            services.AddTransient<IOnWithArgumentHandler, OnWithArgumentHandler>();
            services.AddTransient<IValidationRule, RequestPayloadValidator>();
            // 1. Scan for IExceptionalCondition implementation and register with intermediate
            //    (with matching generic argument list) interface

            var exceptionalConditionTypes = ScanImplementations(typeof(IExceptionalCondition<>));

            foreach (var match in exceptionalConditionTypes)
            {
                services.AddTransient(match);
            }

            // 2. Register the open-generic factory definition cleanly in Microsoft DI
            services.AddTransient(typeof(IExceptionalConditionFactory<>), typeof(ExceptionalConditionFactory<>));

            return services;
        }

        private static IEnumerable<Type> ScanImplementations(Type serviceType)
        {
            var implemtationTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract);
            var genericImplementationTypes = implemtationTypes.Where(
                t => t.IsGenericType && t.GetInterfaces().Any(
                    i => i.IsGenericType && i.GetGenericTypeDefinition() == serviceType));
            var nonGenericImplementationTypes = implemtationTypes.Where(
                t => !t.IsGenericType && t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == serviceType));

            return genericImplementationTypes.Union(nonGenericImplementationTypes);
        } 
    }
}
