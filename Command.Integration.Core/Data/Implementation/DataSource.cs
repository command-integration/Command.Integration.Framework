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
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using ErrorManagement;

namespace Command.Integration.Core.Data.Implementation
{
    public abstract class DataSourceBase
        : IConfigurable, IDataSource
    {
        public string CommandName { get; private set; } = string.Empty;

        public void Configure(ConfigurationSetting settings)
        {
            CommandName = ((CommandName)settings).Name;
        }
    }

    public class DataSource<TData>(IDataChannel<TData> commandData)
        : DataSourceBase, IDataSource<TData>
    {
        public void Generate(TData? data)
        {
           commandData.Produce(data, CommandName);
        }
    }
}
