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
using Command.Integration.Core.Command;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Store;
using System.Reflection;

namespace Command.Integration.Core.Interceptor.Implementation
{
    internal class SimpleInterceptorConfigurator<TConfigurable>(
        IDataTypeStore dataTypeStore,
        ICommandAndDataFactory factory,
        IConfigurationStore store)
        : IConfigurator<TConfigurable>
        where TConfigurable : class, IConfigurable
    {

        private void DiscoverMembers()
        {
            var configurableType = typeof(TConfigurable);
            var serviceType = configurableType.GenericTypeArguments[0];

            ///TODO: Full implementation is pending
            var methods = serviceType.GetMethods();

            // storing methods
            for (int i = 0; i < methods.Length; i++)
            {
                var method = methods[i];
                ICommand command = (method.ReturnType == typeof(void)
                    && method.GetParameters().Length == 0)
                    ? factory.CreateActionCommand(method.Name)
                    : dataTypeStore.FindMatchingCommand(method);

                store.Store(
                    new ConfigurationItem<ICommand, MethodInfo>(
                        command, method));                    
            }
        }


        public void Configure(TConfigurable configurable)
        {
            DiscoverMembers();
            configurable.Configure();
        }
    }
}
