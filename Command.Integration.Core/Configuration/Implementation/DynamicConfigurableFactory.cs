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

using Command.Integration.Core.Builder;
using ErrorManagement;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Configuration.Implementation
{
    internal class DynamicConfigurableFactory(IServiceProvider provider)
        : IProductFactory
    {
        public TProduct CreateProduct<TProduct>()
            where TProduct : class, IConfigurable
        {
            var product = provider.GetService<TProduct>();
            ErrorManagementExtension.Create()
                .When(()=>product == null)
                .Notify(ERRORS.NOT_FOUND,
                    $"{typeof(TProduct).GetFullName()} product",
                    $"injection")
                .Throw<InvalidOperationException>();
            return product!;
        }

        public IConfigurable Create(Type productType)
        {
            var product = provider.GetService(productType);
            ErrorManagementExtension.Create()
                .When(() => product == null)
                .Notify(ERRORS.NOT_FOUND,
                    $"{productType.GetFullName()} product",
                    $"injection")
                .Throw<InvalidOperationException>();
            return (IConfigurable)product!;
        }

        public TProduct? Find<TProduct>(Func<IConfigurable, bool> predicate)
            where TProduct : class, IConfigurable
        {
            return provider.GetService<TProduct>();
        }

        public IConfigurable? Find(Type productType, Func<IConfigurable, bool> predicate)
        {
            try
            {
                return (IConfigurable?)provider.GetServices(productType)
                    .Where(p => p!=null && predicate((IConfigurable)p))
                    .SingleOrDefault();
            } catch (InvalidOperationException ex)
            {
                throw new ArgumentException($"{nameof(predicate)} should select a unique product.", ex);
            }
        }

        public IEnumerable<TProduct> Search<TProduct>(Func<IConfigurable, bool> predicate)
            where TProduct : class, IConfigurable
        {
            return provider.GetServices<TProduct>()
                .Where(predicate)
                .Select(c=>(TProduct)c);
        }

        public IEnumerable<IConfigurable> Search(Type productType, Func<IConfigurable, bool> predicate)
        {
            return provider.GetServices(productType)
                    .Where(p => p != null && predicate((IConfigurable)p))
                    .Select(p => (IConfigurable)p!);
        }
    }
}
