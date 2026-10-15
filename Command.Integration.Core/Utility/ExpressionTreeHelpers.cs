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

namespace Command.Integration.Core.Utility
{
    internal static class ExpressionTreeHelpers
    {

        public static bool ExtractPropertyInfo<TData, TProperty>(
            Expression<Func<TData, TProperty>> propertySelector,
            out PropertyInfo? property)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => propertySelector == null)
            //    .Notify(ERRORS.IS_REQUIRED, nameof(propertySelector))
            //    .Throw<ArgumentException>();

            var body = propertySelector.Body;
            if (body is UnaryExpression unary)
            {
                body = unary.Operand;
            }
            if (body is MemberExpression member)
            {

                //ErrorManagementExtension.Create()
                //    .When(() => member.Member.MemberType
                //        != MemberTypes.Property)
                //    .Notify(ERRORS.SHOULD_BE_OF_TYPE,
                //        "The selected member",
                //        member.Member.Name, "Property")
                //    .Throw<ArgumentException>();
                property = (PropertyInfo)member.Member;
                return true;
            }
            property = null;
            return false;
        }
    }
}