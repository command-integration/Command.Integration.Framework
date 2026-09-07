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

using MValidation.Builder.DTO;
using MValidation.Builder.Implementation;
using MValidation.Builder;
using MValidation.Context.Implementation;
using MValidation.Persistence.Implementation;
using MValidation.Tree.Implementation;
using MValidation.Persistence.Implementation.JsonDatasource;
using MValidation.Extensions;
using System.Text;
using MvalidationTest.Utility;
using MValidation.Benchmarks;
using MValidation.Caching.Memory;
using MValidation.Persistence;
using MValidation.Configuration.DTO;
using MValidation.Configuration;

namespace MvalidationTest.ValidatorBuildValidationArgumentTests
{
    [Collection(nameof(ConfigurationCollection))]
    public class PersistentInlineTest : LoggingTest
    {
        public PersistentInlineTest(ConfigurationFixture configurationFixture)
        {
            ConfigSettings = configurationFixture.ConfigSettings;
        }

        private MValidationConfigSettings ConfigSettings { get; set; }
        private ValidatorBuild CreateValidator(BuilderFactory builderFactory)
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

        private ValidatorBuild LoadValidator(BuilderFactory builderFactory)
        {
            var builder = builderFactory.CreateBuilder<BenchmarkInput>();
            return builder.Build();
        }
        private BuilderFactory ConstructFactories<Subject>(MemoryStream stream, BuildOption buildOption = BuildOption.Persistent)
        {
            var configSettings = Cloner<MValidationConfigSettings>.Clone(ConfigSettings);
            configSettings.PersistenceOption = buildOption;
            configSettings.StreamOption = StreamType.Memory;
            configSettings.MethodExecutionOption = ReflectedMethodExecutionStrategy.None;
            configSettings.CompilationOption = LambdaExpressionCompilationMode.Direct;
            var fakeConfiguration = new FakeConfiguration(configSettings);
            MValidationConfiguration.Configuration = fakeConfiguration;
            var contextStateFactory = new ContextStateFactory();
            var contextFactory = new ContextFactory(contextStateFactory);
            var targetFactory = new ValidationTargetFactory(contextFactory);
            var treeFactory = new ValidationTreeFactory(targetFactory);
            var ruleFactory = new ValidationRuleFactory(contextFactory, treeFactory);
            var persistentStateFactory = new PersistentStateFactory(contextFactory);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            var builderFactory = new BuilderFactory(contextFactory, treeFactory, ruleFactory,persistanceFactory,stream);
            return builderFactory;
        }

        [Fact]
        public void EquivalenceTest()
        {
            MemoryStream stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);
            Assert.True(new ValidationFunctionEquivalence(build, build).AreEquivalent());
        }

        [Fact]
        public void CreationTest()
        {
            MemoryStream stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);

            //verifying if persisted state rebuilds the original validator
            var loadingStream = new MemoryStream(stream.GetBuffer());
            var jsonContent = Encoding.UTF8.GetString(stream.GetBuffer());
            BuilderFactory loadingFactory = ConstructFactories<BenchmarkInput>(loadingStream,BuildOption.FromPersistence);
            var loadedBuild = LoadValidator(loadingFactory);
            Assert.True(new ValidationFunctionEquivalence(build, loadedBuild).AreEquivalent());
        }

        [Fact]
        public void ValidSubjectTest()
        {
            var stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);

            //load validator from persisted state
            var loadingStream = new MemoryStream(stream.GetBuffer());
            var jsonContent = Encoding.UTF8.GetString(stream.GetBuffer());
            BuilderFactory loadingFactory = ConstructFactories<BenchmarkInput>(loadingStream, BuildOption.FromPersistence);
            var loadedBuild = LoadValidator(loadingFactory);
            var visitor = builderFactory.CreateVisitor(loadedBuild);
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
            var stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);
            
            //load validator from persisted state
            var loadingStream = new MemoryStream(stream.GetBuffer());
            var jsonContent = Encoding.UTF8.GetString(stream.GetBuffer());
            BuilderFactory loadingFactory = ConstructFactories<BenchmarkInput>(loadingStream, BuildOption.FromPersistence);
            var loadedBuild = LoadValidator(loadingFactory);
            var visitor = builderFactory.CreateVisitor(loadedBuild);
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
            var stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);

            //load validator from persisted state
            var loadingStream = new MemoryStream(stream.GetBuffer());
            var jsonContent = Encoding.UTF8.GetString(stream.GetBuffer());
            BuilderFactory loadingFactory = ConstructFactories<BenchmarkInput>(loadingStream, BuildOption.FromPersistence);
            var loadedBuild = LoadValidator(loadingFactory);
            var visitor = builderFactory.CreateVisitor(loadedBuild);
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
            var stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);

            //load validator from persisted state
            var loadingStream = new MemoryStream(stream.GetBuffer());
            var jsonContent = Encoding.UTF8.GetString(stream.GetBuffer());
            BuilderFactory loadingFactory = ConstructFactories<BenchmarkInput>(loadingStream, BuildOption.FromPersistence);
            var loadedBuild = LoadValidator(loadingFactory);
            var visitor = builderFactory.CreateVisitor(loadedBuild);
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
            var stream = new MemoryStream();
            BuilderFactory builderFactory = ConstructFactories<BenchmarkInput>(stream);
            var build = CreateValidator(builderFactory);

            //load validator from persisted state
            var loadingStream = new MemoryStream(stream.GetBuffer());
            var jsonContent = Encoding.UTF8.GetString(stream.GetBuffer());
            BuilderFactory loadingFactory = ConstructFactories<BenchmarkInput>(loadingStream, BuildOption.FromPersistence);
            var loadedBuild = LoadValidator(loadingFactory);
            var visitor = builderFactory.CreateVisitor(loadedBuild);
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
