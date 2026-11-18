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
using Command.Integration.Core.Bridge.ClientBridge;
using Command.Integration.Core.Bridge.ClientBridge.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.Configuration;
using Command.Integration.Validation.ExceptionalConditions.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Testing.Shared.BridgeTests
{
    public class BridgeWithNoLoadScenario
    {
        private IServiceProvider? _provider;
        public void Initialize(IServiceProvider Provider)
        {
            _provider = Provider;
            var bridgeBuilder = Provider.GetRequiredService<IBridgeBuilder>();
            bridgeBuilder.CreateModule("BridgeWithNoLoad")
                .Create<IValidation>(Core.DTO.DiscoveryOption.Complete, 100);
        }

        public void Execute()
        {
            using (var scope = _provider!.CreateScope())
            {
                var scopeProvider = scope.ServiceProvider;
                var clientBridge = scopeProvider.GetRequiredService<IClientBridge>();
                clientBridge.Start<IValidation>()
                    .On(typeof(IBridgeBuilder).GetMethod(nameof(IBridgeBuilder.SetMaximumSequenceLength))!)
                    .ForParameter("maximumSequenceLength")
                    .Not()
                    .ThrowWhen(typeof(GreaterThan<,>))
                    .Build();
            }
        }
    }
}
