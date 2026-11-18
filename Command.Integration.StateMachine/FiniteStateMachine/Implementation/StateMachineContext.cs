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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Context;
using Command.Integration.StateMachine.DTO;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.StateMachine.FiniteStateMachine.Implementation
{
    internal class StateMachineContext(
        IServiceProvider provider,
        IContext context,
        IEnvironmentContext environmentContext)
        : IStateMachineContext
    {
        public ICallbackCoordinatorInternal GetCallbackCoordinator()
        {
            return environmentContext.GetModule<ICallbackCoordinatorInternal>();
        }

        public StateMachineData? GetMachineData()
        {
            if (context.HasStorage<StateMachineData>())
            {
                return context.Current<StateMachineData>();
            }
            return null;
        }

        public IMachineStateHandler GetMachineSettingsHandler()
        {
            return provider.GetRequiredService<IMachineStateHandler>();
        }

        public IStateEventRouter GetStateEventRouter()
        {
            return provider.GetRequiredService<IStateEventRouter>();
        }

        public ITransitionHandler GetTransitionHandler()
        {
            return provider.GetRequiredService<ITransitionHandler>();
        }

        public void SetMachineData(StateMachineData data)
        {
            if(context.HasStorage<StateMachineData>())
            {
                context.Write<Type,StateMachineData>(data);
            }
            else
            {
                context.Store<Type, StateMachineData>(
                    _ => typeof(IStateMachine), data);
            }
        }
    }
}
