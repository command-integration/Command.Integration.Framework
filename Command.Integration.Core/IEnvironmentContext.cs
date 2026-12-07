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

namespace Command.Integration.Core
{
    public interface IEnvironmentContext
    {
        TModule GetModule<TModule>()
            where TModule: class;

        TModule GetModule<TModule>(object key);
        
        TModule GetModule<TModule>(string protocolId);
        
        TModule GetModule<TModule>(string clientId, string protocolId)
            where TModule: class;
        
        object GetModule(Type moduleType);
        
        object GetModule(Type moduleType, object key);
        
        object GetModule(Type moduleType, string protocolId);

        object GetModule(Type moduleType, string clientId, string protocolId);
    }
}
