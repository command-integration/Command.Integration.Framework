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
using Command.Integration.Core.Builder;
using Command.Integration.Core.DTO;
using Command.Integration.Environment.DTO;
using System.Linq.Expressions;

namespace Command.Integration.Environment.Gateway.Implementation
{
    public class InterceptionGateway(
        IInterceptionGatewayContext context
    ) : IInterceptionGateway, IConfigurable
    {
        public string? Protocol => context.GetProtocol();

        public void Configure(ConfigurationSetting settings)
        {
            if (settings is InterceptionGatewaySetting gatewaySetting)
            {
                var nameService = context.GetNameService();
                context.SetExecutionSequence(
                    gatewaySetting.ExecutionSequence.Select(ia=>
                        new InterceptionActionState(nameService.CreateName(ia), ia)));
            }
            else
            {
                throw new ArgumentException(
                    $"Expecting {nameof(InterceptionGatewaySetting)}", 
                    nameof(settings));
            }
        }

        public InterceptionOutcome Intercept(MethodCallExpression methodCall, object?[] arguments)
        {
            IInterceptionHandler handler = context.GetInterceptionHandler();
            var aggregateOutcome = handler.Execute(context, methodCall, arguments);
            return new InterceptionOutcome(
                aggregateOutcome.ShouldProceed,
                aggregateOutcome.AnyGateAction ? OnGate : null,
                null,
                (methodCall.Method.ReturnType != typeof(void)
                    && aggregateOutcome.AnyOnTargetCompleted) ? OnResult : null);
        }

        public void Reset()
        {
            throw new NotSupportedException(
                $"{nameof(IInterceptionGateway)} could not be used in a stateless (singleton) pool.");
        }

        private void OnGate()
        {
            List<Action> gateActions = context.GetAllGateActions();
            gateActions.ForEach(gateAction => gateAction());
        }

        private void OnResult(object? result)
        {
            List<Action<object?>> resultActions = context.GetAllCompletionActions();
            resultActions.ForEach(resultAction => resultAction(result));
        }
    }
}
