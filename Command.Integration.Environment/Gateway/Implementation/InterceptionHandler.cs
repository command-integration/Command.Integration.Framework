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
using Command.Integration.Core.DTO;
using System.Linq.Expressions;

namespace Command.Integration.Environment.Gateway.Implementation
{
    internal class InterceptionHandler
        : IInterceptionHandler
    {
        public AggregateOutcome Execute(
            IInterceptionGatewayContext context, 
            MethodCallExpression methodCall, 
            object?[] arguments)
        {
            var nameService = context.GetNameService();
            var sequenceState =  context.GetInterceptionSequence();
            bool shouldProceed = true;
            bool anyGateAction = false;
            bool anyOnTargetCompleted = false;
            bool stateChanged = false;
            foreach(var interceptionActionState in sequenceState)
            {
                IInterceptionAction action = context.GetInterceptionAction(
                    interceptionActionState.InterceptionActionType);
                var outcome = action.Execute(methodCall.Method, arguments);
                shouldProceed &= outcome.ShouldProceed;
                if (outcome.GateAction != null)
                {
                    anyGateAction = true;
                    if(interceptionActionState.GateAction == null)
                    {
                        interceptionActionState.GateAction = outcome.GateAction;
                        stateChanged = true;
                    }
                }
                if(outcome.OnTargetCompleted != null)
                {
                    anyOnTargetCompleted = true;
                    if (interceptionActionState.OnTargetCompleted == null)
                    {
                        interceptionActionState.OnTargetCompleted 
                            = outcome.OnTargetCompleted;
                        stateChanged = true;
                    }
                }
            }
            if (stateChanged)
            {
                context.UpdateExecutionSequence(sequenceState);
            }
            return new AggregateOutcome(shouldProceed,anyGateAction,anyOnTargetCompleted);
        }
    }
}
