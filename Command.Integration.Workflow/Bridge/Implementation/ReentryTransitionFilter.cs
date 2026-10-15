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
using Command.Integration.Core.DTO;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class ReentryTransitionFilter(IServiceBridgeContext context)
        : IReentryTransitionFilter
    {
        public void OnActivate()
        {
            context.GetOnActivate().Handle();
        }

        public void OnDeactivate()
        {
            context.GetOnDeactivate().Handle();
        }

        public void OnEntry()
        {
            if (!IsReentryInProgress) 
            { 
                context.GetOnEntry().Handle();
            }
        }

        public void OnEntryFrom(MachineTransition transition)
        {
            if (!IsReentryInProgress)
            {
                context.GetOnEntryFrom().Handle(transition);
            }
        }

        public void OnExit()
        {
            if (!IsReentryInProgress)
            {
                context.GetOnExit().Handle();
            }
        }

        public void OnTransitionCompleted(MachineTransition transition)
        {
            if (!IsReentryInProgress)
            {
                context.GetOnTransitionCompleted().Handle(transition);
            }
            else
            {
                context.GetOnInternal().Handle(transition);
            }
        }

        public void OnTransitioned(MachineTransition transition)
        {
            if (!IsReentryInProgress)
            {
                context.GetOnTransitioned().Handle(transition);
            }
        }

        public void StartTransition()
        {
            var transition = context.GetCurrentTransition();
            var triggerInverseMap = context
                .GetResource<Func<string, MethodCallExpression>>();
            var methodCall = triggerInverseMap(transition);
            context.SetReentryFlag(methodCall.Method.ReturnType
                == methodCall.Object!.Type);
        }

        private bool IsReentryInProgress => context.GetReentryFlag();
    }
}
