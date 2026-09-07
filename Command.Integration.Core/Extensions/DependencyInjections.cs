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
using Command.Integration.Command;
using Command.Integration.Command.Implementation;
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
using Command.Integration.Core.Command;
using Command.Integration.Core.Command.Implementation;
using Command.Integration.Core.Context;
using Command.Integration.Core.Context.Implementation;
using Command.Integration.Core.Data;
using Command.Integration.Core.Data.Implementation;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Interceptor.Implementation;
using Command.Integration.Core.Mapper.MappingFactory;
using Command.Integration.Core.Mapper.MappingFactory.Implementation;
using Command.Integration.Core.Mapper.DataMapping;
using Command.Integration.Core.Mapper.DataMapping.Implementation;
using Command.Integration.Core.NameService;
using Command.Integration.Core.NameService.Implementation;
using Command.Integration.Core.Time.Implementation;
using Command.Integration.Ends.Implementation;
using Microsoft.Extensions.DependencyInjection;
using Command.Integration.Core.Proxy.Implementation;
using Command.Integration.Core.Proxy;
namespace Command.Integration.Core.Extensions
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddIntegrationCoreServices(this IServiceCollection services)
        {
            services.AddTransient(typeof(IBuilder), typeof(ProductBuilder));
            services.AddScoped<ICommandSignal,CommandSignal>();
            services.AddScoped(typeof(IActionCommand<>), typeof(ActionCommand<>));
            services.AddScoped(typeof(IFunction<>), typeof(Function<>));
            services.AddScoped(typeof(IFunction<,>), typeof(Function<,>));
            services.AddScoped(typeof(IDataChannel<>), typeof(DataChannel<>));
            services.AddScoped(typeof(IDataSource<>), typeof(DataSource<>));
            services.AddScoped(typeof(IDataConsumer<>), typeof(DataConsumer<>));
            return services;
        }

        public static IServiceCollection AddCommandClock(
            this IServiceCollection services)
        {
            services.AddScoped<ICommandClock, CommandClock>();
            return services;
        }
        public static IServiceCollection AddCoreDataContextServices(
            this IServiceCollection services)
        {
            services.AddSingleton<IContext, ListContext>();
            services.AddTransient(typeof(IStoredSettings<>), typeof(StoredSettings<>));
            return services;
        }
        public static IServiceCollection AddCoreMappingService(this IServiceCollection services)
        {

            services.AddScoped<IRecordMapper, MappingHandler>();
            services.AddScoped<IMappingContext, MappingContext>();
            services.AddScoped<MappingManager>();
            services.AddScoped(typeof(IMappingBuilder<,>), typeof(MappingBuilder<,>));
            services.AddScoped<IMappingManager>(provider =>
            {
                return provider.GetRequiredService<MappingManager>();
            });
            services.AddScoped<IPropertyMap>(provider =>
            {
                return provider.GetRequiredService<MappingManager>();
            });

            return services;
        }

        public static IServiceCollection AddCoreProxyService(this IServiceCollection services)
        {
            // 1. Ensure all potential interceptors are registered
            services.AddKeyedScoped<IInterceptor,ServiceInterceptor>(InterceptionType.DataFlow);

            // 2. module elements
            services.AddScoped<IPurposeProxyGenerator, PurposeProxyGenerator>();
            services.AddScoped<IPurposeProxyGeneratorContext, PurposeProxyGeneratorContext>();
            services.AddTransient<IProxyGenerationHandler, ProxyGenerationHandler>();
            //    sp =>
            //    {
            //        var target = ActivatorUtilities.CreateInstance<TImplementation>(sp);

            //        // Collect all available interceptors from DI container
            //        var interceptors = new IInterceptor[]
            //        {
            //            sp.GetRequiredService<ServiceInterceptor>()
            //        };

            //        // Set up proxy options with our specialized selector and hook
            //        var options = new ProxyGenerationOptions
            //        {
            //            Hook = new InterfaceMethodHook(typeof(TInterface)),
            //            Selector = new PurposeInterceptorSelector(typeof(TInterface))
            //        };

            //        return ProxyGenerator.CreateInterfaceProxyWithTarget<TInterface>(
            //            target,
            //            options,
            //            interceptors);
            //    });

            return services;
        }

        public static IServiceCollection AddCoreDataStoreServices(this IServiceCollection services)
        {
            services.AddSingleton(typeof(IDataChannel<>), typeof(DataChannel<>));
            services.AddSingleton<IDataStoreContext, DataStoreContext>();
            services.AddSingleton<IDataStoreService, DataStoreService>();
            services.AddTransient<IMethodDataTypeGenerator,MethodDataTypeGenerator>();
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
            services.AddTransient<IDataTypeFactoryFinder, MappableTypeFinder>();
            return services;
        }

        public static IServiceCollection AddCoreBridgeServices(this IServiceCollection services)
        {
            services.AddTransient<IBridgeBuilder, BridgeBuilder>();
            services.AddTransient<IBridgeBuilderContext,BridgeBuilderContext>();
            services.AddTransient<IBridgeBulderStateContext, BridgeBuilderStateContext>();
            services.AddTransient<IBridgeBuilderTransitionContext, BridgeBuilderTransitionContext>();
            services.AddTransient<IBridgeBuilderHandler, BridgeBuilderHandler>();
            services.AddTransient<IBridgeBuilderStateHandler, BridgeBuilderStateHandler>();
            services.AddTransient<IBridgeBuilderTriggerHandler, BridgeBuilderTriggerHandler>();
            services.AddTransient(typeof(IFSMDiscoverer<>), typeof(FSMDiscoverer<>));
            services.AddTransient(typeof(IBridgeStateBuilder<>), typeof(BridgeStateBuilder<>));
            services.AddTransient(typeof(IBridgeTerminalStateBuilder<>), typeof(BridgeTerminalStateBuilder<>));
            services.AddTransient<IBridgeTerminalStateBuilder,BridgeTerminalStateBuilder>();
            services.AddTransient<IBridgeTriggerBuilder,BridgeTriggerBuilder>();
            services.AddTransient<IConfigurator<ClientBridge>, ClientBridgeConfigurator>();
            services.AddScoped(typeof(IClientBridge), sp =>
                {
                    var clientBridgeBuilder = sp.GetRequiredService<IBuilder>();
                    return clientBridgeBuilder.Build<IClientBridge, ClientBridge>();
                });
            services.AddScoped<IClientBridgeContext, ClientBridgeContext>();
            services.AddTransient<IStartInputSequenceHandler, StartInputSequenceHandler>();
            services.AddTransient<IInputSequenceHandler, InputSequenceHandler>();
            services.AddTransient<ClientBridgeInterceptor>();
            services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            services.AddTransient<ITerminalInputHandler, TerminalInputHandler>();

            return services;
        }

        public static IServiceCollection AddCoreMappingFactoryServices(
            this IServiceCollection services)
        {
            services.AddScoped(typeof(IDelegateExecutor<>), typeof(DelegateExecutor<>));
            services.AddScoped<IMappingFactoryContext, MappingFactoryContext>();
            services.AddScoped(typeof(IInvocationArgumentMapper<>),
                typeof(InvocationArgumentMapper<>));
            services.AddTransient<IDelegateInvocationHandler, DelegateInvocationHandler>();
            services.AddTransient<IDelegateSelectionHandler, DelegateSelectionHandler>();
            services.AddTransient<IMappingArgumentFactory, MappingArgumentFactory>();
            services.AddTransient<ISourceDelegateExtractor, SourceDelegateExtractor>();
            services.AddTransient<ISourceValueExtractorVisitor, SourceValueExtractorVisitor>();

            return services;
        }

        public static IServiceCollection AddCoreCallbackCoordinationServices(
             this IServiceCollection services)
        {
            services.AddScoped<CallbackCoordinator>();
            services.AddScoped(typeof(ICallbackCoordinator), sp =>
                sp.GetRequiredService<CallbackCoordinator>());
            services.AddScoped(typeof(ICallbackCoordinatorInternal), sp =>
                sp.GetRequiredService<CallbackCoordinator>());
            services.AddScoped<
                ICallbackCoordinationContext, CallbackCoordinationContext>();
            services.AddTransient<ICallbackReceiptor,CallbackReceiptor>();
            return services;
        }
    }
}
