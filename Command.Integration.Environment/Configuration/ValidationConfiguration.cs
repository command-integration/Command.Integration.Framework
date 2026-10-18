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
using Command.Integration.Core.Exceptions;
using Command.Integration.Environment.Validation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Environment.Configuration
{
    public record ValidationConfigurationData(
        Type ModuleType,
        MethodInfo Method,
        Func<ITarget, Func<MethodInfo, object?[], Exception>> RuleDescriptor);

    public static class ValidationConfiguration
    {
        private static readonly List<ValidationConfigurationData> _descriptors = [];
        /*
            typeof(ICallbackCoordinator),
            typeof(ICallbackCoordinatorInternal),
            typeof(IClientBridge),
            typeof(IServiceBridge),
            typeof(IServiceBridgeTerminal),
            typeof(IBuilder),
            typeof(IConfigurable),
            typeof(IConfigurationContext),
            typeof(IConfigurator<>),
            typeof(IContext),
            typeof(IDataChannel<>),
            typeof(IDataStoreService),
            typeof(IValidationRule),
            typeof(INameService),
            typeof(IPurposeProxyGenerator)
        ];
        */
    }
}
