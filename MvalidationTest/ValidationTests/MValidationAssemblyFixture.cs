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

using Microsoft.Extensions.DependencyModel;
using MvalidationTest.Utility;
using System.Reflection;
using System.Text.Json;

namespace MvalidationTest.ValidationTests
{
    public class MValidationAssemblyFixture : IDisposable
    {
        public Dictionary<string, Type> ExportedTypes = new Dictionary<string, Type>();
        public Dictionary<string, string> KeySystemAssemblyNames = new Dictionary<string, string>();
        public Dictionary<string, TypeDescriptor> TypeDescriptions = new Dictionary<string, TypeDescriptor>();

        public MValidationAssemblyFixture()
        {
            CollectExportedTypes();
            CollectTypeDescription();
        }

        private void CollectExportedTypes()
        {
            // the assembly where standard types live
            KeySystemAssemblyNames[Constants.SYSTEM_ASSEMBLY] = typeof(string).Assembly.FullName!;
            KeySystemAssemblyNames[Constants.GENERIC_COLLECTION_ASSEMBLY] = typeof(List<>).Assembly.FullName!;
            KeySystemAssemblyNames[Constants.LINQ_ASSEMBLY] = typeof(IQueryable<>).Assembly.FullName!;
            KeySystemAssemblyNames[Constants.TASK_ASSEMBLY] = typeof(Task<>).Assembly.FullName!;
            var referencedAssemblies = DependencyContext
                .Default!
                .GetDefaultAssemblyNames();
            var validationAssemblyName = referencedAssemblies
                .FirstOrDefault(a => a.Name == Constants.MVALIDATION_ASSEMBLY);
            if (validationAssemblyName != null)
            {
                var validationAssembly = Assembly.Load(validationAssemblyName);
                KeySystemAssemblyNames[Constants.MVALIDATION_ASSEMBLY] = validationAssembly!.FullName!;
                ExportedTypes = validationAssembly
                    .ExportedTypes
                    .Select(t => KeyValuePair.Create(t.Name, t))
                    .ToDictionary(kv => kv.Key, kv => kv.Value);
            }
        }

        private void CollectTypeDescription()
        {
            FileInfo typeDescriptionFile = new FileInfo($"{Environment.CurrentDirectory}\\TypeDescription.json");
            if (typeDescriptionFile.Exists)
            {
                using (var jsonFile = typeDescriptionFile.OpenRead())
                {
                    var descriptions = JsonSerializer.Deserialize<List<TypeDescriptor>>(jsonFile);
                    if (descriptions != null)
                    {
                        var constants = typeof(Constants)
                            .GetFields(BindingFlags.Public | BindingFlags.Static)
                            .Where(x => x.Name.EndsWith("_ASSEMBLY"))
                            .ToDictionary(x => x.Name, x =>
                            {
                                string key = (string)x.GetValue(null)!;
                                return KeySystemAssemblyNames[key];
                            });
                        descriptions.ForEach(d =>
                        {
                            d.CreateAssemblyQualifiedName(constants);
                        });
                        TypeDescriptions = descriptions
                            .Select(x => KeyValuePair.Create(x.Name, x))
                            .ToDictionary();
                    }
                }
            }
        }
        public void Dispose()
        {
        }
    }
    [CollectionDefinition("MValidation-Assembly-Fixture")]
    public class MValidationAssemblyCollection : ICollectionFixture<MValidationAssemblyFixture>
    {
    }
}
