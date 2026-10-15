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

namespace Command.Integration.Core.Extensions
{
    public static class MethodExtensions
    {
        public static MethodCallExpression ToCallExpression(this MethodInfo method, Type declaring)
        {
            var inputParameter = Expression.Parameter(declaring, ExtensionConstants.METHODCALL_EXPRESSION_PARAMETER_NAME);
            ParameterExpression[] methodParameters = [..method.GetParameters()
                .Select(p=>Expression.Parameter(p.ParameterType,p.Name))];
            return Expression.Call(inputParameter, method, methodParameters);
        }
    }
}
