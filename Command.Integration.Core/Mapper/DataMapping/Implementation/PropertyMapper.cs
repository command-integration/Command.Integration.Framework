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

using Command.Integration.Core.Context;
using Command.Integration.Core.Utility;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Mapper.DataMapping.Implementation
{
    internal class PropertyMapper
        : IPropertyMap
    {

        public IPropertyMap Match<TTarget, TSource, TProperty>(
            Expression<Func<TTarget, TProperty>> targetSelector,
            Expression<Func<TSource, TProperty>> sourceSelector)
        {
            if (_constructor == null)
            {
                _constructor = typeof(TTarget).GetConstructors()
                     .OrderByDescending(c => c.GetParameters().Length)
                     .FirstOrDefault();

                //ErrorManagementExtension.Create()
                //    .When(() => _constructor == null)
                //    .Notify(ERRORS.DOESNOT_CONTAIN, typeof(TTarget).GetFullName(),
                //        "constructor.")
                //    .Throw<InvalidOperationException>();
            }

            ExpressionTreeHelpers.ExtractPropertyInfo(targetSelector, out PropertyInfo? targetProperty);
            ExpressionTreeHelpers.ExtractPropertyInfo(sourceSelector, out PropertyInfo? sourceProperty);

            //ErrorManagementExtension.Create()
            //    .When(() => targetProperty == null)
            //    .Notify(ERRORS.SHOULD_BE_OF_TYPE, "selected target",
            //        $"member of {typeof(TTarget).GetFullName()}",
            //        $"{nameof(MemberExpression)}")
            //    .When(() => sourceProperty == null)
            //    .Notify(ERRORS.SHOULD_BE_OF_TYPE, "selected source",
            //        $"member of {typeof(TSource).GetFullName()}",
            //        $"{nameof(MemberExpression)}")
            //    .Throw<ArgumentException>();
            _mappings.Add(targetProperty!.Name, sourceProperty!);

            return context.GetPropertyMap();
        }

    }
}
