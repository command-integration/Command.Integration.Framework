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

using System.Reflection;

namespace Command.Integration.Core.Utility
{
    public static class RecordFinderHelper
    {
        public static Type? FindRecord(Assembly assembly, MethodInfo method)
        {
            Dictionary<string,Type> targetParameters = method.GetParameters()
                .Select(p=>KeyValuePair.Create(p.Name!, p.ParameterType))
                .ToDictionary();

            return assembly.GetTypes()
                .Where(IsRecord)
                .FirstOrDefault(t => HasMatchingConstructor(t, targetParameters));
        }

        public static bool IsRecord(Type type)
        {
            return type.GetMethod("Clone>$", 
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic) != null;
        }
        public static bool HasMatchingConstructor(Type type, Dictionary<string,Type> targetParameters) 
        {
            var constructors = type.GetConstructors();
            foreach ( var constructor in constructors )
            {
                var parameters = constructor.GetParameters();

                // check if the parameter count matches
                if (parameters.Length != targetParameters.Count)
                    continue;

                // check if every parameter matches both Name and Type 
                // (case insensitive name check
                bool matches = parameters.All(p =>
                    targetParameters.TryGetValue(p.Name!, out var targetType)
                    && p.ParameterType == targetType);
                if (matches) return true;
            }
            return false;
        }
    }
}
