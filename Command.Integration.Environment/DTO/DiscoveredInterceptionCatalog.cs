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

namespace Command.Integration.Environment.DTO
{
    public sealed record DiscoveredInterceptionCatalog(
        IReadOnlyList<Type> ExceptionalConditions,
        IReadOnlyDictionary<Type,Type> ProxyTypes,
        IReadOnlyList<Type> GatewayStrategyTypes,
        IReadOnlyDictionary<Type,Type> ValidationRuleTypes,
        IReadOnlyList<Type> InterceptionActions)
    {
        public IReadOnlyDictionary<Type, IEnumerable<InterceptionConfigurationData>>
            GetRequiredProxies()
        {
            return ProxyTypes
                .Where(tpp => ValidationRuleTypes.ContainsKey(tpp.Key))
                .Select(tpp => KeyValuePair.Create(
                    tpp.Key,
                    ValidationRuleTypes
                        .Where(trp => trp.Key == tpp.Key)
                        .Select(trp => new InterceptionConfigurationData(
                            trp.Key,
                            tpp.Value.GetConstructor([trp.Key, typeof(IInterceptionGateway)])!,
                            ()=>Enumerable.Empty<Type>())))).ToDictionary();
        }
    }    
}
