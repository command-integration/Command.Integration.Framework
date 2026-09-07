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

using MValidation.Context.Implementation;
using MValidation;
using MValidation.Persistence;
using MValidation.Persistence.Implementation.JsonDatasource;
using MValidation.Persistence.Implementation;
using MValidation.Tree.Implementation;
using MValidation.Builder;
using MValidation.Builder.Implementation;
using MValidation.Context;
using MValidation.Tree;
using MvalidationTest.Utility;
using MValidation.Extensions;
using System.Text;
using MValidation.Caching.Memory;
using MValidation.Configuration.DTO;
using Serilog;

namespace MvalidationTest.PersistenceTests
{
    [Collection(nameof(ConfigurationCollection))]
    public class SubsystemIntegrationTest
    {
        public SubsystemIntegrationTest(ConfigurationFixture fixture) 
        {
            ConfigSettings = fixture.ConfigSettings;
        }
        MValidationConfigSettings ConfigSettings { get; set; }

        public static TestValidationTreeDatasource ContextTreeSource = new();

        (IBuilderFactory, IBuilder<Subject>, IPersistentStateFactory) CreateBuilderFactory<Subject>(
            MemoryStream stream,
            BuildOption buildOption,
            IComparer<Subject>? comparer = null,
            IEnumerable<Subject>? emptyValues = null,
            IEnumerable<Subject>? nullValues = null
        )
        {
            var configSettings = Cloner<MValidationConfigSettings>.Clone(ConfigSettings);
            configSettings.PersistenceOption = buildOption;
            configSettings.StreamOption = StreamType.Memory;
            if ( comparer == null)
            {
                comparer = Comparer<Subject>.Default;
            }
            if (emptyValues == null)
            {
                emptyValues = [];
            }
            if (nullValues == null)
            {
                nullValues = [];
            }
            ITransformerCreator transformerCreator = new TransformerCreator();
            IProviderCreator providerCreator = new ProviderCreator();
            IValidationArgumentCreator argumentCreator = new ValidationArgumentCreator(transformerCreator);
            IContextStateFactory contextStateFactory = new ContextStateFactory();
            IContextFactory contextFactory = new ContextFactory(contextStateFactory);
            IValidationTargetFactory targetFactory = new ValidationTargetFactory(contextFactory);
            IValidationTreeFactory treeFactory = new ValidationTreeFactory(targetFactory);
            IValidationRuleFactory ruleFactory = new ValidationRuleFactory(contextFactory,treeFactory);
            IPersistentStateFactory persistentStateFactory = new PersistentStateFactory(contextFactory,transformerCreator, providerCreator,argumentCreator);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            IBuilderFactory builderFactory = new BuilderFactory(
                contextFactory, treeFactory, 
                ruleFactory,persistanceFactory, 
                stream
            );
            IBuilder<Subject> builder = builderFactory.CreateBuilder<Subject>();
            return (builderFactory,builder, persistentStateFactory);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void PersistenceRootWithDefaultBranchTest(bool compliant)
        {
            //Test data
            MemoryStream stream = new MemoryStream();
            IEnumerable<SampleProfile> emptyValues = [];
            IEnumerable<SampleProfile> nullValues = [null];
            IComparer<SampleProfile> comparer = SampleProfileComparer.Default; ;
            SampleProfile? testData = compliant? new SampleProfile() : null;
            string[] expectedErrorMessages = compliant ? [] : ["SampleProfile is required."];

            //Creating a validation function
            var (builderFactory,builder, persistentStateFactory) = CreateBuilderFactory(
                stream,
                BuildOption.Persistent,
                new SampleProfileComparer(),
                emptyValues = [],
                nullValues = [null]
            );
            builder.On().WithNull(null).NotNull().Apply();

            //Persisting validation function to memory stream
            builder.Build();

            //Loading the validation function from persistence
            var buffer = stream.ToArray();
            stream = new MemoryStream(buffer);

            //Loading a validation function
            var (loadingBuilderFactory, loadingBuilder, _) = CreateBuilderFactory<SampleProfile>(
                stream,
                BuildOption.FromPersistence
            );
            var validatorBuild = loadingBuilder.Build();

            //Run test;
            var visitor = new ValidationVisitor(validatorBuild.Context, validatorBuild.ErrorMessageHandler, Log.Logger);
            var actualErrorMessages = visitor.Validate(validatorBuild.ValidationTree.Root, testData);
            Assert.Equal(expectedErrorMessages.ToHashSet(), actualErrorMessages.ToHashSet());
        }

        [Theory/*(Skip = "Until end-to-end persistance is worked out")*/]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public void PersistenceRootWithDefaultAndTargetBranchesTest(bool profileCompliant, bool nameCompliant)
        {
            //Test data
            MemoryStream stream = new MemoryStream();
            IEnumerable<SampleProfile> emptyValues = [];
            IEnumerable<SampleProfile> nullValues = [null];
            IComparer<SampleProfile> comparer = SampleProfileComparer.Default; ;
            SampleProfile? testData = profileCompliant ? new SampleProfile() { Name = nameCompliant?"Some Name":string.Empty} : null;
            List<string> expectedErrorMessages = profileCompliant ? [] : ["SampleProfile is required."];
            string? name = (profileCompliant) ? testData!.Name : null;
            if (string.IsNullOrEmpty(name))
            {
                expectedErrorMessages.Add("Name shall not be empty.");
            }

            //Creating a validation function
            var (builderFactory, builder, persistentStateFactory) = CreateBuilderFactory<SampleProfile>(
                  stream, BuildOption.Persistent, comparer, emptyValues, nullValues);
            builder.On().WithNull(null).NotNull().Apply();
            builder.On(p=>p.Name).WithNull(null).WithEmpty(string.Empty).NotEmpty().Apply();

            //Persisting validation function to memory stream
            builder.Build();

            //Loading the validation function from persistence
            var buffer = stream.ToArray();
            stream = new MemoryStream(buffer);

            //Loading a validation function
            var (loadingBuilderFactory, loadingBuilder, _) = CreateBuilderFactory<SampleProfile>(
                stream,
                BuildOption.FromPersistence
            );
            string content = Encoding.UTF8.GetString(buffer);
            var validatorBuild = loadingBuilder.Build();

            //Run test;
            var visitor = new ValidationVisitor(validatorBuild.Context, validatorBuild.ErrorMessageHandler, Log.Logger);
            var actualErrorMessages = visitor.Validate(validatorBuild.ValidationTree.Root, testData);
            Assert.Equal(expectedErrorMessages.ToHashSet(), actualErrorMessages.ToHashSet());
        }
        [Theory/*(Skip = "Until end-to-end persistance is worked out")*/]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public void PersistenceRootWithDefaultAndMinMaxCompliantTargetBranchesTest(bool profileCompliant, bool ageCompliant)
        {
            //Test data
            MemoryStream stream = new MemoryStream();
            IEnumerable<SampleProfile> emptyValues = [];
            IEnumerable<SampleProfile> nullValues = [null];
            IComparer<SampleProfile> comparer = SampleProfileComparer.Default; ;
            SampleProfile? testData = profileCompliant 
                ? new SampleProfile() { DateOfBirth = ageCompliant ? DateTime.Now.AddYears(-25) : DateTime.Now.AddYears(-18) } 
                : default;
            List<string> expectedErrorMessages = profileCompliant ? [] : ["SampleProfile is required."];
            int age = DateTime.Now.Year - ((profileCompliant) ? testData!.DateOfBirth:DateTime.Now).Year;
            if (age < 18 || age >= 65)
            {
                expectedErrorMessages.Add("Age shall be greater than or equal to 18 but " +
                    $"less than 65. It is {age}.");
            }

            //Creating a validation function
            var (builderFactory, builder, persistentStateFactory) = CreateBuilderFactory<SampleProfile>(
                  stream, BuildOption.Persistent, comparer, emptyValues, nullValues);
            builder.On().WithNull(null).NotNull().Apply();
            builder.On("Age", p=> DateTime.Now.Year - p.DateOfBirth.Year)
                .And().Between(18,65).Apply();

            //Persisting validation function to memory stream
            builder.Build();

            //Loading the validation function from persistence
            var buffer = stream.ToArray();
            stream = new MemoryStream(buffer);

            //Loading a validation function
            var (loadingBuilderFactory, loadingBuilder, _) = CreateBuilderFactory<SampleProfile>(
                stream,
                BuildOption.FromPersistence
            );
            var validatorBuild = loadingBuilder.Build();

            //Run test;
            var visitor = new ValidationVisitor(validatorBuild.Context, validatorBuild.ErrorMessageHandler, Log.Logger);
            var actualErrorMessages = visitor.Validate(validatorBuild.ValidationTree.Root, testData);
            Assert.Equal(expectedErrorMessages.ToHashSet(), actualErrorMessages.ToHashSet());
        }

        [Theory/*(Skip = "Until end-to-end persistance is worked out")*/]
        [ClassData(typeof(TestDatasource))]
        public void BuildingContextTreeTest(SampleProfile testData)
        {
            // Setting up the test data
            // We shall organize the list of paths provided in the contextTree parameter as a tree of nodes
            // which we visit imitating how the builder sub-system would use this subsystem in constructing the context tree

            var stream = new MemoryStream();
            //var stream = new FileStream(@"D:\TestData\functionTest\SampleProfile.json", FileMode.Create);
            var(profileBuilderFactory, profileValidator, persistentStateFactory) = CreateBuilderFactory<SampleProfile>(
                stream, 
                BuildOption.Persistent,
                SampleProfileComparer.Default, 
                [new SampleProfile()], 
                [null]);
            
            //We shall be using fluent validator to verify validation function loaded from persistence state
            //So we shall construct both the validation and the persistent validation function in parallel

            //root default branch
            profileValidator.On()
                .WithNull(null).WithEmpty(new SampleProfile())
                .WithComparer(SampleProfileComparer.Default)
                .NotNull().NotEmpty()
                .Apply();
            
            //name branch
            profileValidator.On(p => p.Name).WithNull(null).NotNull().Length(2,75).Apply();

            //Age branch
            profileValidator.On("Age", p => (DateTime.Now.Year - p.DateOfBirth.Year))
                .And().Between(18,65).Apply();


            // ImageUpload branch
            profileValidator.On("ImageUpload", p => new ImageUpload()
            {
                FileName = p.FileName,
                ImageFormat = p.ImageFormat,
                ImageSize = p.ImageSize
            }).Branch(b =>
            {
                b.On().WithNull(null).NotNull().Apply();
                b.On(i => i.FileName).WithNull(null).NotNull().Length(5,128).Apply();
                b.On(i => i.ImageFormat).WithNull(null).NotNull().Apply();
                b.On(i => i.ImageFormat.Length).Equal(3).Apply();
                b.On(i => i.ImageSize).Between(10000, 64000).Apply();
            });

            //building the validator constructed for verification
            var profileValidatorBuild = profileValidator.Build();
            var profileVisitor = profileBuilderFactory.CreateVisitor(profileValidatorBuild);
            profileValidatorBuild.Context.SetPath(string.Empty);
            var expected = profileVisitor.Validate(profileValidatorBuild.ValidationTree.Root, testData);

            //creating a new stream based on the bytes stored older stream
            var buffer = stream.ToArray();
            stream = new MemoryStream(buffer);
            //stream.Flush();
            //stream.Close();
            //stream = new FileStream(@"D:\TestData\functionTest\SampleProfile.json", FileMode.Open);

            //building validation function from saved (to memory stream) state
            var (vfBuilderFactory, vfBuilder, vfPersistentFactory) = CreateBuilderFactory<SampleProfile>(
                   stream, BuildOption.FromPersistence
            );
            var vfBuild = vfBuilder.Build();
            var vfVisitor = profileBuilderFactory.CreateVisitor(vfBuild);
            vfBuild.Context.SetPath(string.Empty);
            var actual = vfVisitor.Validate(vfBuild.ValidationTree.Root, testData);
            
            Assert.Equal(expected.ToHashSet(), actual.ToHashSet());
        }
    }
}
