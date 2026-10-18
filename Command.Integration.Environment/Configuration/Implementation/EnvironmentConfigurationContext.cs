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
using Command.Integration.Core.Context;
using Command.Integration.Core.Proxy;
using Command.Integration.Environment.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class EnvironmentConfigurationContext(
        IServiceProvider provider,
        IContext context)
        : IEnvironmentConfigurationContext
    {
        public IPurposeProxyGenerator GetPurposeProxyGenerator()
        {
            return provider.GetRequiredService<IPurposeProxyGenerator>();
        }

        public IValidationConfiguration GetValidationConfiguration()
        {
            return provider.GetRequiredService<IValidationConfiguration>();
        }

        public IConfigureValidationHandler GetValidationConfigurationHandler()
        {
            return provider.GetRequiredService<IConfigureValidationHandler>();
        }

        public IEnvironmentHandler GetValidationEnvironmentHandler()
        {
            return provider.GetRequiredService<IEnvironmentHandler>();
        }

        public object GetValidationTarget(Type serviceType)
        {
            return provider.GetRequiredService(serviceType);
        }

        public bool HasValidationConfiguration(Type moduleType)
        {
            return context.HasStorage<IEnumerable<Type>>()
                && context.Current<IEnumerable<Type>>()!
                    .Contains(moduleType);
        }

        public void StoreConfiguredServices(IEnumerable<Type> configuredServices)
        {
            if (context.HasStorage<IEnumerable<Type>>())
            {
                throw new InvalidOperationException("ConfiguredServices are stored only once.");
            }
            context.Store(_ => typeof(IEnumerable<Type>), configuredServices); 
        }
    }
}
