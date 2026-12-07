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
using Command.Integration.Core.NameService;
using Command.Integration.Environment.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Utility
{
    public static class ConfigurationHelpers
    {

        public static Func<IServiceProvider, object> CreateEnvelopeProxy(
            Type serviceType, ConstructorInfo proxyConstructor, Type concreteType)
        {

            return sp =>
            {
                var nameService = sp.GetRequiredService<INameService>();
                var environmentContext = sp.GetRequiredService<IEnvironmentContext>();
                var rawTarget = sp.GetRequiredService(concreteType);
                var protocolId = nameService.CreateName(serviceType);

                var gateway = environmentContext.GetModule<IInterceptionGateway>(
                    protocolId);
                if (EnvelopeProxyFactoryRegistry.TryGetFactory(serviceType, out var proxyFactory))
                {
                    return proxyFactory(rawTarget, gateway);
                }
                proxyFactory = DomainConfigurationScanner.CompileProxyConstructor(
                    proxyConstructor, serviceType);
                EnvelopeProxyFactoryRegistry.Add(serviceType, proxyFactory);
                return proxyFactory(rawTarget, gateway);
            };
        }
    }
}
