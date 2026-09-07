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

using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;
using System.Reflection;

namespace Command.Integration.Core.Bridge.ClientBridge.Implementation
{
    internal class InputSequenceHandler
        : IInputSequenceHandler
    {
        public void HandleInput(
            IClientBridgeContext context, 
            string stateName, 
            string transitionName, 
            MethodInfo method, 
            object?[] arguments)
        {
            // 1.   acquiring the data store service to get the method call captured
            //      in the appropriate record, which it would push to a data channel
            IDataStoreService dataService = context.GetDataStoreService();
            dataService.CaptureMethodCall(method,arguments);

            // 2.    consume the data from the channel the data service uses to store
            //      the captured data
            IDataChannel captureChannel = dataService.GetChannel(method)!;
            object? capturedData = captureChannel.ConsumeDelegate(nameof(IClientBridge));

            // 3.   use the command clock to make a time stamp
            ICommandClock clock = context.GetCommandClock();
            var timeStamp = clock.GetTime();

            // 4.   now we can  creat an FSMInpout record
            var fsmInput = new FSMInput(
                timeStamp,
                stateName, // the state on which this method has been called
                transitionName, // the MethodCallExpression name representing the method
                capturedData);

            // 5.   aquire an FSMInput data channel to store the captured data
            var fsmInputChannel = dataService.GetChannel<FSMInput>()!;
            fsmInputChannel.Produce(fsmInput, nameof(IClientBridge));
        }

        public bool IsLastInput(IClientBridgeContext context, int maximumSequenceLength)
        {
            IDataStoreService dataService = context.GetDataStoreService();
            var fsmInputChannel = dataService.GetChannel<FSMInput>()!;
            return fsmInputChannel.Count >= maximumSequenceLength;
        }
    }
}
