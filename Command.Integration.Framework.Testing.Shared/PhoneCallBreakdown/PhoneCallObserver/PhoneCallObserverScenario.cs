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
using Command.Integration.Core.Bridge;
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.Time;
using Command.Integration.Environment.Configuration;
using Command.Integration.Environment.DTO;
using Command.Integration.Environment.Extensions;
using Command.Integration.Environment.Gateway.Implementation;
using Command.Integration.Environment.Pool;
using Command.Integration.Environment.Sessions;
using Command.Integration.Environment.TelephoneCallProtocolServices;
using Command.Integration.StateMachine.Extensions;
using Command.Integration.Validation.ExceptionBuilder.Implementation;
using Command.Integration.Validation.Extensions;
using Command.Integration.Workflow.Bridge.Implementation;
using Command.Integration.Workflow.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallObserver
{
    public class PhoneCallObserverScenario : IDisposable
    {
        private (Delegate callback, object?[] payload)[] _phoneCallTestData;
        ExecutionSession _session;
        public PhoneCallObserverScenario()
        {
            _session = ExecutionSessionBuilder.Create()
                .AddServicePool<IClientBridge, ClientBridge>(
                    5, (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
                            ConfigurationDomain.OnConfigSettingReady,
                            Action<string, ConfigurationSetting>,
                            IServicePool>
                        (
                            e => e.ConfigSettingReady,
                            p => p.ConfigSettingReadyHandler,
                            servicePool
                        ),
                    (ConfigurationSetting setting) => setting is ClientBridgeConfiguration)
                .AddServicePool<IServiceBridge, ServiceBridge>(
                    (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
                            ConfigurationDomain.OnConfigSettingReady,
                            Action<string, ConfigurationSetting>,
                            IServicePool>
                        (
                            e => e.ConfigSettingReady,
                            p => p.ConfigSettingReadyHandler,
                            servicePool
                        ),
                    (ConfigurationSetting setting) => setting is WorkflowConfigurationData)
                .AddServicePool<IInterceptionGateway, InterceptionGateway>(
                    5,
                    (cbCoordinator, servicePool) => cbCoordinator.Subscribe<
                            ConfigurationDomain.OnInterceptionGatewayDiscovered,
                            Action<string, ConfigurationSetting>,
                            IServicePool>
                        (
                            e => e.InterceptionGatewayDiscovered,
                            p => p.ConfigSettingReadyHandler,
                            servicePool
                        ),
                    (ConfigurationSetting setting) => setting is InterceptionGatewaySetting)
                .AddServicePool<IServiceBridgeTerminal>(
                    1, sp => [
                        (key: (object)ConfigurationConstants.EXCEPTION_BUILDER,
                        implementation: sp.GetRequiredService<ValidationExceptionBuilder>())
                    ])
                .RegisterSessionServices(services =>
                {
                    services.AddIntegrationCoreServices()
                        .AddCoreDataContextServices()
                        .AddCoreBridgeBuilderServices()
                        .AddCoreBridgeServices()
                        .AddTransient<ClientBridge>()
                        .AddCoreCallbackCoordinationServices()
                        .AddStateMachineServices()
                        .AddWorkflowServices()
                        .AddSingleton<ServiceBridge>()
                        .AddExceptionalConditionServices()
                        .AddEnvironment()
                        .AddTransient<InterceptionGateway>();
                }).AddSessionFacades([typeof(TransitionObserver)])

                    .ApplyConfigurationAction(s =>
                    {
                        s.GetRequiredService<IConfiguration>()
                            .Configure();
                    })
                .Build();
            _phoneCallTestData = CreateTestData();
        }
        public ICommandClock Clock => _session.GetRequiredService<ICommandClock>();
        public TransitionObserver Observer => _session.GetRequiredService<TransitionObserver>();
        private (Delegate callback, object?[] payload)[] CreateTestData()
        {
            var observer = _session.GetRequiredService<TransitionObserver>();
            return [
                (
                    callback:observer.OnDialed,
                    payload: ["Callee"]
                ),
                (
                    callback:observer.Log,
                    payload: [
                        ((Expression<Func<IOffHook, Func<string, IRinging>>>)
                        (s => s.CallDialed)).SelectMethodExpression()]
                ),
                (
                    callback:observer.StartCallTimer,
                    payload:[]
                ),
                (
                    callback:observer.Log,
                    payload: [
                        ((Expression<Func<IRinging, Func<IConnected>>>)
                        (s => s.CallConnected)).SelectMethodExpression()]
                ),
                (
                    callback:observer.OnSetVolume,
                    payload: [75]
                ),
                (
                    callback:observer.OnMute,
                    payload: []
                ),
                (
                    callback:observer.Log,
                    payload: [
                        ((Expression<Func<IConnected, Func<IOnHold>>>)
                        (s => s.PlaceOnHold)).SelectMethodExpression()]
                ),
                (
                    callback:observer.Log,
                    payload: [
                        ((Expression<Func<IOnHold, Func<IConnected>>>)
                        (s => s.TakeOffHold)).SelectMethodExpression()
                    ]
                ),
                (
                    callback:observer.OnUnmute,
                    payload: []
                ),
                (
                    callback:observer.StopCallTimer,
                    payload: []
                ),
                (
                    callback:observer.Log,
                    payload: [
                        ((Expression<Func<IConnected, Func<IOffHook>>>)
                        (s => s.LeftMessage)).SelectMethodExpression()]
                )];
        }

        public void Initialize()
        {
            _session.GetRequiredService<TransitionObserver>()
                .Subscribe();
        }

        public void Execute()
        {
            _session.GetRequiredService<TransitionObserver>()
                .TransitionLog.Clear();
            for (int i = 0; i < _phoneCallTestData.Length; i++)
            {
                _phoneCallTestData[i].callback.DynamicInvoke(
                    _phoneCallTestData[i].payload);
            }
        }

        public void Dispose()
        {
            _session.Dispose();
        }
    }
}
