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


using Command.Integration.StateMachine.FiniteStateMachine;
using Command.Integration.StateMachine.FiniteStateMachine.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.StateMachine.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddStateMachineServices(this IServiceCollection services) 
        {
            services.AddSingleton<Machine>();
            services.AddSingleton<IStateMachine>(sp=>sp.GetRequiredService<Machine>());
            services.AddSingleton<IStateEventRouter>(sp=>sp.GetRequiredService<Machine>());
            services.AddSingleton<IStateMachineContext, StateMachineContext>();
            services.AddTransient<IMachineStateHandler, MachineStateHandler>();
            services.AddTransient<ITransitionHandler, TransitionHandler>();
            return services;
        }       
    }
}
