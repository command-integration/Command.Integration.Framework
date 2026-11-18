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
using Command.Integration.Core.Bridge;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.Environment.Validation;
using Command.Integration.Environment.Validation.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Command.Integration.Environment.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddValidationEnvironment(
            this IServiceCollection services)
        {
            services.AddTransient<IValidationConfiguration, Validation.Implementation.ValidationConfiguration>();
            services.AddTransient<IValidationEnvironmentContext, ValidationEnvironmentContext>();
            services.AddTransient<IValidationRuleHandler, ValidationRuleHandler>();
            services.AddTransient<IValidationWorkflowHandler, ValidationWorkflowHandler>();
            services.AddTransient<IEnvironmentHandler, EnvironmentHandler>();
            services.AddSingleton<IEnvironmentConfiguration, EnvironmentConfiguration>();
            services.AddSingleton<IEnvironmentConfigurationContext, EnvironmentConfigurationContext>();
            services.AddTransient<IConfigureValidationHandler, ConfigureValidationHandler>();
            services.AddTransient(
                sp => FindValidationRules(sp));
            services.AddKeyedTransient<IServiceBridgeTerminal, PhoneCallTerminal>("PhoneCall");
            return services;
        }

        public static IEnumerable<IModuleValidationRule> FindValidationRules(
            IServiceProvider provider)
        {
            // get services marked with IModule from all application assemblies
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            // get implementations of IModuleValidationRule
            var moduleValidationRules = assemblies.SelectMany(a => a.GetTypes()
                .Where(t => !t.IsInterface && !t.IsAbstract && 
                    typeof(IModuleValidationRule).IsAssignableFrom(t))
                .Select(t=>(IModuleValidationRule)ActivatorUtilities.CreateInstance(provider, t)!));

            var moduleValidationRuleNames = moduleValidationRules
                .Select(r => r.GetType().Name).Order();

            return moduleValidationRules;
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
