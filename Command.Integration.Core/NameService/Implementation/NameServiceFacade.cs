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

using Command.Integration.Core.Utility;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.NameService.Implementation
{
    internal class NameServiceFacade() 
        : INameService
    {
        public string CreateName(Type type)
        {
            var typeFingerprintHash = NameServiceHelpers.GetFingerPrintHash(
                [type.AssemblyQualifiedName ?? type.Name]);
            return $"{type.Name}_{typeFingerprintHash[..16]}";
        }

        public string CreateName(MethodCallExpression methodCall)
        {
            // we are not concerned with calls to static methods
            if (methodCall.Object == null)
            {
                throw new NotSupportedException(
                    $"{methodCall.Method.Name} which is a static method");
            }
            // distinguish on which instance the method is called (more specific
            //than method.DeclaringType)
            var instanceType = methodCall.Object!.Type;
            string[] instanceNameParts = [instanceType.AssemblyQualifiedName ?? instanceType.Name];

            // method signature distinguishing overloads
            var methodParameters = NameServiceHelpers.GetArgumentList(methodCall.Method);

            // closed generic arguments (more specific than open
            var genericArguments = NameServiceHelpers.GetGenericArguments(methodCall.Method);

            // since the compiler doesn't distinguish two methods only by their
            // return type we shall skip it.
            // concat the above to define the overall method fingerprint
            IEnumerable<string> methodFingerprint = [
                ..instanceNameParts, ..methodParameters, ..genericArguments];

            string methodFingerprintHash = NameServiceHelpers.GetFingerPrintHash(
                [.. methodFingerprint.Order()]);

            //using 16 byte hash for the method signature
            return $"{methodCall.Method.Name}_{methodFingerprintHash[..16]}";
        }

        public string CreateArgumentPermutationClassName(MethodInfo method)
        {
            return NameServiceHelpers.GetRecordName(method);
        }

        public string CreateName(MethodInfo method)
        {
            // the compiler never permits methods that only differ by their return type
            var genericArguments = NameServiceHelpers.GetGenericArguments(method);
            var methodParameters = NameServiceHelpers.GetArgumentList(method);

            // construct method fingerprint
            IEnumerable<string> methodFingerprint = [
                ..genericArguments, ..methodParameters];

            string methodFingerprintHash = NameServiceHelpers.GetFingerPrintHash(
                methodFingerprint.Order());

            return $"{method.Name}_{methodFingerprintHash[..16]}";
        }

        public string CreateName(Type startState, Type[] nonTerminals)
        {
            IEnumerable<string> protocolFingerprint = ((Type[])
                [startState,..nonTerminals]).Select(t=>t.Namespace!).Order();
            string protocolFingerprintHash = NameServiceHelpers.GetFingerPrintHash(
                protocolFingerprint);
            return $"{startState.Name}_{protocolFingerprintHash[..16]}";
        }
    }
}
