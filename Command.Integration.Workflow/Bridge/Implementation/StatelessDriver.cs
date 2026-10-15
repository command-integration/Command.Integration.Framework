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

using Stateless;
using System.Linq.Expressions;

namespace Command.Integration.Workflow.Bridge.Implementation
{
    internal class StatelessDriver
        : IStatelessDriver
    {
        public bool CanFire(IServiceBridgeContext context, string trigger)
        {
            var machine = context.GetResource<StateMachine<string, string>>();
            var state = machine!.State;
            context.SetCurrentState(machine!.State);
            return machine!.CanFire(trigger);
        }

        public string GetCurrentState(IServiceBridgeContext context)
        {
            var machine = context.GetResource<StateMachine<string, string>>();
            return machine!.State;
        }

        public void Trigger(IServiceBridgeContext context, string trigger)
        {
            var machine = context.GetResource<StateMachine<string, string>>();
            var triggerInverseMap = context.GetResource<
                Func<string, MethodCallExpression>>();
            var methodCall = triggerInverseMap!(trigger);

            // set the undergoing transition for transition and subsequent
            // steady state events
            context.SetCurrentTransition(trigger);

            // notify filter that a transition is about to begin
            IReentryTransitionFilter filter = context.GetReentryTransitionFilter();
            filter.StartTransition();

            // fire
            machine!.Fire(trigger);
        }
    }
}
