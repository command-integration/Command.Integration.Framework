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

using Command.Integration.Core.Bridge;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.TelephoneCallProtocolServices;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallClientBridge
{
    internal class ServiceBridgeSimulator(
        INameService nameService)
        : IServiceBridge, IConfigurable
    {
        public string Protocol => string.Empty;

        public void Configure(ConfigurationSetting settings)
        {
        }

        public FSMOutput Process(IDataChannel<FSMInput> channel)
        {
            channel.Clear();
            var transition = typeof(IState).GetMethod(
                nameof(IOffHook.End))!.ToCallExpression(typeof(IOffHook));
            return new FSMOutput(DateTime.Now, typeof(IOffHook),
                transition, Array.Empty<object?>(), null);
        }

        public void Reset()
        {
        }
    }
}
