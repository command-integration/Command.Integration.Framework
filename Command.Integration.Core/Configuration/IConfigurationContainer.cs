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

namespace Command.Integration.Core.Configuration
{
    //configuration setting names should be
    //1. unique
    //2. camelCase, PascalCase, snake_case 
    public interface IConfigurationContainer
    {
        void CreateSetting(
            ConfigurationSetting setting, params Type[] products);
    }

    public interface IConfigurationQuery
    {
        ConfigurationSetting? GetSetting(string name);
        ConfigurationSetting? GetSetting(Type settingType, string name);
        IEnumerable<ConfigurationSetting> GetSettingsFor(Type productType);
        IEnumerable<ConfigurationSetting> GetSettingsFor<TProduct>()
            where TProduct : IConfigurable;
    }
}
