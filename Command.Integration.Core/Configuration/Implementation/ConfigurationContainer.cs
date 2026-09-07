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

namespace Command.Integration.Core.Configuration.Implementation
{
    internal class ConfigurationContainer
        : IConfigurationContainer, IConfigurationQuery
    {
        private readonly Dictionary<ConfigurationSetting, List<Type>> _settings = [];
        public void CreateSetting(
            ConfigurationSetting setting, params Type[]? products)
        {
            _settings.Add(setting, [..(products ?? [])]);
        }

        public ConfigurationSetting? GetSetting(string name)
        {
            return _settings.Keys.FirstOrDefault(s=>s.Name == name);
        }

        public ConfigurationSetting? GetSetting(Type settingType, string name)
        {
            var kvp = _settings.Where(kv=>
                kv.Key.Name == name && kv.Value.Contains(settingType));
            return kvp.Any() ? kvp.First().Key : null;
        }

        public IEnumerable<ConfigurationSetting> GetSettingsFor<TProduct>()
            where TProduct : IConfigurable
        {
            return GetSettingsFor(typeof(TProduct));
        }

        public IEnumerable<ConfigurationSetting> GetSettingsFor(Type productType)
        {
            var productSettings = _settings.Where(kv => kv.Value.Contains(
                productType))
                .Select(kvp => kvp.Key)
                .ToArray();
            return productSettings;
        }
    }
}
