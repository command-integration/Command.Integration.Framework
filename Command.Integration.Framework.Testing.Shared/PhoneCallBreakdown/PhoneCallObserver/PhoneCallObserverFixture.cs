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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Extensions;
using Command.Integration.Environment;
using Command.Integration.Environment.Extensions;
using Command.Integration.Environment.Session;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallObserver
{
    public class PhoneCallObserverFixture
        : IDisposable
    {
        public void Dispose()
        {
        }

        public IServiceCollection Services { get; } = new ServiceCollection();

        public PhoneCallObserverFixture() 
        {
            Services.AddIntegrationCoreServices();
            Services.AddCoreDataContextServices();
            Services.AddCoreNameStoreServices();
            Services.AddCoreBridgeServices();
            Services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            Services.Replace(ServiceDescriptor.Transient<IClientBridge>(sp =>
            {
                var context = sp.GetRequiredService<IClientBridgeContext>();
                var transitionObserver = sp.GetRequiredService<TransitionObserver>();
                return new ObserverClientBridgeSimulator(context, transitionObserver);
            }));
            Services.AddSingleton<TransitionObserver>();
            Services.AddSingleton<IEnvironmentContext, TelephoneCallSession>();
        }
    }
}
