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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Gateway.Implementation;
namespace Command.Integration.Environment.Pool.Implementation
{
    public class ServicePool<TKey, TService>
        : IServicePool<TService>, IDisposable
        where TKey : notnull
        where TService : class
    {
        private readonly PooledElement<TService>? _singleton;
        private readonly Dictionary<TKey, ConfigurationSetting> _registeredSettings = [];
        private readonly Func<ConfigurationSetting, bool>? _settingDiscriminator;
        private readonly Stack<PooledElement<TService>>? _blankInstances;
        private readonly Dictionary<SessionLeaseKey, PooledElement<TService>> _configuredServices = [];
        private readonly ICallbackCoordinator? _callbackCoordinator;

        public ServicePool(
            PooledElement<TService>[] instances,
            ICallbackCoordinator cbCoordinator,
            Func<ConfigurationSetting, bool>? settingDiscriminator)
        {
            _blankInstances = new(instances);
            _callbackCoordinator = cbCoordinator;
            _settingDiscriminator = settingDiscriminator;
        }

        public ServicePool(
            (SessionLeaseKey key, PooledElement<TService> service)[] instances)
        {
            _configuredServices = instances.ToDictionary(
                instance=>(instance.key), 
                instance=>instance.service);
        }

        public ServicePool(
            PooledElement<TService> singleton, 
            ICallbackCoordinator cbCoordinator,
            Func<ConfigurationSetting, bool>? settingDiscriminator)
        {
            _singleton = singleton;
            _callbackCoordinator = cbCoordinator;
            _settingDiscriminator = settingDiscriminator;
        }

        public TService GetService(SessionLeaseKey key)
        {
            if (key.ServiceType != typeof(TService))
            {
                throw new ArgumentException($"This is a {typeof(TService).Name} pool service. " +
                    $"Lease requires {key.ServiceType.Name} service pool.", nameof(key));
            }
            PooledElement<TService>? instance;

            // identify if this is a configurable service, or a keyed service pool
            if (_callbackCoordinator != null)
            {
                if (key.StateOrKey.GetType() != typeof(TKey)
                || key.ServiceType != typeof(TService))
                {
                    throw new ArgumentException(
                        $"{nameof(key.StateOrKey)} should be {typeof(TKey).GetFullName()}" +
                        $" and {nameof(key.ServiceType)} should be " +
                        $"{typeof(TService).GetFullName}.");
                }

                // identify if this is a sequence order dependent, multi-operational
                // (state-full) or a singleton (stateless) services 
                if (_singleton == null)
                {
                    // check if a leased instance is satisfies the lease request
                    if (!_configuredServices.TryGetValue(key, out instance))
                    {
                        if (_blankInstances!.Count == 0)
                        {
                            ReleaseConfiguredServices();
                        }
                        instance = _blankInstances!.Pop();
                        Configure((TKey)key.StateOrKey, instance);
                        _configuredServices.Add(key, instance);
                    }
                }
                else
                {
                    // this is a singleton service which may required resetting to
                    // the requested protocol
                    instance = _singleton;
                    Configure((TKey)key.StateOrKey, instance);
                }
            }
            else
            {
                // this is a keyed service
                if (!_configuredServices.TryGetValue(key, out instance))
                {
                    throw new InvalidOperationException($"No service was registered for {key}.");
                }
            }

            if (instance is null)
            {
                throw new InvalidOperationException($"Unable to lease the requested (lease-key: {key}) " +
                    $"{typeof(TService).Name} service.");
            }
            return instance.Service;
        }

        private void ReleaseConfiguredServices()
        {
            throw new InvalidOperationException($"Service pool is exhausted!");
        }

        public void Clear()
        {
            Dispose();
        }

        object IServicePool.GetService(SessionLeaseKey leaseKey)
        {
            return GetService(leaseKey);
        }


        public void Configure(TKey protocolId, PooledElement<TService> instance)
        {
            if (instance.Raw != null && instance.Raw!.Protocol != null 
                && instance.Raw!.Protocol!.Equals(protocolId))
            {
                instance.Raw!.Reset();
            }
            if (_registeredSettings.TryGetValue(protocolId, out var setting))
            {
                instance.Raw!.Configure(setting);
            }
            else
            {
                throw new InvalidOperationException(
                    $"The required protocol: {protocolId} has not been registered. " +
                    $"Make sure relevant configuration event has been raised.");
            }
        }

        public void Dispose()
        {
            if (_callbackCoordinator != null)
            {
                _callbackCoordinator.Unsubscribe(this);
            }
            _registeredSettings.Clear();
            _configuredServices.Clear();
            if (_blankInstances != null)
            {
                _blankInstances.Clear();
            }
        }

        public void ConfigSettingReadyHandler(object protocolId, ConfigurationSetting setting)
        {
            if (_settingDiscriminator is null
                || _settingDiscriminator(setting))
            {
                _registeredSettings[(TKey)protocolId] = setting;
            }
        }
    }
}
