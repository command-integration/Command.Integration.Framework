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

using System.Linq.Expressions;

namespace Command.Integration.Core.DTO
{
    public record WorkflowConfigurationData(
        Type StartState,
        Type[] NonTerminalStates,
        Type[] TerminalStates,
        MethodCallExpression[] Triggers,
        StateConfigurationData[] StateConfigurations,
        TriggerConfigurationData[] TriggerConfigurations,
        bool OnTransitioned = false,
        bool OnTransitionCompleted = false
    ): ConfigurationSetting;

    // applicable to both terminal and non-terminal states
    public record StateConfigurationData(
        Type State,

        // only relevant for non-terminal states. 
        MethodCallExpression[] Triggers,

        //triggered only when state is entered through specifc transition
        MethodCallExpression[] OnEntryFrom,
        MethodCallExpression[] OnEntryFromWP,

        Type? SubstateOf = null,

        // events emitted in response to operations (activate,deactivate)
        // performed when this state is current
        bool OnActivate = false,
        bool OnDeactivate = false,
        bool OnEntry = false,
        bool OnExit = false,

        // events with transition payload
        bool OnEntryWP = false,
        bool OnExitWP = false
    );

    // a generalization of MethodCallExpression and
    // its dynamic version Func<TInterface, Delegate, MethodCallExpression>
    public record TriggerConfigurationData(
        MethodCallExpression Trigger,
        Func<bool>? Guard = null,
        Func<object[],bool>? GuardWP = null,
        bool OnTransition = false,
        bool OnTransitionWP = false
    );
}
