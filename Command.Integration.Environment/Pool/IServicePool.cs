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
using Command.Integration.Environment.DTO;
namespace Command.Integration.Environment.Pool
{
    public interface IServicePool
    {
        void Clear();
        object GetService(SessionLeaseKey leaseKey);
        void ConfigSettingReadyHandler(object protocolId, ConfigurationSetting setting);
    }

    public interface IServicePool<TService>
        : IServicePool
        where TService : class
    {
        TService GetService(SessionLeaseKey key);
    }
}
