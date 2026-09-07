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
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using ErrorManagement;

namespace Command.Integration.Command.Implementation
{
    internal  abstract class CommandBase 
        : ICommand, IConfigurable
    {
        public string CommandName { get; private set; } = string.Empty;
        
        public virtual Action<object?>? ExecuteDelegate => throw new NotSupportedException("Applicable only to the generic version.");

        public void Configure(ConfigurationSetting settings)
        {
            CommandName = ((CommandName)settings).Name;
        }
    }
    internal class ActionCommand(ICommandSignal signal)
        : CommandBase, IActionCommand
    {

        public void Execute()
        {
            signal.Create();
        }
    }

    internal class ActionCommand<TData>(
        IDataSource<TData> dataSource)
        : CommandBase, IActionCommand<TData>
    {

        public override Action<object?> ExecuteDelegate => (data) => Execute((TData?)data);

        public void Execute(TData? data)
        {
            dataSource.Generate(data);
        }
    }
}
