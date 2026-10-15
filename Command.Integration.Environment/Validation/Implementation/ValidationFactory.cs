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

using Command.Integration.Core.Exceptions;
using ErrorManagement;
using System.Reflection;

namespace Command.Integration.Environment.Validation.Implementation
{
    internal class ValidationFactory<TService>(IValidationEnvironmentContext context)
        : IValidationFactory<TService>
        where TService : class
    {
        public IValidationFactory<TService> AddValidationRule(
            Func<MethodInfo, object?[], Exception> rule)
        {
            var method = context.GetTargetMethod();
            ValidationRulesCache.Add(method,rule);
            return this;
        }

        public void StoreValidationFilter()
        {
            var handler = context.GetCreateValidationFilterHandler();
            handler.CreateValidationRuleFilter<TService>(context);
        }

        public ITarget GetValidationRuleTarget(string methodName)
        {
            var method = typeof(TService).GetMethod(methodName)!;
            context.SetTargetMethod(method);
            var handler = context.GetValidationRuleHandler();
            return handler.CreateValidationRule(context);
        }

        public ITarget GetValidationRuleTarget(MethodInfo method)
        {
            context.SetTargetMethod(method);
            var handler = context.GetValidationRuleHandler();
            return handler.CreateValidationRule(context);
        }

        public IValidationFactory<TService> CreateValidationRule(
            string methodName, 
            Func<string, Func<MethodInfo, object?[], Exception>> rule)
        {
            var validationRule = rule(methodName);
            AddValidationRule(validationRule);
            return this;
        }

        public IValidationFactory<TService> CreateValidationRule(
            MethodInfo method, 
            Func<MethodInfo, Func<MethodInfo, object?[], Exception>> rule)
        {
            var validationRule = rule(method);
            AddValidationRule(validationRule);
            return this;
        }
    }
}
