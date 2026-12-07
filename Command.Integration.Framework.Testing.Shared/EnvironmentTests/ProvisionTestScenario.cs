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

using Command.Integration.Core.Bridge.Builder;
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using Command.Integration.Core.NameService.Implementation;
using Command.Integration.Core.Time;
using Command.Integration.Environment;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Pool.Implementation;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.EnvironmentTests
{
    public class ProvisionTestScenario : IDisposable
    {
        public string? Protocol { get; private set; }

        public (string ClientId, string ProtocolId, string ModuleName) TestData {
            get; private set; 
        }

        public ProvisionTestScenario()
        {
            //var nameService = new NameServiceFaçade();
            //TestData = (ClientId: nameService.CreateName(
            //    typeof(ProvisionTestScenario)),
            //ProtocolId: nameService.CreateName(
            //    typeof(IOffHook),
            //    [typeof(IOffHook), typeof(IRinging), typeof(IConnected),
            //                typeof(IOnHold)]),
            //ModuleName: "PhoneCall");
        }

        public void Initialize()
        {
        }

        public void Execute()
        {
            //using var session = new ExecutionSessionSimulator(
            //    services =>
            //    {
            //        services.AddIntegrationCoreServices();
            //        services.AddCoreDataContextServices();
            //        services.AddCoreBridgeBuilderServices();
            //        services.AddCoreBridgeServices();
            //        services.AddCoreCallbackCoordinationServices();
            //        services.AddWorkflowServices();
            //        services.AddStateMachineServices();
            //        services.AddTransient<IClientBridge, ClientBridge>();
            //        services.AddSingleton<TransitionObserver>();
            //        services.AddTransient<INonTerminalProxyHandler, NonTerminalProxyHandler>();
            //    }, [new (typeof(ICallbackCoordinator)), new (typeof(INameService)),
            //    new (typeof(IContext)), new(typeof(IStoredSettings<Type>)),
            //    new (typeof(IBridgeBuilder)), new (typeof(IClientBridge)),
            //    new(typeof(IStateMachine)), new (typeof(ICallbackCoordinatorInternal)),
            //    new(typeof(ICommandClock))
            //    ]);

            //var callbackCoordinator = session.GetRequiredService<ICallbackCoordinator>();
            //var clientBridge = session.GetRequiredService<IClientBridge>();
            //var pool = new ServicePool<string, IClientBridge>(
            //    [new PooledElement<IClientBridge>((IConfigurable)clientBridge,clientBridge)], 
            //    new PoolConfigurationHandler<IClientBridge>(callbackCoordinator));
            //var builder = session.GetRequiredService<IBridgeBuilder>();
            //builder.CreateModule("PhoneCall");
            //builder.Create<IOffHook>(DiscoveryOption.Complete);
            //builder.Build();

            //var secondClientBridge = pool!.GetService(
            //    new SessionLeaseKey(typeof(IClientBridge), TestData.ProtocolId,
            //        TestData.ClientId));
            //Protocol = ((IConfigurable)secondClientBridge).Protocol;
        }

        public void Dispose()
        {
        }
    }
}
