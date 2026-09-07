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
using Command.Integration.Core.Builder;
using Command.Integration.Core.Mapper.MappingFactory;
using Command.Integration.Workflow.Bridge;
using Command.Integration.Workflow.Bridge.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Workflow.Extensions
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddWorkflowServices(
            this IServiceCollection services)
        {
            services.AddTransient<ISinkDelegateExtractor, WorkflowSinkDelegateExtractor>();
            services.AddTransient(typeof(IEventSinkSource<>), typeof(WorkflowCallbackReceiptor<>));
            services.AddTransient<IConfigurator<ServiceBridge>, ServiceBridgeConfigurator>();
            services.AddScoped(typeof(IServiceBridge), sp =>
            {
                var serviceBridgeBuilder = sp.GetRequiredService<IBuilder>();
                return serviceBridgeBuilder.Build<IServiceBridge, ServiceBridge>();
            });
            services.AddScoped<IStatelessDriver, StatelessDriver>();
            services.AddTransient<IFSMInputHandler, FSMInputHandler>();
            services.AddTransient<ITerminationHandler, TerminationHandler>();
            services.AddTransient<IEventConfigurationHandler, EventConfigurationHandler>();
            services.AddScoped<IServiceBridgeContext, ServiceBridgeContext>();
            services.AddTransient(typeof(WorkflowDomain.OnTransitioned));
            services.AddTransient(typeof(WorkflowDomain.OnTransitionCompleted));
            services.AddTransient(typeof(WorkflowDomain.StateWNP));
            services.AddTransient(typeof(WorkflowDomain.StateWP));
            services.AddTransient(typeof(WorkflowDomain.TransitionWNP));
            services.AddTransient(typeof(WorkflowDomain.TransitionWP));
            services.AddTransient(typeof(WorkflowDomain.EntryFromWNP));
            services.AddTransient(typeof(WorkflowDomain.EntryFromWP));
            return services;
        }
    }
}
