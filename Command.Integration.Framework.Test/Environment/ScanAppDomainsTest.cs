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
using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.Configuration;

namespace Command.Integration.Framework.Test.Environment
{
    public class ScanAppDomainsTest
    {
        [Fact]
        public void TestValidationRules()
        {
            var t = typeof(IBridgeBuilderEnvelopeProxy);
            var isOfInterest = t.GetInterfaces()
                .Any(i => i.Equals(typeof(IModule)) || i.Equals(typeof(IOperationHandler))) &&
                t.Name.StripMarkers().EndsWith("EnvelopeProxy");
            var catalog = DomainConfigurationScanner.ScanAppDomain();
            Assert.Contains(typeof(IBridgeBuilder), catalog.ValidationRuleTypes);
            Assert.True(catalog.ProxyTypes.ContainsKey(typeof(IBridgeBuilder)));
            Assert.NotEmpty(catalog.GatewayStrategyTypes);
        }
    }
}
