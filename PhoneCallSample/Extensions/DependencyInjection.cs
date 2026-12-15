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

using Command.Integration.Core.Bridge;
using Command.Integration.Environment.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PhoneCallSample.PhoneCall;
using PhoneCallSample.PhoneCall.Implementation;
using PhoneCallSample.PhoneSubscription;
using PhoneCallSample.PhoneSubscription.Implementation;

namespace PhoneCallSample.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPhoneCallDemoServices(this IServiceCollection services)
        {
            return services
                // bridge service
                .AddSingleton<CallService>()
                .AddSingleton<ICallService>(sp => sp.GetRequiredService<CallService>())
                .AddKeyedSingleton<IServiceBridgeTerminal>(
                    ConfigurationConstants.PHONE_CALL,
                    (sp, _) => sp.GetRequiredService<CallService>())
                .AddTransient<ICallServiceContext, CallServiceContext>()
                .AddTransient<ICallHandler, CallHandler>()

                // subscription service
                .AddSingleton<ISubscription, Subscription>()
                .AddTransient<ISubscriptionContext, SubscriptionContext>()
                .AddTransient<ISubscriptionLogHandler, SubscriptionLogHandler>();
        }
    }
}
