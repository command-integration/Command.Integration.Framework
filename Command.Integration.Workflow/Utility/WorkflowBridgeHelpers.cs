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

using Command.Integration.Core.DTO;
using Command.Integration.Workflow.DTO;

namespace Command.Integration.Workflow.Utility
{
    public class WorkflowBridgeHelpers
    {
        public static TransitionType ComputeTransitionType(
            TriggerConfigurationData transition)
        {
            var methodCall = transition.Trigger;
            var state = methodCall.Object!.Type;
            var destination = methodCall.Method.ReturnType;
            var transitionType = (state == destination)
                ? TransitionType.Internal : TransitionType.Regular;
            if (transition.Guard != null)
            {
                transitionType |= TransitionType.Guarded;
            }
            return transitionType;
        }
    }
}
