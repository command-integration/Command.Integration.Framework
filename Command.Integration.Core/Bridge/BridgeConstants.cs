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

namespace Command.Integration.Core.Bridge
{
    public static class BridgeConstants
    {
        public const string WORKFLOW_CONFIGURATION_DATA = "workflow-configuration-data";
        public const string REQUIRED_EVENT = "RequiredEvent";
        public const string MODULE_NAME = "ModuleName";
        public const string START_STATE = "StartState";
        public const string GLOBAL_GUARD = "GlobalGuard";
        internal const string MAXIMUM_SEQUENCE_LENGTH = "MaximumSequenceLength";

        public const int STATELESS_TRANSITION_CYCLE_LENGTH = 3;
    }
}