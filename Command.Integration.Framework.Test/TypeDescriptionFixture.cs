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

using MvalidationTest.EnvironmentTests;
using MvalidationTest.Utility;
using Newtonsoft.Json;
using System.Reflection;

namespace MvalidationTest
{
    public class TypeDescriptionFixture : IDisposable
    {
        public Dictionary<string,TypeDescriptor> TypeDescriptions = new Dictionary<string, TypeDescriptor>();

        public TypeDescriptionFixture()
        {
            FileInfo typeDescriptionFile = new FileInfo($"{Environment.CurrentDirectory}\\TypeDescription.json");
            if (typeDescriptionFile.Exists)
            {
                using(var jsonFile = typeDescriptionFile.OpenText())
                {
                    var descriptions = JsonSerializer.Create().Deserialize<List<TypeDescriptor>>(new JsonTextReader(jsonFile));
                    if(descriptions != null)
                    {
                        var constants = typeof(Constants)
                            .GetFields( BindingFlags.Public | BindingFlags.Static )
                            .Where( x => x.Name.EndsWith("_ASSEMBLY"))
                            .ToDictionary(x=>x.Name, x=>(string)x.GetValue(null)!);
                        descriptions.ForEach(d =>
                        {
                            if (d is ElementaryTypeDescriptor)
                            {
                                ((ElementaryTypeDescriptor)d).CreateAssemblyQualifiedName(constants!);
                            }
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

    [CollectionDefinition("Type-Description-Fixture")]
    public class LaunceSettingsCollection : ICollectionFixture<LaunchSettingsFixture>
    {
    }

}
