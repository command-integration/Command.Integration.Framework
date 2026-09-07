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
using Command.Integration.Core.Extensions;

namespace Command.Integration.Core.Configuration.Implementation
{
    public abstract class ConfigurableBase
        : IConfigurable
    {
        private readonly List<ConfigurationSetting> _configurationSettings = [];
        private readonly Dictionary<string,ConfigurationParameter> _configurationParameters = [];

        public Dictionary<string, object?> StaticSettings => _configurationSettings
            .Select(s => KeyValuePair.Create(s.Name, s.Value))
            .ToDictionary();

        public Dictionary<string, object?> DynamicSettings 
            => _configurationParameters.Select(
                    p=>KeyValuePair.Create(p.Key.ToPascalCase(), p.Value.Value)
                ).ToDictionary();

        protected virtual bool GrantVisit(ConfigurationParameter parameter)
        {
            return _configurationParameters.ContainsKey(parameter.Name)
                && _configurationSettings
                .Any(s => s.Name == parameter.Name
                && s.ConfigurationType == ConfigurationType.Dynamic);
        }

        protected virtual void UpdateParameter(
            ConfigurationParameter newParameter)
        {
            _configurationParameters[newParameter.Name] = newParameter; 
        }
        public virtual void Accept(
            IConfigurationVisitor visitor,
            ConfigurationParameter parameter)
        {
            if (GrantVisit(parameter))
            {
                visitor.Visit(
                    this,
                    (ConfigurationParameter parameter) =>
                    _configurationParameters[parameter.Name] = parameter);
            }
        }

        public virtual void Configure(IEnumerable<ConfigurationSetting> configSettings)
        {
            ValidateSettings(configSettings);
            foreach (var configSetting in configSettings)
            {
                _configurationSettings.Add(configSetting);

                if (configSetting.ConfigurationType == ConfigurationType.Dynamic)
                {
                    var parameter = new ConfigurationParameter(
                        configSetting.Name,
                        configSetting.SettingType,
                        configSetting.Value);
                    _configurationParameters.Add(parameter!.Name, parameter);
                }
            }
        }

        public bool HasConfigurableParameter(string Name, Type ParameterType)
        {
            return _configurationSettings
                .Any(s => s.Name == Name
                    && s.ConfigurationType == ConfigurationType.Dynamic);
        }

        virtual protected string GetParameterName(ConfigurationSetting setting)
        {
            return setting.Name.ToPascalCase();
        }

        virtual protected void ValidateSettings(IEnumerable<ConfigurationSetting> settings) { }
    }
}
