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

using Command.Integration.Environment.Configuration.Implementation;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.FrameworkValidationRules;

namespace Command.Integration.Environment.Configuration.ServiceInterceptionStrategies
{
    internal class MinimumModuleInterceptionStrategy
        : InterceptionGatewayStrategyBase
    {
        public MinimumModuleInterceptionStrategy()
            : base(Filter())
        {
        }

        private static IEnumerable<(Type Target, Type EnvelopProxy)> Filter()
        {
            var catalog = DomainConfigurationScanner.ScanAppDomain();
            return catalog.ProxyTypes
                .Where(kvp=>catalog.ValidationRuleTypes.ContainsKey(kvp.Key))
                .Select(kvp=>(Target: kvp.Key, EnvelopProxy: kvp.Value));
        }

        protected override InterceptionActionTree ExtendedActionTree(InterceptionActionTree interceptionActionTree)
        {
            interceptionActionTree.Append(typeof(IValidationAction));
            return interceptionActionTree;
        }
    }
}
