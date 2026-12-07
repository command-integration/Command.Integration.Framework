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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.DTO;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Builder.Events
{
    public interface IConfigurationEvent
        : IDomainElement
    {
        MethodCallExpression EventMethod();
    }
    public interface IInitializationEvent
        : IConfigurationEvent
    {
        void ConfigSettingReady(string protocolId, ConfigurationSetting setting);
    }

    public interface IValidationEvent
        : IConfigurationEvent
    {
        void ValidationRuleDefined(
            Type moduleType, 
            Func<MethodInfo, object?[], Exception> rule);
    }
    public interface IInterceptionGatewayEvent
        : IConfigurationEvent
    {
        void InterceptionGatewayDiscovered(string protocolId, ConfigurationSetting setting);        
    }
}
