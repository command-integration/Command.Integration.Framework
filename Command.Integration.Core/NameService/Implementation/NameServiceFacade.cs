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

using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.NameService.Implementation
{
    internal class NameServiceFacade(INameStoreContext context) 
        : INameService
    {
        public string CreateName(Type type)
        {
            var creator = context.GetTypeNameCreator();
            return creator.CreateTypeName(context, type);
        }

        public string CreateName(MethodCallExpression methodCall)
        {
            var callNameCreator = context.GetMethodCallNameCreator();
            return callNameCreator.CreateMethodCallName(context, methodCall);
        }

        public string CreateArgumentPermutationClassName(MethodInfo method)
        {
            var typeNameCreator = context.GetTypeNameCreator();
            return typeNameCreator.CreateMethodCallCaptureName(context, method);
        }

        public string CreateName(MethodInfo method)
        {
            var methodNameCreator  = context.GetMethodNameCreator();
            return methodNameCreator.CreateMethodName(context, method);
        }
    }
}
