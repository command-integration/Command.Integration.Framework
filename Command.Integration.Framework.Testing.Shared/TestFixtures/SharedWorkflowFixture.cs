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
using Command.Integration.Core.Extensions;
using Command.Integration.Environment.Extensions;
using Command.Integration.Framework.Testing.Shared.TestServices;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.TestFixtures
{
    public class SharedWorkflowFixture : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public SharedWorkflowFixture()
        {
            Services.AddIntegrationCoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreNameStoreServices();
            Services.AddCoreDataStoreServices();
            Services.AddCoreBridgeServices();
            Services.AddCoreCallbackCoordinationServices();
            Services.AddWorkflowServices();
            Services.AddValidationEnvironment();
            Services.AddSingleton<TransitionObserver>();
            Services.AddKeyedSingleton<IServiceBridgeTerminal, PhoneCallTerminal>("PhoneCall");
        }

    }
}
