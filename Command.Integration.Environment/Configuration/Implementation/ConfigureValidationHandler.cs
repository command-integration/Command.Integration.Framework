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
using Command.Integration.Core.Bridge.Callback;
using ErrorManagement.ExceptionalConditions.Implementation;
using System.Linq.Expressions;

namespace Command.Integration.Environment.Configuration.Implementation
{
    internal class ConfigureValidationHandler
        : IConfigureValidationHandler
    {
        public void Configure(IEnvironmentConfigurationContext context)
        {
            ConfigureBridgeBuilder(context);
            ConfigureBridgeTriggerBuilder(context);
            ConfigureCallbackCoordinator(context);
            ValidationConfiguration.InitializeValidation<IBridgeBuilder>(context.GetServiceProvider());
        }

        private void ConfigureBridgeBuilder(IEnvironmentConfigurationContext context) 
        {
            var methodName = nameof(IBridgeBuilder.SetMaximumSequenceLength);
            if (!ValidationConfiguration.HasDescriptor(typeof(IBridgeBuilder), methodName))
            {
                ValidationConfiguration.AddValidation<IBridgeBuilder>(
                    methodName,
                    t => t.ForParameter("maximumSequenceLength")
                        .WithArgument(typeof(int), 0)
                        .ThrowWhen(typeof(GreaterThan<,>))
                        .Build()
                    );
            }
        }

        private void ConfigureBridgeTriggerBuilder(IEnvironmentConfigurationContext context)
        {
            var methodName = nameof(IBridgeTriggerBuilder.If);
            if (!ValidationConfiguration.HasDescriptor(typeof(IBridgeTriggerBuilder), methodName))
            {
                ValidationConfiguration.AddValidation<IBridgeTriggerBuilder>(
                    methodName,
                    t => t.ForParameter("methodCall")
                        .WithArgument(typeof(MethodCallExpression), null)
                        .Not()
                        .ThrowWhen(typeof(Equal<,>))
                        .And()
                        .ForParameter("guard")
                        .WithArgument(typeof(Func<bool>), null)
                        .Not()
                        .ThrowWhen(typeof(Equal<,>))
                        .Build()
                );
            }
        }

        private void ConfigureCallbackCoordinator(IEnvironmentConfigurationContext context)
        {
            var method = typeof(ICallbackCoordinator).GetMethods()
                .Where(m => m.Name == nameof(ICallbackCoordinator.Subscribe)
                    && m.IsGenericMethod
                    && m.GetGenericArguments().Length == 4)
                .First();
            if (!ValidationConfiguration.HasDescriptor(typeof(ICallbackCoordinator), method))
            {
                ValidationConfiguration.AddValidation<ICallbackCoordinator>(
                    method,
                    t => t.Coherent()
                        .WithArgument(
                            (object?[] data) =>
                            {
                                var routingMethod = data[3];
                                var route = data[4];
                                return !(routingMethod is null ^ route is null);
                            },
                            ["routingMethod", "route"])
                        .ThrowWhen(typeof(Coherent<>))
                        .Build()
                 );
            }
        }
    }
}
