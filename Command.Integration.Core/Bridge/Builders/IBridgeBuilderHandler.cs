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

using Command.Integration.Core.Bridge.Builder;

namespace Command.Integration.Core.Bridge.Builders
{
    public interface IBridgeBuilderHandler
    {
        void OnTransitioned(IBridgeBuilderContext context);
        
        void OnTransitionCompleted(IBridgeBuilderContext context);

        void CreateStartState(IBridgeBuilderContext context, Type stateType);
        void AddNonTerminal(IBridgeBuilderContext context, Type stateType);

        void AddTerminal(IBridgeBuilderContext context, Type stateType);
        void SetMaximumSequenceLength(IBridgeBuilderContext context, int maximumSequenceLength);
    }
}
