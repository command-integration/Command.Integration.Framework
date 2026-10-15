using Command.Integration.Core.Extensions;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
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

namespace Command.Integration.Core.Utility
{
    public static class NameServiceHelpers
    {

        public static string StripePostfix(string name)
        {
            var bracketIndex = name.IndexOf('`');
            if (bracketIndex == -1)
            {
                return name.ToPascalCase();
            }
            return name[0..bracketIndex].ToPascalCase();
        }

        public static IEnumerable<string> GetArgumentList(MethodInfo method)
        {
            //using assembly qualified names for parameter types
            return method.GetParameters().Select(
                p => p.ParameterType.AssemblyQualifiedName ?? p.ParameterType.ToString());
        }

        public static string GetFingerPrintHash(IEnumerable<string> parts)
        {
            // assemble fingerprint from its parts
            string fingerPrint = string.Join("|", parts);

            //hash the fingerprint
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(fingerPrint));
            return Convert.ToHexString(bytes);
        }

        public static IEnumerable<string> GetGenericArguments(MethodInfo method)
        {
            if (!method.IsGenericMethod)
            {
                return [];
            }

            return method.GetGenericArguments().Select(
                a => a.AssemblyQualifiedName ?? a.Name);
        }

        public static string GetRecordName(MethodInfo method)
        {
            // 1. encode method payload permutation equivalence signature
            //    string of the argument types
            var parameters = method.GetParameters();
            if (parameters.Length == 0)
            {
                return "Record_Empty";
            }

            // methods differ by their parameters (name,type and position)
            var paramSignatures = parameters.Select(
                p =>
                {
                    var pType = p.ParameterType.AssemblyQualifiedName ?? p.ParameterType.ToString();
                    var pName = p.Name;
                    var position = p.Position;
                    return $"{pType}{pName}{position}";
                });

            string strictDataStructureFingerPrint = string.Join("|", paramSignatures);

            // 2. Hash the fingerprint to get a compact, fixed-length string 
            // safe for identifiers
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(strictDataStructureFingerPrint));

            // Take the firs 16 characters of the hex hash(64-bit space, unlikely for disinct
            // argument lists to collide
            string structuralHash = Convert.ToHexString(bytes)
                .Substring(0, 16);

            return $"Record_ArgShape_{structuralHash}";
        }

    }
}