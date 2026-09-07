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

using Castle.DynamicProxy;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Command;
using Command.Integration.Core.Interceptor;
using Command.Integration.Core.Store;
using System.Reflection;

namespace Command.Integration.Core.Wrap.Implementation
{
    /// <summary>
    /// Wrappers that require only a reflection based configurator are simple.
    /// The client is expected to use the wrapper inside the implementation of
    /// the service
    /// </summary>
    internal class SimpleWrapper<TService>
        : IServiceWrapper<TService>
        where TService : class
    {


        public void Configure()
        {
            ExtractProperties();
        }
    }
}
