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

using Command.Integration.Workflow.BuildService;
using Command.Integration.Workflow.DTO;
using TestCase.Core;
using TestCase.Core.DTO;
using TestCase.Core.Implementation;
using static TestCase.Core.ReferTo;
namespace MvalidationTest.Command.Integration.TestResources.Workflow
{
    internal class WorkflowSelectPortProvider
        : IConnectionAdapter<IWorkflowConfiguration>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IWorkflowConfiguration>(
            ((Func<ServiceBuildingState, IStateConfiguration>)
            Instance<IWorkflowConfiguration>().Select).Method);
        public static readonly string SIGNATURE = _signature;

        private readonly IRequiredService<IStateConfiguration> _configurationProvider;

        public WorkflowSelectPortProvider(
            ITestcaseFactory testcaseFactory, IBroker broker)
        {
            _configurationProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IStateConfiguration>, IStateConfiguration>(
                broker, ServiceProvider<IStateConfiguration>.SIGNATURE);
        }
        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IWorkflowConfiguration> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .Input(_configurationProvider.GetService())
                .FuncMethod<ServiceBuildingState, IStateConfiguration>(
                    (workflow,state) => workflow.Select(state));
        }

        public void Request()
        {
            _configurationProvider.Request();
        }
    }

    internal class WorkflowStatePermitPortProvider
        : IConnectionAdapter<IStateConfiguration>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateConfiguration>(
            ((Func<ServiceBuildingTrigger, IStateConfiguration>)
            Instance<IStateConfiguration>().Permit).Method);
        public static readonly string SIGNATURE = _signature;

        private readonly IRequiredService<IStateConfiguration> _configurationProvider;

        public WorkflowStatePermitPortProvider(
            ITestcaseFactory testcaseFactory, IBroker broker)
        {
            _configurationProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IStateConfiguration>, IStateConfiguration>(
                broker, ServiceProvider<IStateConfiguration>.SIGNATURE);
        }
        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IStateConfiguration> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .Input(_configurationProvider.GetService())
                .FuncMethod<ServiceBuildingTrigger, IStateConfiguration>(
                    (workflow, state) => workflow.Permit(state));
        }

        public void Request()
        {
            _configurationProvider.Request();
        }
    }

    internal class WorkflowStateOnEntryPortProvider
        : IConnectionAdapter<IStateConfiguration>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateConfiguration>(
            ((Func<ServiceBuildingState, ServiceBuildingTrigger, IStateConfiguration>)
            Instance<IStateConfiguration>().OnEntry).Method);
        public static readonly string SIGNATURE = _signature;

        private readonly IRequiredService<IStateConfiguration> _configurationProvider;

        public WorkflowStateOnEntryPortProvider(
            ITestcaseFactory testcaseFactory, IBroker broker)
        {
            _configurationProvider = testcaseFactory.CreateRequiredService<
                IServiceProvider<IStateConfiguration>, IStateConfiguration>(
                broker, ServiceProvider<IStateConfiguration>.SIGNATURE);
        }
        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IStateConfiguration> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .Input(_configurationProvider.GetService())
                .FuncMethod<StateEntryData, IStateConfiguration>(
                    (workflow, entryData) => workflow.OnEntry(
                        entryData.State, entryData.Trigger));
        }

        public void Request()
        {
            _configurationProvider.Request();
        }
    }

    internal class WorkflowStateOnExitPortProvider
        : IConnectionAdapter<IStateConfiguration>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateConfiguration>(
            ((Action)Instance<IStateConfiguration>().OnExit).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IStateConfiguration> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .ActionMethod(
                    workflow => workflow.OnExit());
        }

        public void Request()
        {
        }
    }

    internal class WorkflowStateConfigurePortProvider
        : IConnectionAdapter<IStateConfiguration>
    {
        private static readonly string _signature = InvocationHelpers
            .InvocationSignature<IStateConfiguration>(
            ((Action<List<Action<IStateConfiguration>>>)
            Instance<IStateConfiguration>().Configure).Method);
        public static readonly string SIGNATURE = _signature;

        public string Signature => SIGNATURE;

        public ConnectionPortDescriptor ConfigureConnectionBuilder(IConnectionBuilder<IStateConfiguration> connectionBuilder)
        {
            return (ConnectionPortDescriptor)connectionBuilder
                .ActionMethod<List<Action<IStateConfiguration>>>(
                    (configuration, actions) => configuration.Configure(actions));
        }

        public void Request()
        {
        }
    }
}
