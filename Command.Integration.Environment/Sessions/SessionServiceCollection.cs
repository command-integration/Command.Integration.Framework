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
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.Utility;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.Collections;
using System.Reflection;

namespace Command.Integration.Environment.Sessions
{
    internal sealed class SessionServiceCollection(
        IReadOnlyDictionary<Type,ConstructorInfo> proxyFactories,
        IReadOnlyList<Type> pooledServiceTypes) : IServiceCollection
    {
        private readonly IServiceCollection _inner = new ServiceCollection();        
        
        public void Add(ServiceDescriptor item)
        {
            // Map Scoped -> Singleton (the session IS the scope), while preserving Transient (like IContext) untouched
            var effectiveLifetime = item.Lifetime == ServiceLifetime.Scoped
                ? ServiceLifetime.Singleton
                : item.Lifetime;

            bool isPooled = pooledServiceTypes.Contains(item.ServiceType)
                || (item.ImplementationType is not null 
                    && pooledServiceTypes.Contains(item.ImplementationType));

            // 1. POOLED SERVICES: Register concrete type as Transient so each pool slot gets a distinct raw instance.
            //    Do NOT register a standalone interface factory that creates a second raw instance.
            if (isPooled && item.ImplementationType is not null)
            {
                _inner.Add(new ServiceDescriptor(
                    item.ImplementationType,
                    item.ImplementationType,
                    ServiceLifetime.Transient));
                return;
            }


            // 2. NON-POOLED SERVICES (Stateless / Singletons): Enforce Singleton so raw & enveloped share one instance.
            if (item.ServiceType.IsInterface &&
                item.ImplementationType is not null &&
                !typeof(IKernelService).IsAssignableFrom(item.ServiceType) &&
                proxyFactories.TryGetValue(item.ServiceType, out var proxyConstructor))
            {
                if (item.ImplementationType is not null)
                {
                    var concreteType = item.ImplementationType;
                    var envelope = ConfigurationHelpers.CreateEnvelopeProxy(item.ServiceType, proxyConstructor, concreteType);

                    _inner.Add(new ServiceDescriptor(concreteType, concreteType, ServiceLifetime.Singleton));
                    _inner.Add(new ServiceDescriptor(
                        item.ServiceType,
                        envelope,
                        effectiveLifetime));
                    return;
                }

                if (item.ImplementationFactory is not null)
                {
                    var originalFactory = item.ImplementationFactory;

                    _inner.Add(new ServiceDescriptor(
                        item.ServiceType,
                        sp => ConfigurationHelpers.CreateEnvelopeProxy(
                            item.ServiceType,
                            proxyConstructor,
                            originalFactory(sp).GetType()),
                        effectiveLifetime));
                    return;
                }

            }

            var isExceptionalCondition = item.ServiceType.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IExceptionalCondition<>));
            var serviceLifeTime = (item.ServiceType == typeof(IContext)
                || typeof(IModuleContext).IsAssignableFrom(item.ServiceType)
                || isExceptionalCondition)
                ? ServiceLifetime.Transient : ServiceLifetime.Singleton;

            // 3. Default non-enveloped services: normalize to Singleton within the session boundary
            if (item.ImplementationType is not null)
            {
                _inner.Add(new ServiceDescriptor(item.ServiceType, item.ImplementationType, serviceLifeTime));
            }
            else
            {
                _inner.Add(item);
            }
        }

        public ServiceDescriptor this[int index] { get => _inner[index]; set => _inner[index] = value; }

        public int Count => _inner.Count;

        public bool IsReadOnly => _inner.IsReadOnly;
        public void Clear() => _inner.Clear();
        public bool Contains(ServiceDescriptor item) => _inner.Contains(item);
        public void CopyTo(ServiceDescriptor[] array, int arrayIndex) => _inner.CopyTo(array, arrayIndex);
        public IEnumerator<ServiceDescriptor> GetEnumerator() => _inner.GetEnumerator();
        public int IndexOf(ServiceDescriptor item) => _inner.IndexOf(item);
        public void Insert(int index, ServiceDescriptor item) => _inner.Insert(index, item);
        public bool Remove(ServiceDescriptor item) => _inner.Remove(item);
        public void RemoveAt(int index) => _inner.RemoveAt(index);
        IEnumerator IEnumerable.GetEnumerator() => _inner.GetEnumerator();
    }
}
