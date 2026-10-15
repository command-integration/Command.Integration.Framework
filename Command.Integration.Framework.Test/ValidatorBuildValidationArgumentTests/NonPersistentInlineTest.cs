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

using MValidation.Benchmarks;
using MValidation.Builder;
using MValidation.Builder.DTO;
using MValidation.Builder.Implementation;
using MValidation.Caching.Memory;
using MValidation.Context.Implementation;
using MValidation.Extensions;
using MValidation.Persistence;
using MValidation.Persistence.Implementation;
using MValidation.Tree.Implementation;

namespace MvalidationTest.ValidatorBuildValidationArgumentTests
{
    public class NonPersistentInlineTest : LoggingTest
    {
        [Fact]
        public void CreationTest()
        {
            BuilderFactory builderFactory = ConstructFactories();
            var build = CreateValidator(builderFactory);
        }

        private static ValidatorBuild CreateValidator(BuilderFactory builderFactory)
        {
            var builder = builderFactory.CreateBuilder<BenchmarkInput>();
            builder.On().WithNull(null).NotNull().Apply();
            builder.On(b => b.Contributors).ForEach((IBuilder<Contributor> cb) =>
            {
                cb.On().WithNull(null).NotNull().Apply();
                cb.On(c => c.Name).MinimumLength(5).Apply();
                cb.On(c => c.Contributions).GreaterThanOrEqual(3).Apply();
                cb.On(c => c.ApprovalRate).GreaterThanOrEqual(0.67).Apply();
            }).Apply();
            return builder.Build();
        }

        private static BuilderFactory ConstructFactories()
        {
            var contextStateFactory = new ContextStateFactory();
            var contextFactory = new ContextFactory(contextStateFactory);
            var targetFactory = new ValidationTargetFactory(contextFactory);
            var treeFactory = new ValidationTreeFactory(targetFactory);
            var ruleFactory = new ValidationRuleFactory(contextFactory, treeFactory);
            var persistentStateFactory = new PersistentStateFactory(contextFactory);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            var builderFactory = new BuilderFactory(contextFactory, treeFactory, ruleFactory, persistanceFactory);
            return builderFactory;
        }

        [Fact] 
        public void ValidSubjectTest()
        {
            BuilderFactory builderFactory = ConstructFactories();
            var build = CreateValidator(builderFactory);
            var visitor = builderFactory.CreateVisitor(build);
            var input = new BenchmarkInput()
            {
                Contributors = [
                    new Contributor(){
                        Name="Valid Name",
                        Contributions = 3,
                        ApprovalRate = 0.68
                    }
                ]
            };
            var errors = visitor.Validate(build.ValidationTree.Root, input);
            Assert.Empty(errors);
        }

        [Fact]
        public void NullContributionsSubjectTest()
        {
            IEnumerable<string> expectedErrors = ["Contributors shall not be null nor empty."];
            BuilderFactory builderFactory = ConstructFactories();
            var build = CreateValidator(builderFactory);
            var visitor = builderFactory.CreateVisitor(build);
            var input = new BenchmarkInput();
            var errors = visitor.Validate(build.ValidationTree.Root, input);
            Assert.Equal(expectedErrors.ToHashSet(), errors.ToHashSet());
        }

        [Fact]
        public void WithInvalidNamContributorTest()
        {
            IEnumerable<string> expectedErrors = [
                string.Format("#1: The length of '{0}' must be at least {1} characters. You entered {2} characters.","Name",5,3)
            ];
            BuilderFactory builderFactory = ConstructFactories();
            var build = CreateValidator(builderFactory);
            var visitor = builderFactory.CreateVisitor(build);
            var input = new BenchmarkInput() 
            {
                Contributors = [
                    new Contributor(){
                        Name="Age",
                        Contributions = 3,
                        ApprovalRate = 0.68
                    }
                ]
            };
            var errors = visitor.Validate(build.ValidationTree.Root, input);
            Assert.Equal(expectedErrors.ToHashSet(), errors.ToHashSet());
        }

        [Fact]
        public void MultipleContributorsWithInvalidNamTest()
        {
            IEnumerable<string> expectedErrors = [
                string.Format("#1: The length of '{0}' must be at least {1} characters. You entered {2} characters.","Name",5,4),
                string.Format("#2: The length of '{0}' must be at least {1} characters. You entered {2} characters.","Name",5,4),
                string.Format("#3: The length of '{0}' must be at least {1} characters. You entered {2} characters.","Name",5,4)
            ];
            BuilderFactory builderFactory = ConstructFactories();
            var build = CreateValidator(builderFactory);
            var visitor = builderFactory.CreateVisitor(build);
            var input = new BenchmarkInput()
            {
                Contributors = [
                    new Contributor(){
                        Name="Abel",
                        Contributions = 3,
                        ApprovalRate = 0.68
                    },
                    new Contributor(){
                        Name="Ivan",
                        Contributions = 3,
                        ApprovalRate = 0.68
                    },

                    new Contributor(){
                        Name="Lily",
                        Contributions = 3,
                        ApprovalRate = 0.68
                    }
                ]
            };
            var errors = visitor.Validate(build.ValidationTree.Root, input);
            Assert.Equal(expectedErrors.ToHashSet(), errors.ToHashSet());
        }

        [Fact]
        public void MultipleContributorsWithMixedValidityTest()
        {
            //"'{PropertyName}' must be greater than or equal to '{ComparisonValue}'."
            IEnumerable<string> expectedErrors = [
                string.Format("#1: The length of '{0}' must be at least {1} characters. You entered {2} characters.","Name",5,4),
                string.Format("#1: '{0}' must be greater than or equal to '{1}'.","Contributions",3),
                string.Format("#1: '{0}' must be greater than or equal to '{1}'.","ApprovalRate",0.67),
                string.Format("#2: The length of '{0}' must be at least {1} characters. You entered {2} characters.","Name",5,4),
                string.Format("#2: '{0}' must be greater than or equal to '{1}'.","Contributions",3),
            ];
            BuilderFactory builderFactory = ConstructFactories();
            var build = CreateValidator(builderFactory);
            var visitor = builderFactory.CreateVisitor(build);
            var input = new BenchmarkInput()
            {
                Contributors = [
                    new Contributor(){
                        Name="Abel",
                        Contributions = 1,
                        ApprovalRate = 0
                    },
                    new Contributor(){
                        Name="Ivan",
                        Contributions = 2,
                        ApprovalRate = 1
                    },

                    new Contributor(){
                        Name="Lily Smith",
                        Contributions = 3,
                        ApprovalRate = 0.68
                    }
                ]
            };
            var errors = visitor.Validate(build.ValidationTree.Root, input);
            Assert.Equal(expectedErrors.ToHashSet(), errors.ToHashSet());
        }
    }
}
