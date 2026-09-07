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


using MValidation;
using MValidation.Entities;
using MValidation.Persistence.Implementation;
using MValidation.Tree.Implementation;
using System.Text.Json;

namespace MvalidationTest.Persistence
{
    public class PersistentValidationFunctionTest : LoggingTest
    {
        private IEnumerable<TTarget> Deserialize<TTarget>(IEnumerable<string> json)
        {
            return json.Select(j=>JsonSerializer.Deserialize<TTarget>(j))!;
        }
        [Fact]
        public void DTOPersistence()
        {
            IEnumerable<SampleProfile> nullTestProfiles = [new SampleProfile(), null];
            IEnumerable<SampleProfile> emptyTestProfiles = [new SampleProfile() { City = "London", Country = "England" }];
            var cType = typeof(SampleProfileComparer);
            Provider provider = new ProviderCreator().CreateProvider<SampleProfile>(
                emptyTestProfiles, nullTestProfiles,
                SampleProfileComparer.Default
            );
            var so = new JsonSerializerOptions()
            {
                IndentCharacter = '\t',
                WriteIndented = true,
            };
            using (var stream = new FileStream(@"D:\TestData\functionTest\SampleProfile.json", FileMode.Create))
            {
                JsonSerializer.Serialize(stream, provider, so);
            }

            Provider roundTripF;
            using (var istream = new FileStream(@"D:\TestData\functionTest\SampleProfile.json", FileMode.Open))
            {
                roundTripF = JsonSerializer.Deserialize<Provider>(istream, so)!;
            }
            Assert.Equivalent(provider, roundTripF);
            IEnumerable<SampleProfile> rtNullValues = Deserialize<SampleProfile>(roundTripF.NullValues);
            IEnumerable<SampleProfile> rtEmptyValues = Deserialize<SampleProfile>(roundTripF.EmptyValues);
            Assert.Equivalent(nullTestProfiles.ToHashSet(), rtNullValues.ToHashSet());
            Assert.Equivalent(emptyTestProfiles.ToHashSet(), rtEmptyValues.ToHashSet());
        }
        
        [Fact]
        public void CreateValidationFunctionTest()
        {
            var subjectType = new TransformationType(typeof(SampleProfile).AssemblyQualifiedName!);
            var scType = Comparer<SampleProfile>.Default.GetType();
            var subjectVariable = new VariableTransformerExpression(subjectType, "s");
            var f = new ValidationFunction()
            {
                Root = new Node(
                    new Branch(
                        subjectType,
                        string.Empty,
                        new ProviderCreator().CreateProvider<SampleProfile>(
                            [], [null],Comparer<SampleProfile>.Default
                        ),
                        [
                            new ValidationRule(ValidationRuleName.NotEmpty,0,new NotEmptyValidationRule<string>().DefaultErrorMessage, [])
                        ]
                    ),
                    [
                        new BranchWithTransformer(
                            "Name",
                            new Transformer(
                                [new VariableTransformerExpression(
                                    new TransformationType(subjectType.AssemblyQualifiedName!), "s")],
                                new TransformationType(typeof(string).AssemblyQualifiedName !),
                                new MemberTransformerExpression(
                                    new TransformationType(typeof(string).AssemblyQualifiedName!),
                                    new VariableTransformerExpression(
                                        new TransformationType(subjectType.AssemblyQualifiedName!), "s"
                                    ),
                                    new TransformationType(subjectType.AssemblyQualifiedName!),
                                    "Name"
                                )
                            ),
                            new Branch(
                                new TransformationType(typeof(string).AssemblyQualifiedName !),
                                    "Name",
                                    new Provider([string.Empty], [], null),
                                    [
                                        new ValidationRule(ValidationRuleName.NotEmpty,0,new NotEmptyValidationRule<string>().DefaultErrorMessage, [])
                                    ]
                            )
                        )
                    ]
                )
            };
            var so = new JsonSerializerOptions()
            {
                IndentCharacter = '\t',
                WriteIndented = true,
            };
            using(var stream = new FileStream(@"D:\TestData\functionTest\SampleProfile.json", FileMode.Create))
            {
                JsonSerializer.Serialize(stream, f, so);
            }
        }
    }
}
