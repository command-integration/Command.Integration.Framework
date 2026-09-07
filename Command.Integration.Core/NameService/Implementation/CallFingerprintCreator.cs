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

using ErrorManagement;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Command.Integration.Core.Utility;
using Command.Integration.Core.NameService;

namespace Command.Integration.Core.NameService.Implementation
{
    internal class CallFingerPrintCreator :
        IMethodCallNameCreator
    {
        public string CreateMethodCallName(INameStoreContext context, MethodCallExpression methodCall)
        {
            // we are not concerned with calls to static methods
            ErrorManagementExtension.Create()
                .When(() => methodCall.Object == null)
                .Notify(ERRORS.NOT_SUPPORTED,
                    $"{methodCall.Method.Name} which is a static method")
                .Throw<ArgumentException>();

            // distinguish on which instance the method is called (more specific
            // than method.DeclaringType)
            var instanceType = methodCall.Object!.Type;
            string[] instanceNameParts = [instanceType.AssemblyQualifiedName ?? instanceType.Name];


            // method signature distinguishing overloads
            var methodParameters = NameServiceHelpers.GetArgumentList(methodCall.Method);

            // closed generic arguments (more specific than open
            var genericArguments = NameServiceHelpers.GetGenericArguments(methodCall.Method);

            // since the compiler doesn't distinguish two methods only by their
            // return type we shall skip it.
            // concat the above to define the overall method fingureprint
            IEnumerable<string> methodFingerprint = [
                ..instanceNameParts, ..methodParameters, ..genericArguments];

            string methodFingureprintHash = NameServiceHelpers.GetFingerPrintHash(
                [..methodFingerprint.Order()]);

            //using 16 byte hash for the method signature
            return $"{methodCall.Method.Name}_{methodFingureprintHash[..16]}";

        }
    }
}
