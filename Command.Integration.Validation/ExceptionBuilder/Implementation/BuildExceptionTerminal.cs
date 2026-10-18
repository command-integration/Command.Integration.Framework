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
using System.Reflection;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    public class BuildExceptionTerminal(IExceptionBuilderContext context)
        : IServiceBridgeTerminal
    {
        public void Build()
        {
        }
        public TTerminal Build<TTerminal>()
            where TTerminal : class
        {
            var handler = context.GetBuildHandler();
            var scopeFactory = context.GetScopeFactory();
            if (typeof(TTerminal) == typeof(Func<MethodInfo, object?[], Exception>))
            {
                return handler.Build(context,scopeFactory) as TTerminal 
                    ?? throw new NotSupportedException();

            }
            throw new NotSupportedException();
        }

        public TValue Create<TValue>() where TValue : struct
        {
            throw new NotSupportedException();
        }
    }
}
