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
using System.Reflection;

namespace Command.Integration.Core.NameService.Implementation
{
    internal class TypeFingerprintCreator :
        ITypeNameCreator
    {
        public string CreateMethodCallCaptureName(INameStoreContext context, MethodInfo method)
        {
            //using types assembly qualified name to distinguish a type
            //from any other
            return NameServiceHelpers.GetRecordName(method);
        }

        public string CreateTypeName(INameStoreContext context, Type type)
        {
            //using types assembly qualified name to distinguish a type
            //from any other
            var typeFingureprintHash = NameServiceHelpers.GetFingerPrintHash(
                [type.AssemblyQualifiedName ?? type.Name]);
            return $"{type.Name}_{typeFingureprintHash[..16]}";
        }
    }
}
