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


using Command.Integration.Core.DTO;
using ErrorManagement;

namespace Command.Integration.Core.Configuration.Implementation
{
    public class ConfigurationAction
        : IConfigurationAction
    {
        private readonly List<ConfigurationParameter> _parameters = [];
        public void AddChange(ConfigurationParameter parameter)
        {
            ErrorManagementExtension.Create()
                .When(()=>parameter == null)
                .Notify(ERRORS.IS_REQUIRED, nameof(parameter))
                .Throw<ArgumentException>();
            _parameters.Add(parameter);
        }

        public void ApplyWith(Action<ConfigurationParameter> configurationAction)
        {
            ErrorManagementExtension.Create()
                .When(() => configurationAction == null)
                .Notify(ERRORS.IS_REQUIRED, nameof(configurationAction))
                .Throw<ArgumentException>();
            _parameters.ForEach(p => configurationAction((ConfigurationParameter)p));            
        }
    }
}
