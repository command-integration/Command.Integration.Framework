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
using Command.Integration.Core.Time;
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
            // assemble a timestamped  FSMInput and push to the input sequence queue
            ICommandClock clock = context.GetCommandClock();
            var timeStamp = clock.GetTime();
            var currentState = context.GetCurrentState();
            MethodCallExpression currentTransition = context.GetCurrentTransition();

            // 4.   now we can  create an FSMInput record
            var fsmInput = new FSMInput(
                timeStamp,
                currentState, // the state on which this method has been called
                currentTransition, // the MethodCallExpression name representing the method
                arguments);

            // 5.   obtain an FSMInput data channel to store the captured data
            var fsmInputChannel = context.GetChannel();
            fsmInputChannel.Produce(fsmInput, nameof(IClientBridge));
        }

        public bool DetermineIfLastState(IClientBridgeContext context)
        {
            var fsmInputChannel = context.GetChannel();
            int maximumSequenceLength = context.GetMaximumSequenceLength();
            bool sequenceCompleted = fsmInputChannel.Count >= maximumSequenceLength;
            return sequenceCompleted;
        }
    }
}
