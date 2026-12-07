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
using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class OnWithArgumentHandler
        : IOnWithArgumentHandler
    {
        public void Argument(IExceptionBuilderContext context, object? comparisonValue)
        {
            var argumentBuilderModule = context.GetArgumentBuilder();
            argumentBuilderModule.Argument(comparisonValue);
        }

        public void Argument(IExceptionBuilderContext context, 
            Type sourceModuleType, MethodInfo comparisonValueMethod)
        {
            var argumentBuilderModule = context.GetArgumentBuilder();
            argumentBuilderModule.Argument(sourceModuleType, comparisonValueMethod);
        }

        public void Argument(IExceptionBuilderContext context, 
            Type sourceModuleType, MethodInfo predicate, string[] parameterNames)
        {
            var argumentBuilderModule = context.GetArgumentBuilder();
            argumentBuilderModule.Argument(sourceModuleType, predicate, parameterNames);
        }
    }
}
