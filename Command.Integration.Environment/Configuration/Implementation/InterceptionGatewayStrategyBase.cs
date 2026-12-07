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
using Command.Integration.Environment.DTO;
using System.Reflection;

namespace Command.Integration.Environment.Configuration.Implementation
{
    public abstract class InterceptionGatewayStrategyBase(
        IEnumerable<(Type Target, Type EnvelopProxy)> interceptionTargets
    ) : IInterceptionGatewayStrategy
    {
        public IEnumerable<ConfigurationData> Create()
        {
            return InterceptionTargets()
                .Select(typeAndCtor =>
                {
                    var actionTree= ExtendedActionTree(
                        new InterceptionActionTree(new InterceptionActionNode()));
                    return new InterceptionConfigurationData(
                        typeAndCtor.Target,
                        typeAndCtor.ProxyConstructor,
                        () => actionTree.GetExecutionSequence());
                });
        }

        protected abstract InterceptionActionTree ExtendedActionTree(InterceptionActionTree interceptionActionTree);

        protected virtual IEnumerable<
            (Type Target, ConstructorInfo ProxyConstructor)
        > InterceptionTargets()
        {
            return interceptionTargets.Select(
                tAndP =>
                {
                    var proxyType = tAndP.EnvelopProxy;
                    var constructor = proxyType.GetConstructor([
                        tAndP.Target, typeof(IInterceptionGateway)]);
                    return (Target: tAndP.Target, Constructor: constructor!);
                });
        }
    }
}
