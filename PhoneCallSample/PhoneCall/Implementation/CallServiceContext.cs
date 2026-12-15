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
using Command.Integration.Core.Time;
using PhoneCallSample.PhoneSubscription;

namespace PhoneCallSample.PhoneCall.Implementation
{
    internal class CallServiceContext(
        IContext context,
        ICallHandler handler,
        IEnvironmentContext environmentContext)
        : ICallServiceContext
    {
        public ICallbackCoordinator GetCallbackCoordinator()
        {
            return environmentContext.GetModule<ICallbackCoordinator>();
        }

        public ICommandClock GetClock()
        {
            return environmentContext.GetModule<ICommandClock>();
        }

        public ICallHandler GetHandler()
        {
            return handler;
        }

        public PhoneCallState GetPhoneCaleState()
        {
            if (context.HasStorage<PhoneCallState>())
            {
                return context.Current<PhoneCallState>()!;
            }
            throw new InvalidOperationException($"No {nameof(PhoneCallState)} is found. Make sure Phone is dialed.");
        }

        public ISubscription GetPhoneSubscription()
        {
            return environmentContext.GetModule<ISubscription>();
        }

        public void SetPhoneCaleState(PhoneCallState state)
        {
            if (context.HasStorage<PhoneCallState>())
            {
                context.Write<Type, PhoneCallState>(state);
            } else
            {
                context.Store(_ => typeof(ICallService), state);
            }
        }
    }
}
