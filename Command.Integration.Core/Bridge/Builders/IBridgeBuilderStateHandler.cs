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

namespace Command.Integration.Core.Bridge.Builder
{
    // would be used for the terminal state builder

    // used to build terminal states
    public  interface IBridgeBuilderStateHandler
    {
        void OnActivate(IBridgeBuilderContext context, Type stateType);
        void OnDeactivate(IBridgeBuilderContext context, Type stateType);
        void OnEntry(IBridgeBuilderContext context, Type stateType);
        void OnEntryWP(IBridgeBuilderContext context, Type stateType);
        void SubstateOf(IBridgeBuilderContext context, Type stateType, Type masterType);
        void OnExit(IBridgeBuilderContext context, Type stateType);
        void OnExitWP(IBridgeBuilderContext context, Type stateType);
        void OnEntryFrom(IBridgeBuilderContext context,
            Type stateType, MethodCallExpression methodCall);
        void OnEntryFromWP(IBridgeBuilderContext context,
            Type stateType, MethodCallExpression methodCall);
        void Permit(
            IBridgeBuilderContext context, 
            MethodCallExpression transition);
    }
}
