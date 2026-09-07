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
using ErrorManagement;
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Core.Mapper.DataMapping.Implementation
{
    public class MappingManager(IMappingContext context)
        : IPropertyMap, IMappingManager
    {
        private readonly Dictionary<string, PropertyInfo> _mappings = [];
        private ConstructorInfo? _constructor; 
        public object Map(object source, Type targetType)
        {
            var handler = context.GetMappingHandler();
            return handler.Map(source, targetType);
        }

        public TTarget Map<TSource, TTarget>(TSource source)
        {
            ErrorManagementExtension.Create()
                .When(() => _constructor == null)
                .Notify(ERRORS.INVALID_OPERATION, "Mapping",
                    "executed", $"all the {typeof(TTarget).GetFullName()}" +
                    $" primary constructor parameters are mapped.")
                .Throw<InvalidOperationException>();

            var builder = context.GetMappingBuilder<TTarget,TSource>();
            var lambda = builder.CreateMappingLambda(
                context, _constructor!, _mappings);
            if(lambda != null)
            {
                var handler = context.GetMappingHandler();
                return handler.Map(source, lambda!);
            }

            ErrorManagementExtension.Create()
                .When(() => true)
                .Notify(ERRORS.INVALID_OPERATION, "Mapping",
                    "executed", $"all the {typeof(TTarget).GetFullName()}" +
                    $" primary constructor parameters are mapped.")
                .Throw<InvalidOperationException>();
            throw new InvalidOperationException();
        }

        public IPropertyMap Match<TTarget, TSource, TProperty>(Expression<Func<TTarget, TProperty>> targetSelector, Expression<Func<TSource, TProperty>> sourceSelector)
        {
            if(_constructor == null)
            {
                _constructor = typeof(TTarget).GetConstructors()
                     .OrderByDescending(c => c.GetParameters().Length)
                     .FirstOrDefault();

                ErrorManagementExtension.Create()
                    .When(() => _constructor == null)
                    .Notify(ERRORS.DOESNOT_CONTAIN, typeof(TTarget).GetFullName(),
                        "constructor.")
                    .Throw<InvalidOperationException>();
            }

            ExpressionTreeHelpers.ExtractPropertyInfo(targetSelector, out PropertyInfo? targetProperty);
            ExpressionTreeHelpers.ExtractPropertyInfo(sourceSelector, out PropertyInfo? sourceProperty);

            ErrorManagementExtension.Create()
                .When(() => targetProperty == null)
                .Notify(ERRORS.SHOULD_BE_OF_TYPE, "selected target",
                    $"member of {typeof(TTarget).GetFullName()}",
                    $"{nameof(MemberExpression)}")
                .When(() => sourceProperty == null)
                .Notify(ERRORS.SHOULD_BE_OF_TYPE, "selected source",
                    $"member of {typeof(TSource).GetFullName()}",
                    $"{nameof(MemberExpression)}")
                .Throw<ArgumentException>();
            _mappings.Add(targetProperty!.Name, sourceProperty!);

            return this;
        }
    }
}
