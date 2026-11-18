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

using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Builder.Implementation
{
    /// <summary>
    /// Coordinates the production of complex implementation of services
    /// using a factory for the constuction and if the product is complex
    /// (tested to be configurable)  it uses the configurator to conduct
    /// post construction building of the product. Configurator is assumed
    /// to have captured configuration data from independent processes
    /// </summary>
    /// <typeparam name="TProduct"></typeparam>
    /// <param name="productFactory"></param>
    /// <param name="configurator"></param>
    public class ProductBuilder(
        IServiceProvider serviceProvider, 
        IEnvironmentContext environmentContext)
        : IBuilder
    {

        /// <summary>
        /// obtains a product from the productFactory and if the product
        /// is configurable it delegates configuration to the configurator
        /// </summary>
        /// <returns>complex implementation of a service </returns>

        public TProduct Build<TIProduct, TProduct>()
            where TProduct : class, TIProduct,IConfigurable
        {
            // 1. Ask DI directly for the configurator tied to this concrete product type
            var configurator = environmentContext.GetModule<IConfigurator<TProduct>>();

            return Build<TIProduct, TProduct>(configurator);
        }

        /// <summary>
        /// obtains a product from the productFactory and if the product
        /// is configurable it delegates configuration to the configurator
        /// </summary>
        /// <returns>complex implementation of a service </returns>

        public TProduct Build<TIProduct, TProduct>(string settingId)
            where TProduct : class, TIProduct,IConfigurable
        {
            // 1. Ask DI directly for the configurator tied to this concrete product type
            var configurator = serviceProvider.GetRequiredKeyedService<IConfigurator<TProduct>>(settingId);

            return Build<TIProduct, TProduct>(configurator);
        }

        private TProduct Build<TIProduct, TProduct>(IConfigurator<TProduct> configurator)
            where TProduct : class, TIProduct,IConfigurable
        {
            // 1. Instantiate the completely blank concrete instance
            TProduct blankProduct = ActivatorUtilities.CreateInstance<TProduct>(serviceProvider);

            // 2. If a configurator is registered in infrastructure, run it
            configurator?.Configure(blankProduct);

            return blankProduct;
        }
    }
}
