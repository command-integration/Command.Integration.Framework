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

using Command.Integration.Core.Time;
using PhoneCallSample.PhoneSubscription;
using PhoneCallSample.Protocol;

namespace PhoneCallSample.PhoneCall.Implementation
{
    internal class CallHandler
        : ICallHandler
    {
        public void Connect(ICallServiceContext context)
        {
            var state = context.GetPhoneCaleState();
            ICommandClock clock = context.GetClock();
            state.CallStart = clock.GetTime();
            context.SetPhoneCaleState(state);
        }

        public void Dial(ICallServiceContext context, string callee)
        {
            var state = new PhoneCallState() { Callee = callee };
            context.SetPhoneCaleState(state);
        }

        public void HangUp(ICallServiceContext context)
        {
            var state = context.GetPhoneCaleState();
            ISubscription subscription = context.GetPhoneSubscription();
            var callData = new CallData(
                state.Callee,
                (state.CallEnd - state.CallStart).TotalMinutes);
            subscription.Log(callData);
            state.CallData = callData;
            context.SetPhoneCaleState(state);

        }

        public void Mute(ICallServiceContext context)
        {
            var state = context.GetPhoneCaleState();
            state.IsMute = true;
            context.SetPhoneCaleState(state);
        }

        public void SetVolume(ICallServiceContext context, int volume)
        {
            var state = context.GetPhoneCaleState();
            state.Volume = volume;
            context.SetPhoneCaleState(state);
        }

        public void Unmute(ICallServiceContext context)
        {
            var state = context.GetPhoneCaleState();
            state.IsMute = false;
            context.SetPhoneCaleState(state);
        }
    }
}
