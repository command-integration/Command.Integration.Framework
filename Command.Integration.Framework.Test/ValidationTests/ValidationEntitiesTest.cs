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

using MValidation.Entities;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    [Collection("MValidation-Assembly-Fixture")]
    public class ValidationEntitiesTest
    {
        MValidationAssemblyFixture _mValidationAssemblyFixture;
        public ValidationEntitiesTest(MValidationAssemblyFixture mValidationAssemblyFixture)
        {
            _mValidationAssemblyFixture = mValidationAssemblyFixture;
        }
        public Dictionary<string, TypeDescriptor> TypeDescriptors 
        {
            get => _mValidationAssemblyFixture.TypeDescriptions;
        }          
        public Dictionary<string, Type> ExportedTypes
        {
            get => _mValidationAssemblyFixture.ExportedTypes;
        }
        public Dictionary<string,string> AssemblyNames
        {
            get => _mValidationAssemblyFixture.KeySystemAssemblyNames;
        } 

        [Theory]
        [InlineData("Compliance")]
        [InlineData("ValidationRule")]
        [InlineData("Argument")]
        [InlineData("Subject")]
        public void MValidationExportsEntity(string typeDescriptionKey)
        {
            // make sure that typeDescriptionKey is valid
            if (!TypeDescriptors.ContainsKey(typeDescriptionKey))
            {
                throw new ArgumentException($"{typeDescriptionKey} is not in the type description lookup.");
            }
            TypeDescriptor inlineData = TypeDescriptors[typeDescriptionKey];

            // make sure that inlineData is Composite Descriptor
            if (inlineData is not CompositeTypeDescriptor)
            {
                throw new ArgumentException($"{typeDescriptionKey} is not a composite type description key.");
            }
            var expectedEntity = (CompositeTypeDescriptor)inlineData;
            
            // make sure that expectedEntity has properties
            if(expectedEntity.Properties == null || expectedEntity.Properties.Count == 0)
            {
                throw new ArgumentException($"{typeDescriptionKey} has no property");
            }

            //Verify that entity is 
            bool isImplemented = ExportedTypes
                .ContainsKey(expectedEntity.Name);
            Assert.True(isImplemented, $"{expectedEntity.Name} is not implemented");

            Type actualEntityType = _mValidationAssemblyFixture.ExportedTypes[expectedEntity.Name];

            expectedEntity.Properties!.ForEach(p =>
            {
                //it has the requested property
                var property = actualEntityType.GetProperty(p.Name);
                Assert.NotNull(property);

                // and its type is as requested
                Type actualPropertyType = property.PropertyType;
                Type? expectedPropertyType = Type.GetType(p.Type.AssemblyQualifiedName!, false, true);
                
                if (expectedPropertyType == null)
                {
                    throw new ArgumentException($"The type {p.Type.Name} for {p.Name} does not exist");
                }
                bool isOfRequestedType = actualPropertyType == expectedPropertyType;
                Assert.True(isOfRequestedType, $"{expectedPropertyType.Name} should be of {p.Type.Name} type");
            });
        }
    }
}
