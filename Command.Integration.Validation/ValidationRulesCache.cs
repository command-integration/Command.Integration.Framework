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

using System.Collections.Concurrent;
using System.Reflection;

namespace Command.Integration.Validation
{
    public static class ValidationRulesCache
    {
        private static ConcurrentDictionary<MethodInfo, Func<MethodInfo, object?[],Exception>>
            _validationRuleCache = [];

        public static bool Add(MethodInfo key, Func<MethodInfo, object?[], Exception> @delegate)
        {
            return _validationRuleCache.TryAdd(key, @delegate);
        }

        public static Func<MethodInfo, object?[], Exception>? GetRule(MethodInfo key)
        {
            if(_validationRuleCache.TryGetValue(key, out var rule))
                return rule;

            return null;
            // this could only presented as a warning
            //throw new InvalidOperationException($"No rule was found for {key.Name}" +
            //    $"({string.Join(",", key.GetParameters().Select(p => p.Name))}) : {key.ReturnType.GetFullName()}.");
        }
    }
}
