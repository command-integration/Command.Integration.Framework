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

using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Context;
using Command.Integration.Core.NameService;
using Command.Integration.Core.Proxy;
using ErrorManagement.ExceptionBuilder;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Validation.Implementation
{
    internal class ValidationEnvironmentContext(
        IServiceProvider provider,
        IContext context,
        INameService nameService)
        : IValidationEnvironmentContext
    {
        private INameService NameService => nameService;
        public void AddValidationTarget<TService>()
            where TService : class
        {
            var serviceType = typeof(TService);
            var serviceName = NameService.CreateName(serviceType);
            var existingService = context.GetAll<string, Type>(
                t => NameService.CreateName(t).Equals(serviceName));
            if (!existingService.Any())
            {
                if (context.HasStorage<Type>())
                {
                    context.Add(serviceType);
                }
                else
                {
                    context.Store(
                        t => NameService.CreateName(t),
                        serviceType);
                }
            }
        }

        public IBridgeBuilder GetBridgeBuilder()
        {
            return provider.GetRequiredService<IBridgeBuilder>();
        }

        public ICallbackCoordinator GetCallbackCoordinator()
        {
            return provider.GetRequiredService<ICallbackCoordinator>();
        }

        public IClientBridge? GetClientBridge()
        {
            if (context.HasStorage<IClientBridge>())
            {
                return context.Read<Type, IClientBridge>(typeof(IClientBridge))!;
            }
            return null;
        }

        public IValidationFilterHandler GetCreateValidationFilterHandler()
        {
            return provider.GetRequiredService<IValidationFilterHandler>();
        }

        public IPurposeProxyGenerator GetPurposeProxyGenerator()
        {
            return provider.GetRequiredService<IPurposeProxyGenerator>();
        }

        public IBuilder GetServiceBuilder()
        {
            return provider.GetRequiredService<IBuilder>();
        }

        public IValidationRuleBuilder GetValidationRuleBuilder()
        {
            return provider.GetRequiredService<IValidationRuleBuilder>();
        }

        public IValidationRuleHandler GetValidationRuleHandler()
        {
            return provider.GetRequiredService<IValidationRuleHandler>();
        }

        public IValidationWorkflowHandler GetValidationWorkflowHandler()
        {
            return provider.GetRequiredService<IValidationWorkflowHandler>();
        }

        public void SetClientBridge(IClientBridge bridge)
        {
            if (!context.HasStorage<IClientBridge>())
            {
                context.Store(_ => typeof(IClientBridge), bridge);
            }
            else
            {
                context.Write<Type, IClientBridge>(bridge);
            }
        }

        public Type? GetValidationTargetType(Type serviceType)
        {
            var existingTypes = context.GetAll<string,Type>(
                t=>NameService.CreateName(t).Equals(
                    NameService.CreateName(serviceType)));
            if (existingTypes.Any())
            {
                return existingTypes.First();
            }
            return null;
        }

        public IValidationEnvironmentHandler GetValidationEnvironmentHandler()
        {
            return provider.GetRequiredService<IValidationEnvironmentHandler>();
        }

        public object GetValidationTarget(Type serviceType)
        {
            return provider.GetRequiredService(serviceType);
        }

        public void SetTargetMethod(MethodInfo method)
        {
            if (context.HasStorage<MethodInfo>())
            {
                context.Write<MethodInfo, MethodInfo>(method);
            } else
            {
                context.Store(m => m, method);
            }
        }

        public MethodInfo GetTargetMethod()
        {
            if(!context.HasStorage<MethodInfo>())
                throw new InvalidOperationException("No target method has been registered.");
            return context.Current<MethodInfo>()!;
        }
    }
}
