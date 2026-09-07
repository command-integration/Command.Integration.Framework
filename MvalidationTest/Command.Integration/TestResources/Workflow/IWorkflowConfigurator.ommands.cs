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

using Command.Integration.Workflow;
using Command.Integration.Workflow.BuildService;
using Command.Integration.Workflow.DTO;
using Command.Integration.Workflow.StatelessBridge;
using Command.Integration.Workflow.StatelessBridge.Implementation;
using ErrorManagement;
using TestCase.Core;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;

namespace MvalidationTest.Command.Integration.TestResources.Workflow
{
    internal class WorkflowConfiguratorFactoryMethod :
        IFactoryMethodProvider<WorkflowConfigurator>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<WorkflowConfigurator>();
        public static readonly string SIGNATURE = _signature;

        private readonly IBroker _broker;
        private WorkflowConfigurator? _configurator = null;

        public WorkflowConfiguratorFactoryMethod(IBroker broker)
        {
            _broker = broker;
        }

        public string Signature => SIGNATURE;

        public void Build(Type targetType)
        {
            _configurator = Create();
        }

        public WorkflowConfigurator Create(params object[] args)
        {
            return new WorkflowConfigurator();
        }

        public object? GetService(Type targetType)
        {
            ErrorManagementExtension.Create()
                .When(() => _configurator == null)
                .Notify(ERRORS.SERVICE_BUILD_STAGE_PENDING, nameof(WorkflowConfigurator))
                .Throw<InvalidOperationException>();

            return _configurator;
        }

        public void Provide()
        {
            _broker.AddProvision(
                new TestCase.Core.DTO.Provision()
                {
                    Provider = this,
                    Signature = _signature,
                    TargetType = typeof(WorkflowConfigurator)
                });
        }
    }

    internal class WorkflowConfiguratorCommonExtension
        : ExtensionBase<WorkflowConfigurator>
    {

        public WorkflowConfiguratorCommonExtension
            (ITestcaseFactory testcaseFactory, IBroker broker) : base(testcaseFactory, broker)
        {
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [              
                // factory method providers
                new WorkflowConfiguratorFactoryMethod(Broker),

                new OUTExpectationProvider<WorkflowConfigurator>(
                    TestcaseFactory, Broker,
                    WorkflowConfiguratorStateConfiguratorStateVariable.SIGNATURE,
                    WorkflowConfiguratorFactoryMethod.SIGNATURE),

                new OUTExpectationProvider<WorkflowConfigurator>(
                    TestcaseFactory, Broker,
                    WorkflowConfiguratorStateEntryConfiguratorStateVariable.SIGNATURE,
                    WorkflowConfiguratorFactoryMethod.SIGNATURE),

                new OUTExpectationProvider<WorkflowConfigurator>(
                    TestcaseFactory, Broker,
                    WorkflowConfiguratorStateExitConfiguratorStateVariable.SIGNATURE,
                    WorkflowConfiguratorFactoryMethod.SIGNATURE),
            ];
        }

    }
    internal class WorkflowConfiguratorStateExtension
        : ExtensionBase<WorkflowConfigurator>
    {
        private readonly ServiceBuildingState _state;
        private readonly ServiceBuildingTrigger _trigger;
        private readonly StateEntryData _entryData;
        public WorkflowConfiguratorStateExtension
            (ITestcaseFactory testcaseFactory, IBroker broker,
            StateEntryData entryData) : base(testcaseFactory, broker)
        {
            _state = entryData.State;
            _trigger = entryData.Trigger;
            _entryData = entryData;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [
                // service providers
                new ServiceProvider<IWorkflow>(TestcaseFactory, Broker)
                    .As<IWorkflowConfiguration>(),
                
                new SecondaryServiceProvider<IWorkflowConfiguration,IWorkflow>(TestcaseFactory, Broker),
                
                new ServiceProvider<IStateConfiguration>(TestcaseFactory, Broker),
                // command providers
                new FuncCommandProvider<WorkflowConfigurator,
                ServiceBuildingState, IStateConfigurator>(
                    TestcaseFactory, Broker,
                    new WorkflowConfiguratorConfigureUnitTestCommand(),
                    WorkflowConfiguratorConfigureUnitTestCommand.SIGNATURE,
                    WorkflowConfiguratorStateConfiguratorStateVariable.SIGNATURE),

                new FuncCommandProvider<WorkflowConfigurator,
                ServiceBuildingTrigger, IStateEntryConfigurator>(
                    TestcaseFactory, Broker,
                    new WorkflowConfiguratorPermitUnitTestCommand(),
                    WorkflowConfiguratorPermitUnitTestCommand.SIGNATURE,
                    WorkflowConfiguratorStateEntryConfiguratorStateVariable.SIGNATURE),

                new FuncCommandProvider<WorkflowConfigurator,
                StateEntryData, IStateExitConfigurator>(
                    TestcaseFactory, Broker,
                    new WorkflowConfiguratorOnEnterWithDepartureUnitTestCommand(),
                    WorkflowConfiguratorOnEnterWithDepartureUnitTestCommand.SIGNATURE,
                    WorkflowConfiguratorStateEntryConfiguratorStateVariable.SIGNATURE),

                new ActionCommandProvider<WorkflowConfigurator>(
                    TestcaseFactory, Broker,
                    new WorkflowConfiguratorOnExitUnitTestCommand()),

                // command data providers
                new SimpleCommandDataProvider<ServiceBuildingState>(Broker,
                    WorkflowConfiguratorConfigureUnitTestCommand.SIGNATURE,
                    _state),

                new SimpleCommandDataProvider<ServiceBuildingTrigger>(Broker,
                    WorkflowConfiguratorPermitUnitTestCommand.SIGNATURE,
                    _trigger),

                new SimpleCommandDataProvider<StateEntryData>(Broker,
                    WorkflowConfiguratorOnEnterWithDepartureUnitTestCommand.SIGNATURE,
                    _entryData),

                // data port providers
                new DataPortProvider<IWorkflowConfiguration,ServiceBuildingState>(
                    TestcaseFactory, Broker,
                    new WorkflowSelectPortProvider(TestcaseFactory, Broker)),

                new DataPortProvider<IStateConfiguration,ServiceBuildingTrigger>(
                    TestcaseFactory, Broker,
                    new WorkflowStatePermitPortProvider(TestcaseFactory, Broker)),

                new DataPortProvider<IStateConfiguration,StateEntryData>(
                    TestcaseFactory, Broker,
                    new WorkflowStateOnEntryPortProvider(TestcaseFactory, Broker)),

                new SignalPortProvider<IStateConfiguration>(
                    TestcaseFactory, Broker,
                    new WorkflowStateOnExitPortProvider()),

                // state variable providers
                new StateVariableProvider<IStateConfigurator>(Broker,
                    WorkflowConfiguratorStateConfiguratorStateVariable.SIGNATURE),

                new StateVariableProvider<IStateEntryConfigurator>(
                    Broker,
                    WorkflowConfiguratorStateEntryConfiguratorStateVariable.SIGNATURE),

                new StateVariableProvider<IStateExitConfigurator>(
                    Broker,
                    WorkflowConfiguratorStateEntryConfiguratorStateVariable.SIGNATURE),

                // expectation providers
                new ServiceExpectationProvider<IStateConfiguration>(
                    TestcaseFactory,Broker, WorkflowConfiguratorStateConfiguratorStateVariable.SIGNATURE),
                
                new ExpectationProvider(Broker,
                    WorkflowSelectPortProvider.SIGNATURE,
                    _state),

                new ExpectationProvider(Broker,
                    WorkflowStatePermitPortProvider.SIGNATURE,
                    _state),

                new ExpectationProvider(Broker,
                    WorkflowStateOnEntryPortProvider.SIGNATURE,
                    _entryData),

                new OUTExpectationProvider<WorkflowConfigurator>(
                    TestcaseFactory, Broker,
                    WorkflowConfiguratorStateConfiguratorStateVariable.SIGNATURE,
                    WorkflowConfiguratorFactoryMethod.SIGNATURE),
            ];
        }
    }

    internal class WorkflowConfiguratorWorkflowExtension
        : ExtensionBase<WorkflowConfigurator>
    {
        private readonly List<Action<IStateConfiguration>> _configurationActions;
        public WorkflowConfiguratorWorkflowExtension(
            ITestcaseFactory testcaseFactory, IBroker broker,
            List<Action<IStateConfiguration>> configurationActions) : base(testcaseFactory, broker)
        {
            _configurationActions = configurationActions;
        }

        protected override IEnumerable<IProvider> GetProviders()
        {
            return [
                // services providers
                new ServiceProvider<IWorkflow>(TestcaseFactory, Broker),

                // command provider
                new ActionCommandProvider<WorkflowConfigurator, IWorkflow>(
                    TestcaseFactory, Broker,
                    new WorkflowConfiguratorConfigureServiceUnitTestCommand(),
                    ServiceDataProvider<IWorkflow>.SIGNATURE),

                // command data providers
                new ServiceDataProvider<IWorkflow>(TestcaseFactory, Broker),

                // port providers
                new DataPortProvider<IStateConfiguration, List<Action<IStateConfiguration>>>(
                    TestcaseFactory, Broker, new WorkflowStateConfigurePortProvider()),

                // expectation providers
                new ExpectationProvider(Broker, WorkflowStateConfigurePortProvider.SIGNATURE,
                    (object?)_configurationActions),
            ];
        }
    }

    internal static class WorkflowConfiguratorStateConfiguratorStateVariable
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateConfiguration>();
        public static readonly string SIGNATURE = _signature;
    }

    internal static class WorkflowConfiguratorStateEntryConfiguratorStateVariable
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateEntryConfigurator>();
        public static readonly string SIGNATURE = _signature;
    }

    internal static class WorkflowConfiguratorStateExitConfiguratorStateVariable
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateExitConfigurator>();
        public static readonly string SIGNATURE = _signature;
    }

    internal class WorkflowConfiguratorConfigureUnitTestCommand
        : IFuncCommandAdaptor<WorkflowConfigurator,
            ServiceBuildingState, IStateConfigurator>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<WorkflowConfigurator>(
            ((Func<ServiceBuildingState, IStateConfigurator>)
            Instance<WorkflowConfigurator>().Configure).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public IStateConfigurator? Invoke
            (WorkflowConfigurator configurator,
            ServiceBuildingState state)
        {
            return configurator.Configure(state);
        }
    }

    internal class WorkflowConfiguratorPermitUnitTestCommand
        : IFuncCommandAdaptor<WorkflowConfigurator,
            ServiceBuildingTrigger, IStateEntryConfigurator>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<WorkflowConfigurator>(
            ((Func<ServiceBuildingTrigger, IStateEntryConfigurator>)
           Instance<WorkflowConfigurator>().Permit).Method);

        public static readonly string SIGNATURE = _signature;
        public string Signature => SIGNATURE;

        public IStateEntryConfigurator? Invoke(WorkflowConfigurator configurator,
            ServiceBuildingTrigger trigger)
        {
            return configurator.Permit(trigger);
        }
    }

    internal class WorkflowConfiguratorOnEnterWithDepartureUnitTestCommand
        : IFuncCommandAdaptor<WorkflowConfigurator,
            StateEntryData, IStateExitConfigurator>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<WorkflowConfigurator>(
            ((Func<ServiceBuildingState, ServiceBuildingTrigger, IStateExitConfigurator>)
           Instance<WorkflowConfigurator>().OnEntry).Method);

        public static readonly string SIGNATURE = _signature;
        public string Signature => SIGNATURE;

        public IStateExitConfigurator? Invoke(
            WorkflowConfigurator configurator,
            StateEntryData? entryData)
        {
            ErrorManagementExtension.Create()
                .When(() => entryData == null)
                .Notify(ERRORS.IS_REQUIRED, entryData)
                .Throw<ArgumentException>();

            return configurator.OnEntry(entryData.State, entryData.Trigger);
        }
    }

    internal class WorkflowConfiguratorOnExitUnitTestCommand
        : IActionCommandAdaptor<WorkflowConfigurator>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<WorkflowConfigurator>(
            ((Action)Instance<WorkflowConfigurator>().OnExit).Method);

        public static readonly string SIGNATURE = _signature;
        public string Signature => SIGNATURE;

        public void Invoke(WorkflowConfigurator configurator)
        {
            configurator.OnExit();
        }
    }

    internal class WorkflowConfiguratorConfigureServiceUnitTestCommand
        : IActionCommandAdaptor<WorkflowConfigurator, IWorkflow>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<WorkflowConfigurator>(
            ((Action<IWorkflow>)Instance<WorkflowConfigurator>().Configure).Method);

        public static readonly string SIGNATURE = _signature;
        public string Signature => SIGNATURE;

        public void Invoke(WorkflowConfigurator configurator,
            IWorkflow? workflow)
        {
            ErrorManagementExtension.Create()
                .When(() => workflow == null)
                .Notify(ERRORS.IS_REQUIRED, nameof(workflow))
                .Throw<ArgumentException>();

            configurator.Configure(workflow!);
        }
    }

}