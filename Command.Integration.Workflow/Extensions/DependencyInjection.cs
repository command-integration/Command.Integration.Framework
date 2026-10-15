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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Builder;
using Command.Integration.Workflow.Bridge;
using Command.Integration.Workflow.Bridge.EventBase;
using Command.Integration.Workflow.Bridge.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Workflow.Extensions
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddWorkflowServices(
            this IServiceCollection services)
        {
            services.AddTransient<ServiceBridgeConfigurator>();
            services.AddTransient(typeof(IConfigurator<ServiceBridge>), sp => {
                var context = sp.GetRequiredService<IBridgeBuilderContext>();
                var configurator = sp.GetRequiredService<ServiceBridgeConfigurator>();
                ((IConfigurationContext)configurator).SetConfigurationContext(context);
                return configurator;
            });
            services.AddSingleton(typeof(IServiceBridge), sp =>
            {
                var serviceBridgeBuilder = sp.GetRequiredService<IBuilder>();
                return serviceBridgeBuilder.Build<IServiceBridge, ServiceBridge>();
            });
            services.AddTransient<IStatelessDriver, StatelessDriver>();
            services.AddTransient<IFSMInputHandler, FSMInputHandler>();
            services.AddTransient<ITerminationHandler, TerminationHandler>();
            services.AddTransient<IReentryTransitionFilter, ReentryTransitionFilter>();
            services.AddSingleton<IServiceBridgeContext, ServiceBridgeContext>();
            services.AddKeyedTransient<ITransitionEventHandler, WorkflowDomain.OnTransitioned>(typeof(WorkflowDomain.OnTransitioned));
            services.AddKeyedTransient < ITransitionEventHandler,WorkflowDomain.OnTransitionCompleted>(typeof(WorkflowDomain.OnTransitionCompleted));
            services.AddKeyedTransient < ITransitionEventHandler,WorkflowDomain.OnInternal>(typeof(WorkflowDomain.OnInternal));
            services.AddKeyedTransient < ITransitionEventHandler,WorkflowDomain.OnEntryFrom>(typeof(WorkflowDomain.OnEntryFrom));
            services.AddKeyedTransient < IStateEventHandler,WorkflowDomain.OnExit>(typeof(WorkflowDomain.OnExit));
            services.AddKeyedTransient < IStateEventHandler,WorkflowDomain.OnEntry>(typeof(WorkflowDomain.OnEntry));
            services.AddKeyedTransient < IStateEventHandler,WorkflowDomain.OnActivate>(typeof(WorkflowDomain.OnActivate));
            services.AddKeyedTransient < IStateEventHandler,WorkflowDomain.OnDeactivate>(typeof(WorkflowDomain.OnDeactivate));
            return services;
        }
    }
}
