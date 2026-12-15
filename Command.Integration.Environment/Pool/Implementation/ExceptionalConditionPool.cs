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
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.DTO;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Environment.Pool.Implementation
{
    internal class ExceptionalConditionPool
        : IServicePool, IDisposable
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly GenericConditionPoolProvisioner _provisioner = new(typeof(ExceptionalCondition<>));
        private readonly Dictionary<Type, object> _prewarmedFacades;
        private readonly ICallbackCoordinator _callbackCoordinator;
        private readonly Dictionary<SessionLeaseKey, object> _exceptionalConditions = [];
        public ExceptionalConditionPool(IServiceProvider serviceProvider, Dictionary<Type,object> prewarmedFacades)
        {
            _serviceProvider = serviceProvider;
            _prewarmedFacades = prewarmedFacades;
            _callbackCoordinator = serviceProvider.GetRequiredService<ICallbackCoordinator>();
            _callbackCoordinator.Subscribe<
                ConfigurationDomain.OnExceptionalConditionCreated,
                Action<string, ConfigurationSetting>, ExceptionalConditionPool>(
                e => e.ExceptionalConditionCreated,
                p => p.ConfigSettingReadyHandler, this);
        }

        public void Clear()
        {
        }

        public void ConfigSettingReadyHandler(object protocolId, ConfigurationSetting setting)
        {
            if (setting is ExceptionalConditionArgumentCollection conditionSetting)
            {
                Type closedSpecificType = conditionSetting.OpenImplementationType
                    .MakeGenericType(conditionSetting.ExceptionType);
                _prewarmedFacades[closedSpecificType] = 
                    _serviceProvider.GetRequiredService(closedSpecificType);

                Type serviceType = typeof(IExceptionalCondition<>)
                    .MakeGenericType(conditionSetting.ExceptionType);
                SessionLeaseKey leaseKey = new(serviceType, conditionSetting.ConditionId);
                if (!_exceptionalConditions.ContainsKey(leaseKey))
                {
                    var blankInstance = _provisioner.CreateBlankAdapterForException(
                            conditionSetting.ExceptionType, _serviceProvider)!;
                    ((IConfigurable)blankInstance).Configure(setting);
                    _exceptionalConditions.Add(leaseKey, blankInstance);
                }
            }
        }

        public void Dispose()
        {
            if (_callbackCoordinator != null)
            {
                _callbackCoordinator.Unsubscribe(this);
            }
            _exceptionalConditions.Clear();
        }

        public object GetService(SessionLeaseKey leaseKey)
        {
            _exceptionalConditions.TryGetValue(leaseKey, out var instance);
            return instance ?? throw new InvalidOperationException(
                $"The requested service {leaseKey.StateOrKey} is not available. Make sure it has been configured");
        }

        public TService GetService<TService>(SessionLeaseKey leaseKey)
        {
            return (TService)GetService(leaseKey);
        }
    }
}
