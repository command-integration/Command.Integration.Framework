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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Store;
using ErrorManagement;

namespace Command.Integration.Core.Configuration.Implementation
{
    internal class DynamicSettingConfigurator(
        IConfigurationStore store, 
        IConfigurationQuery configurationMap)
        : IConfigurator
    {
        private readonly Dictionary<string, ConfigurationParameter>
            _trackedParameters = [];

        public void ChangeParameter(string name, object? value)
        {
            ConfigurationParameter? parameter;
            if (!_trackedParameters.ContainsKey(name))
            {
                var setting = configurationMap.GetSetting(name);
                ErrorManagementExtension.Create()
                    .When(() => (setting == null)
                        || setting.ConfigurationType != ConfigurationType.Dynamic)
                    .Notify(ERRORS.NOT_FOUND, "configurable parameter",
                        $"named '{name}'");

                parameter = new ConfigurationParameter(
                    name, setting!.SettingType, value);

                _trackedParameters.Add(name, parameter);
            } else
            {
                var trackedParameter = _trackedParameters[name];
                parameter = new ConfigurationParameter(name, trackedParameter.ParameterType, value);
                _trackedParameters[name] = parameter;
            }

            // send the new change to the configuration store
            store.Store(parameter);
        }

        public void Configure(IConfigurable configurable, Type productType)
        {

            IEnumerable<ConfigurationSetting> settings = 
                configurationMap.GetSettingsFor(productType);
            
            configurable.Configure(settings);
            store.Subscribe(productType, settings);
        }

        void IConfigurator.Configure<TProduct>(TProduct product)
        {
            Configure(product, typeof(TProduct));
        }
    }
}
