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

namespace Command.Integration.Core.Extensions
{
    public static class TypeExtensions
    {

        public static string ToPath<TData, TParameter>(this Expression<Func<TData, TParameter>> lambda)
        {
            return new PathVisitor(lambda).Path;
        }
        public static string GetFullName(this Type type)
        {
            return _GetFullName(type);
        }
        private static string _GetFullName(Type type)
        {
            string genericArguments = string.Empty;
            if (type.IsGenericType)
            {
                var list = type.GetGenericArguments()
                    .Select(a => _GetFullName(a));
                genericArguments = $"<{string.Join(",", list)}>";
            }
            return $"{type.Namespace}.{SanitizeName(type.Name)}{genericArguments}";

        }

        private static string SanitizeName(string name)
        {
            var apostropheIndex = name.LastIndexOf('`');
            if (apostropheIndex == -1)
                return name;
            return name[..apostropheIndex];
        }
    }
}
