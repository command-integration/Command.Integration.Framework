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
using Command.Integration.Core.DTO;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Environment.Validation;
using Command.Integration.Environment.Validation.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddValidationEnvironment(
            this IServiceCollection services)
        {
            services.AddTransient(typeof(IValidationFactory<>), typeof(ValidationFactory<>));
            services.AddSingleton<IValidationEnvironmentContext, ValidationEnvironmentContext>();
            services.AddSingleton<IEnvironmentContext, EnvironmentContext>();
            services.AddTransient<IValidationFilterHandler, ValidationFilterHandler>();
            services.AddTransient<IValidationRuleHandler, ValidationRuleHandler>();
            services.AddTransient<IValidationWorkflowHandler, ValidationWorkflowHandler>();
            services.AddTransient<IValidationEnvironment, ValidationEnvironment>();
            services.AddTransient<IValidationEnvironmentHandler, ValidationEnvironmentHandler>();
            services.AddSingleton<IEnvironmentConfiguration, EnvironmentConfiguration>();
            services.AddSingleton<IEnvironmentConfigurationContext, EnvironmentConfigurationContext>();
            services.AddTransient<IConfigureValidationHandler, ConfigureValidationHandler>();
            return services;
        }

        public static IServiceCollection DeployApplication(
            this IServiceCollection services,
            IEnumerable<Assembly> applicationAssemblies,
            InterceptionType serviceToDeploy)
        {
            // get services marked with IModule from all application assemblies 
            IEnumerable<Type> modules = GetModules(applicationAssemblies);

            // define a keyed injection with InterceptionType as key. This will
            // allow for an IEnvironmentContext service to resolve appropriate 
            // proxy with interceptions to deploy the desired application
            // infrastructure
            // Note currently modules are accompanied with validation service
            
            foreach (var module in modules)
            {
                services.AddKeyedTransient(module, serviceToDeploy, (sp,key) =>
                {
                    Func<object> apply = serviceToDeploy switch
                    {
                        InterceptionType.RequestValidation => () =>
                        {
                            var serviceImplementation = sp.GetRequiredService(module);
                            var validationEnvironment = sp.GetRequiredService<IValidationEnvironment>();
                            return validationEnvironment.GetValidationProxy(module);
                        },

                        _ => throw new NotImplementedException()
                    };
                    return apply();
                });
            }

            return services;
        }

        private static IEnumerable<Type> GetModules(
            IEnumerable<Assembly> applicationAssemblies)
        {
            return applicationAssemblies.SelectMany(assembly => assembly.GetTypes()
                .Where(t => t.IsInterface && t.GetInterfaces()
                    .Any(i => i == typeof(IModule))));
        }
    }
}
