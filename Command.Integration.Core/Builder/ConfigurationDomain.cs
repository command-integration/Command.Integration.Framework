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
using Command.Integration.Core.Builder.Events;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Builder
{
    public abstract class ConfigurationDomain
        : Domain
    {
        public sealed class OnConfigSettingReady
            : IInitializationEvent
        {
            public string Name => nameof(OnConfigSettingReady);

            public void ConfigSettingReady(string protocolId, ConfigurationSetting setting)
            {
            }

            public MethodCallExpression EventMethod()
            {
                return ((Expression<Func<OnConfigSettingReady, Action<string, ConfigurationSetting>>>)
                    (e => e.ConfigSettingReady)).SelectMethodExpression();
            }
        }

        public sealed class OnInterceptionGatewayDiscovered
            : IInterceptionGatewayEvent
        {
            public string Name => nameof(OnInterceptionGatewayDiscovered);

            public MethodCallExpression EventMethod()
            {
                return ((Expression<Func<
                    OnInterceptionGatewayDiscovered, 
                    Action<string,ConfigurationSetting>>>)
                    (e => e.InterceptionGatewayDiscovered)).SelectMethodExpression();
            }

            public void InterceptionGatewayDiscovered(string wrappableService, ConfigurationSetting setting)
            {
            }
        }

        public sealed class OnValidationRuleDefined
            : IValidationEvent
        {
            public string Name => nameof(OnValidationRuleDefined);

            public MethodCallExpression EventMethod()
            {
                return ((Expression<Func<OnValidationRuleDefined,
                    Action<Type, Func<MethodInfo, object?[], Exception>>>>)
                    (e=>e.ValidationRuleDefined)).SelectMethodExpression();
            }

            public void ValidationRuleDefined(Type moduleType, Func<MethodInfo, object?[], Exception> rule)
            {
            }
        }

        public sealed class OnExceptionalConditionCreated
            : IConfigurationEvent
        {
            public string Name => nameof(OnExceptionalConditionCreated);

            public MethodCallExpression EventMethod()
            {
                return ((Expression<Func<OnExceptionalConditionCreated, Action<string, ConfigurationSetting>>>)
                    (e => e.ExceptionalConditionCreated)).SelectMethodExpression();
            }

            public void ExceptionalConditionCreated(string conditionId, ConfigurationSetting setting)
            {
            }
        }
    }
}
