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

using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class InputSequenceHandler
        : IInputSequenceHandler
    {
        public void HandleInput(
            IClientBridgeContext context, 
            MethodInfo method, 
            object?[] arguments)
        {
            // 1.   capture the payload associted with the transition
            IDataStoreService dataService = context.GetDataStoreService();
            var capturedData = dataService.CaptureMethodCallData(method,arguments);

            // assemble a timestamped  FSMInput and push to the input sequence queue
            ICommandClock clock = context.GetCommandClock();
            var timeStamp = clock.GetTime();
            var stateMap = context.GetStateMap();
            Func<MethodCallExpression,string> transitionMap = context.GetTransitionMap();
            var currentState = context.GetCurrentState();
            string stateName = stateMap(currentState);
            MethodCallExpression currentTransition = context.GetCurrentTransition();
            string transitionName = transitionMap(currentTransition);

            // 4.   now we can  create an FSMInput record
            var fsmInput = new FSMInput(
                timeStamp,
                stateName, // the state on which this method has been called
                transitionName, // the MethodCallExpression name representing the method
                capturedData);

            // 5.   obtain an FSMInput data channel to store the captured data
            var fsmInputChannel = context.GetChannel<FSMInput>()!;
            fsmInputChannel.Produce(fsmInput, nameof(IClientBridge));
        }

        public bool DetermineIfLastState(IClientBridgeContext context)
        {
            IDataStoreService dataService = context.GetDataStoreService();
            var fsmInputChannel = context.GetChannel<FSMInput>()!;
            int maximumSequenceLength = context.GetMaximumSequenceLength();
            bool sequenceCompleted = fsmInputChannel.Count >= maximumSequenceLength;
            return sequenceCompleted;
        }
    }
}
