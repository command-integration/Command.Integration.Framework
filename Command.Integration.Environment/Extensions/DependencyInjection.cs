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

using Command.Integration.Environment.Configuration;
using Command.Integration.Core;
using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Environment.FrameworkValidationRules;
using Command.Integration.Environment.FrameworkValidationRules.Implementation;
using Command.Integration.Environment.Gateway;
using Command.Integration.Environment.Gateway.Implementation;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Microsoft.Extensions.DependencyInjection;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using System.Reflection.Metadata.Ecma335;

namespace Command.Integration.Environment.Extensions
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddEnvironment(
            this IServiceCollection services)
        {
            services.AddTransient<IConfiguration, ConfigurationImplementation>();
            services.AddTransient<IConfigurationContext, ConfigurationContext>();
            services.AddTransient<IValidationConfigurationHandler, ValidationConfigurationHandler>();
            services.AddTransient<IInterceptionConfigurationHandler, InterceptionConfigurationHandler>();
            services.AddTransient<IValidationEnvironmentContext, ValidationEnvironmentContext>();
            services.AddSingleton<IInterceptionGateway, InterceptionGateway>();
            services.AddTransient<IInterceptionHandler, InterceptionHandler>();
            services.AddSingleton<IInterceptionGatewayContext, InterceptionGatewayContext>();
            services.AddTransient<PhoneCallTerminal>();
            services.AddKeyedTransient<IServiceBridgeTerminal>(KeyedService.AnyKey,(IServiceProvider sp, object? key) => 
                key switch
                {
                    ConfigurationConstants.EXCEPTION_BUILDER => sp.GetRequiredService<ValidationExceptionBuilder>(),
                    ConfigurationConstants.PHONE_CALL => sp.GetRequiredService<PhoneCallTerminal>(),
                    _ => throw new NotSupportedException()
                }
            );
            services.AddSingleton<TransitionObserver>();
            services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            return services;
        }
    }
}
