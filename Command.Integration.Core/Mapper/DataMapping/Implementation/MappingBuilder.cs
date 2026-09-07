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

namespace Command.Integration.Core.Mapper.DataMapping.Implementation
{
    internal class MappingBuilder<TTarget, TSource>
        : IMappingBuilder<TTarget,TSource>
    {
        public Expression<Func<TSource,TTarget>>? CreateMappingLambda(
            IMappingContext context,
            ConstructorInfo constructor,
            Dictionary<string,PropertyInfo> mapping)
        {
            // check if the proposed mapping is surjective
            // property types are convertible to constructor parameters
            ValidateMapping(constructor, mapping);

            //create constructor arguments to be used for creating
            //the target object. 
            var sourceParameter = Expression.Parameter(typeof(TSource), "source");
            var targetArguments = constructor!.GetParameters()
                .Select(p =>
                {
                    //we have already checked p.Name is in the mapping
                    //due to surjective validation
                    Expression propertyAccess = Expression.Property(
                            sourceParameter, mapping[p.Name!]);

                    // since propertyAccess is convertible to constructor argument
                    if (propertyAccess.Type != p.ParameterType
                        && !propertyAccess.Type.IsAssignableFrom(p.ParameterType))
                    {
                        propertyAccess = Expression.Convert(propertyAccess, p.ParameterType);
                    }
                    return propertyAccess;
                });

            // create a new NewExpression, to create the target
            // object, from the source object given the source parameter
            var newTargetExpression = Expression.New(
                constructor,
                targetArguments);

            // and a new lambda expression to replace the old in the context

            return Expression.Lambda<Func<TSource, TTarget>>(
                newTargetExpression, sourceParameter);
        }
        private static void ValidateMapping(
            ConstructorInfo constructor,
            Dictionary<string,PropertyInfo> mappings)
        {

            var parameters = constructor.GetParameters();

            //check if the proposed mapping is atleast surjective,
            //since the map is a dictionary keyed by target properties
            //and keys couldn't duplicate this criteria fails only if
            //there is a property which is not in the list of keys
            bool isComplete = parameters.All(
                p => mappings.ContainsKey(p.Name!));

            ErrorManagementExtension.Create()
                .When(() => !isComplete)
                .Notify(ERRORS.DOESNOT_CONTAIN, nameof(mappings),
                    "all the arguments of the primary constructor for " +
                    $"{typeof(TTarget).GetFullName()}")
                .Throw<InvalidOperationException>();

            // now check if the mapped source property is convertible to
            // its matching target property
            var convertible = parameters.All(p =>
            {
                var from = mappings[p.Name!].PropertyType;
                var to = p.ParameterType;
                var assignable = to.IsAssignableFrom(from);

                // may be convertable
                if (!assignable)
                {
                    try
                    {
                        Expression.Convert(Expression.Parameter(from), to);
                        return true;
                    }
                    catch
                    {
                        return false;
                    }
                }
                return assignable;
            });

            ErrorManagementExtension.Create()
                .When(() => !convertible)
                .Notify("Not all mapped properties could be assigned/converted " +
                    "to the matched constructor argument.")
                .Throw<InvalidOperationException>();
        }
    }
}
