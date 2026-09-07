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

using System.Dynamic;
using System.Reflection;

namespace Command.Integration.Core.Utility
{
    public static class InterceptionDataPresentationHelper
    {
        public static dynamic InterceptedData(object data)
        {
            dynamic interceptionData = new ExpandoObject();
            var interceptionDataDictionary = (IDictionary<string, object?>)interceptionData;

            data.GetType().GetProperties()
                .Where(p=>p.CanRead)
                .Select(p =>
                {
                    (string Name, object? Value) = (p.Name, p.GetValue(data));
                    return (Name, Value);
                }).ToList().ForEach(d => interceptionDataDictionary[d.Name] = d.Value);

            return interceptionDataDictionary;
        }
    }
}
