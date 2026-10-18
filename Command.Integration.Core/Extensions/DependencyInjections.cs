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

using Castle.DynamicProxy;
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Builder.Implementation;
using Command.Integration.Core.Bridge.Builders;
using Command.Integration.Core.Bridge.Builders.Implementation;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.Callback.Implementation;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Builder.Implementation;
using Command.Integration.Core.Context;
using Command.Integration.Core.Context.Implementation;
using Command.Integration.Core.Data;
using Command.Integration.Core.Data.Implementation;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Interceptor.Implementation;
using Command.Integration.Core.NameService;
using Command.Integration.Core.NameService.Implementation;
using Command.Integration.Core.Proxy;
using Command.Integration.Core.Proxy.Implementation;
using Command.Integration.Core.Time.Implementation;
using Microsoft.Extensions.DependencyInjection;
namespace Command.Integration.Core.Extensions
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddIntegrationCoreServices(this IServiceCollection services)
        {
            services.AddTransient(typeof(IBuilder), typeof(ProductBuilder));
            services.AddSingleton<ICommandClock, CommandClock>();
            return services;
        }

        public static IServiceCollection AddCoreDataContextServices(
            this IServiceCollection services)
        {
            services.AddTransient<IContext, ListContext>();
            services.AddTransient(typeof(IStoredSettings<>), typeof(StoredSettings<>));
            return services;
        }
        //public static IServiceCollection AddCoreMappingService(this IServiceCollection services)
        //{

        //    services.AddScoped<IRecordMapper, RecordMapper>();
        //    services.AddScoped<IMappingContext, MappingContext>();
        //    services.AddScoped<MappingManager>();
        //    services.AddScoped(typeof(IMappingBuilder<,>), typeof(MappingBuilder<,>));
        //    services.AddScoped<IMappingManager>(provider =>
        //    {
        //        return provider.GetRequiredService<MappingManager>();
        //    });
        //    services.AddScoped<IPropertyMap>(provider =>
        //    {
        //        return provider.GetRequiredService<MappingManager>();
        //    });

        //    return services;
        //}

        public static IServiceCollection AddCoreProxyServices(this IServiceCollection services)
        {
            // 1. Ensure all potential interceptors are registered
            services.AddKeyedTransient<IInterceptor,ServiceInterceptor>(InterceptionType.DataFlow);
            services.AddKeyedTransient<IInterceptor,ValidationInterceptor>(InterceptionType.RequestValidation);

            // 2. module elements
            services.AddSingleton<IPurposeProxyGenerator, PurposeProxyGenerator>();
            services.AddSingleton<IPurposeProxyGeneratorContext, PurposeProxyGeneratorContext>();
            services.AddTransient<IProxyGenerationHandler, ProxyGenerationHandler>();
            return services;
        }

        public static IServiceCollection AddCoreDataStoreServices(this IServiceCollection services)
        {
            services.AddSingleton(typeof(IDataChannel<>), typeof(DataChannel<>));
            services.AddSingleton<IDataStoreContext, DataStoreContext>();
            services.AddSingleton<IDataStoreService, DataStoreService>();
            services.AddTransient<IMethodDataTypeGenerator,MethodDataTypeGenerator>();
            services.AddTransient<IDataTypeFactoryFinder, MappableTypeFinder>();
            return services;
        }
        public static IServiceCollection AddCoreNameStoreServices(this IServiceCollection services)
        {
            services.AddSingleton<INameService,NameServiceFacade>();
            services.AddSingleton<INameStoreContext, NameStoreContext>();
            services.AddTransient<ITypeNameCreator, TypeFingerprintCreator>();
            services.AddTransient<IMethodCallNameCreator, CallFingerPrintCreator>();
            services.AddTransient<IMethodNameCreator, MethodFingerprintCreator>();
            return services;
        }

        public static IServiceCollection AddCoreBridgeServices(this IServiceCollection services)
        {
            services.AddSingleton<IBridgeBuilder, BridgeBuilder>();
            services.AddSingleton<IBridgeBuilderContext,BridgeBuilderContext>();
            services.AddTransient<IBridgeBuilderHandler, BridgeBuilderHandler>();
            services.AddTransient<IBridgeBuilderStateHandler, BridgeBuilderStateHandler>();
            services.AddTransient<IBridgeBuilderTriggerHandler, BridgeBuilderTriggerHandler>();
            services.AddTransient(typeof(IFSMDiscoverer<>), typeof(FSMDiscoverer<>));
            services.AddTransient(typeof(IBridgeStateBuilder<>), typeof(BridgeStateBuilder<>));
            services.AddTransient<IBridgeTriggerBuilder,BridgeTriggerBuilder>();
            services.AddTransient<ClientBridgeConfigurator>();
            services.AddTransient(typeof(IConfigurator<ClientBridge>), sp => {
                var context = sp.GetRequiredService<IBridgeBuilderContext>();
                var configurator = sp.GetRequiredService<ClientBridgeConfigurator>();
                ((IConfigurationContext)configurator).SetConfigurationContext(context);
                return configurator;
            });
            services.AddTransient(typeof(IClientBridge), sp =>
                {
                    var clientBridgeBuilder = sp.GetRequiredService<IBuilder>();
                    return clientBridgeBuilder.Build<IClientBridge, ClientBridge>();
                });
            services.AddSingleton<IClientBridgeContext, ClientBridgeContext>();
            services.AddTransient<IStartInputSequenceHandler, StartInputSequenceHandler>();
            services.AddTransient<IInputSequenceHandler, InputSequenceHandler>();
            services.AddTransient<ClientBridgeInterceptor>();
            services.AddTransient<ICaptureTransitionHandler, CaptureTransitionHandler>();
            services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            services.AddTransient<ITerminalInputHandler, TerminalInputHandler>();

            return services;
        }

        public static IServiceCollection AddCoreCallbackCoordinationServices(
             this IServiceCollection services)
        {
            services.AddSingleton<CallbackCoordinator>();
            services.AddSingleton(typeof(ICallbackCoordinator), sp =>
                sp.GetRequiredService<CallbackCoordinator>());
            services.AddSingleton(typeof(ICallbackCoordinatorInternal), sp =>
                sp.GetRequiredService<CallbackCoordinator>());
            services.AddSingleton<
                ICallbackCoordinationContext, CallbackCoordinationContext>();
            services.AddTransient<ICallbackReceptor,CallbackReceptor>();
            return services;
        }
    }
}
