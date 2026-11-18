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

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class EnvironmentContext(
        IEnvironmentConfigurationContext context)
        : IEnvironmentContext
    {
        public TModule GetModule<TModule>() where TModule : class
        {
            return (TModule)GetModule(typeof(TModule));
        }

        public object GetModule(Type moduleType)
        {
            var handler = context.GetValidationEnvironmentHandler();
            return handler.GetValidationProxy(context, moduleType);
        }

        public TModule GetModule<TModule>(string clientId, string protocolId, string purpose) where TModule : class
        {
            throw new NotImplementedException();
        }

        public object GetModule(Type moduleType, string clientId, string protocolId, string purpose)
        {
            throw new NotImplementedException();
        }

        public TModule GetModule<TModule>(object key)
        {
            throw new NotImplementedException();
        }

        public object GetModule(Type moduleType, object key)
        {
            throw new NotImplementedException();
        }
    }
}
