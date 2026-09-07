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

using MValidation.Repositories;
using MvalidationTest.Utility;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit.Abstractions;

namespace MvalidationTest.ValidationTests
{
    [Collection("MValidation-Assembly-Fixture")]
    public class RepositoryInterfaceDefinitionTest
    {
        MValidationAssemblyFixture _mValidationAssemblyFixture;
        public RepositoryInterfaceDefinitionTest(MValidationAssemblyFixture mValidationAssemblyFixture)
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
        public Dictionary<string, string> AssemblyNames
        {
            get => _mValidationAssemblyFixture.KeySystemAssemblyNames;
        }


        [Theory]
        [InlineData("IValidationRuleRepository")]
        [InlineData("ISubjectRepository")]
        [InlineData("IComplianceRepository")]
        public void MValidationExportsRepositoryInterfaces(string typeDescriptionKey)
        {
            // make sure that typeDescription is valid 
            if (!TypeDescriptors.ContainsKey(typeDescriptionKey))
            {
                throw new ArgumentException($"{typeDescriptionKey} is not in the type description lookup.");
            }

            // fetching the description of the type we are testing
            // if is correctly defined
            TypeDescriptor inlineData = TypeDescriptors[typeDescriptionKey];

            // make sure that inlineData is a composite description
            if (inlineData is not CompositeTypeDescriptor)
            {
                throw new ArgumentException($"{typeDescriptionKey} is not a composite type description key.");
            }

            var repositoryDescription = (CompositeTypeDescriptor)inlineData;

            // make sure repositoryDescription has Methods
            if(repositoryDescription.Methods == null && 
                repositoryDescription.Methods!.Count > 0)
            {
                throw new ArgumentException($"{typeDescriptionKey} has no method");
            }

            var repositoryIsImplemented = ExportedTypes.ContainsKey(repositoryDescription.Name);
            Assert.True(repositoryIsImplemented, $"{repositoryDescription.Name} repository interface is not defined");
            var actualRepository = ExportedTypes[repositoryDescription.Name];

            // check if all expected methods are defined
            var repositoryMethodDescriptions = repositoryDescription.Methods;
            repositoryMethodDescriptions.ForEach(m =>
            {
                var methodReturnDescription = m.Return;
                // check methodReturnDescription is valid
                if (methodReturnDescription == null)
                {
                    throw new ArgumentException($"{m.Name} method description has invalid return type description");
                }
                var expectedMethodReturnType = Type.GetType(methodReturnDescription!.AssemblyQualifiedName!);
                if (expectedMethodReturnType == null)
                {
                    throw new ArgumentException($"{m.Name} method description's return type {methodReturnDescription.Name} is invalid");
                }
                
                // verify if method is implemented
                var actualMethod = actualRepository.GetMethod(m.Name);
                Assert.True(actualMethod != null, $"The {m.Name} method is not implemented");

                // and it's return type is as expected
                var actualMethodReturnType = actualMethod.ReturnType;
                Assert.True(expectedMethodReturnType! == actualMethodReturnType, $"Expecting Task<{m.Return}>");

                var methodParameters = m.MethodParameters;
                var actualMethodParameters = actualMethod.GetParameters();

                if (methodParameters == null || methodParameters.Count == 0)
                {
                    // actual method implementation also should have no parameters
                    Assert.True(actualMethodParameters.Length == 0,
                        $"Expected {actualMethod.Name} to have no parameters");
                }

                Assert.True(actualMethodParameters.Length == methodParameters!.Count,
                    $"Expected {actualMethod.Name} to have {methodParameters.Count} parameters but found {actualMethodParameters.Length}");

                //check the order and type of parameters are as expected
                methodParameters.Zip(actualMethodParameters)
                .Select(m =>
                {
                    (ElementaryTypeDescriptor Expected, ParameterInfo Actual) properlyNamedTuple = m;
                    return properlyNamedTuple;
                }).ToList()
                .ForEach(t =>
                {
                    var expectedParameterType = Type.GetType(t.Expected.AssemblyQualifiedName!);
                    if (expectedParameterType == null)
                    {
                        throw new ArgumentException($"{m.Name} method description's parameter type {t.Expected.Name} is invalid");
                    }
                    var actualParameterType = t.Actual.ParameterType;
                    Assert.True(expectedParameterType == actualParameterType,
                        $"Expected the {actualMethod.Name} method parameter at position {t.Actual.Position} to be of expected {expectedParameterType.FullName} type, but found {actualParameterType.FullName}.");
                });
            });
        }
    }
}
