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
using MValidation.Builder;
using MValidation.Builder.Implementation;
using MValidation.Caching.Memory;
using MValidation.Context;
using MValidation.Context.Implementation;
using MValidation.Entities;
using MValidation.Extensions;
using MValidation.Implementation;
using MValidation.Persistence.Implementation;
using MValidation.Persistence;
using MValidation.Tree;
using MValidation.Tree.Implementation;

namespace MvalidationTest.FrameWorkTest
{
    public class FrameworkIntegrationTest 
    {
        public static ErrorMessageTemplateRegister TemplateRegister => new() ;
        ValidatorBase<SampleProfile> BuildProfileValidator()
        {
            IContextStateFactory contextStateFactory = new ContextStateFactory();
            IContextFactory contextFactory = new ContextFactory(contextStateFactory);
            IValidationTargetFactory targetFactory = new ValidationTargetFactory(contextFactory);
            IValidationTreeFactory treeFactory = new ValidationTreeFactory(targetFactory);
            IValidationRuleFactory ruleFactory = new ValidationRuleFactory(contextFactory,treeFactory);
            IPersistentStateFactory persistentStateFactory = new PersistentStateFactory(contextFactory);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            IBuilderFactory builderFactory = new BuilderFactory(contextFactory, treeFactory, ruleFactory, persistanceFactory);

            var addressValidator = new ValidatorBase<Address>(builderFactory);
            addressValidator.On().WithNull(null).WithComparer(AddressComparer.Default)
                .NotNull().Apply();
            addressValidator.On("PostalCode", e => e.PostalCode).Branch(b =>
            {
                b.On().WithNull(null).NotNull().Apply();
                b.On(s => s.Length).Equal(5).Apply();
            });
            addressValidator.On(e => e.Street).WithNull(null).NotNull().Length(5,50).Apply();
            addressValidator.On(e => e.Country).WithNull(null).NotNull().Length(5,50).Apply();
            addressValidator.On(e => e.City).WithNull(null).NotNull().Length(2,75).Apply();
            var addressExtension = addressValidator.Build();

            var profileValidator = new ValidatorBase<SampleProfile>(builderFactory);
            profileValidator.On()
                .WithNull(null).WithEmpty(new SampleProfile())
                .WithComparer(SampleProfileComparer.Default)
                .NotNull().NotEmpty()
                .Apply();
            profileValidator.On(p => p.Name)
                .WithNull(null)
                .NotNull().Length(2,75)
                .Apply();
            profileValidator.On("Age", p => (DateTime.Now.Year - p.DateOfBirth.Year))
                .And().Between(18,65).Apply();
            profileValidator.On("ImageUpload", p => new ImageUpload())
                .Map(i => i.FileName, p => p.FileName)
                .Map(i => i.ImageFormat, p => p.ImageFormat)
                .Map(i => i.ImageSize, p => p.ImageSize)
                .Branch(b =>
                {
                    b.On().WithNull(null).NotNull().Apply();
                    b.On(i => i.FileName).WithNull(null).NotNull().Length(5,128).Apply();
                    b.On(i => i.ImageFormat).WithNull(null).NotNull().Apply();
                    b.On(i => i.ImageFormat.Length).Equal(3).Apply();
                    b.On(i => i.ImageSize).Between(10000,64000).Apply();
                });
            profileValidator.On("Address", p => new Address())
                .Map(a => a.Country, b => b.Country)
                .Map(a => a.City, b => b.City)
                .Map(a => a.Street, b => b.Street)
                .Map(a => a.PostalCode, b => b.PostalCode)
                .Extend(addressExtension);
            return profileValidator;
        }


        void ParseError(ref List<string> errors, string template, Dictionary<string,object> parameters)
        {

            var templateMetadata = TemplateFormatMetadata.Build(template);
            var format = templateMetadata.MessageFormat;
            var msgParams = templateMetadata.ParameterNames.Select(p => parameters[p]).ToArray();
            errors.Add(string.Format(format, msgParams));
        }

        [Fact]
        public void BuildDefaultBranchTest()
        {
            IContextStateFactory contextStateFactory = new ContextStateFactory();
            IContextFactory contextFactory = new ContextFactory(contextStateFactory);
            IValidationTargetFactory targetFactory = new ValidationTargetFactory(contextFactory);
            IValidationTreeFactory treeFactory = new ValidationTreeFactory(targetFactory);
            IValidationRuleFactory ruleFactory = new ValidationRuleFactory(contextFactory, treeFactory);
            IPersistentStateFactory persistentStateFactory = new PersistentStateFactory(contextFactory);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            IBuilderFactory builderFactory = new BuilderFactory(contextFactory, treeFactory, ruleFactory, persistanceFactory);

            var validator = new ValidatorBase<SampleProfile>(builderFactory);
            validator.On().WithNull(null).NotNull().Apply();
            var result = validator.Build();
            var provider = result.Context.GetProvider<SampleProfile>();
            Assert.True(provider.IsNull(null));
        }

        [Fact]
        public void BuildTest()
        {
            var validator = BuildProfileValidator();
            var validatorBuild = validator.Build();
        }


        [Theory]
        [ClassData(typeof(TestDatasource))]
        public void ValidateTest(SampleProfile profile)
        {
            /*
             * NotNull rules:
             * Address, Address.PostalCode, Address.Street, Address.Country, Address.City
             * SampleProfile, Name, ImageUpload, ImageUpload.FileName, ImageUpload.ImageFormat, 
             * MinMaxRule
             * Address.Street.Length(5,5), Address.PostalCode.Length(5,50), Address.Country.Length(5,50),
             * Address.City.Length(2,75), Name.Length(2,75),
             * Age(18,65), ImageUpload.FileName.Length(5,128), ImageUpload.ImageFormat.Length(3,3),
             * ImageUpload.ImageSize.Length(10000,64000),
             */
            string notNullTemplate = new NotNullValidationRule<int>().DefaultErrorMessage;
            string lengthTemplate = new LengthValidationRule<string,char>().DefaultErrorMessage;
            string notEmptyTemplate = new NotEmptyValidationRule<string>().DefaultErrorMessage;
            string minMaxTemplate = new MinMaxValidationRule<string>().DefaultErrorMessage;
            string notEqualTemplate = new NotEqualValidationRule<int>(5).DefaultErrorMessage;
            string equalTemplate = new EqualValidationRule<int>(5).DefaultErrorMessage;
            // Prepare test data
            var address = new Address() { City = profile.City, Country = profile.Country, PostalCode = profile.PostalCode, Street = profile.Street } ?? null;
            var imageUpload = new ImageUpload() { FileName = profile.FileName, ImageFormat = profile.ImageFormat, ImageSize = profile.ImageSize } ?? null;
            var age = (DateTime.Now.Year - profile?.DateOfBirth.Year) ?? default;
            List<string> expectedErrors = new List<string>();
            if (address == null) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "Address" } });
            if ((address == null) || (address.PostalCode == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "Address.PostalCode" } });
            if ((address == null) || (address.PostalCode == null) || (address.PostalCode.Length != 5)) ParseError(ref expectedErrors, equalTemplate, new Dictionary<string, object>() { { "PropertyName", "Address.PostalCode.Length" }, { "ComparisonValue", 5 } });
            if ((address == null) || (address.Street == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "Address.Street" } });
            if ((address == null) || (address.Street == null) || (address.Street.Length < 5) || (address.Street.Length >=50)) 
                ParseError(ref expectedErrors, lengthTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "Address.Street" }, { "MinimumLength" ,5 },
                    { "MaximumLength", 50},{ "TotalLength", (address!.Street == null) ? 0 : address.Street.Length }
                });
            if ((address == null) || (address.Country == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "Address.Country" } });
            if ((address == null) || (address.Country == null) || (address.Country.Length < 5) || (address.Country.Length >= 50))
                ParseError(ref expectedErrors, lengthTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "Address.Country" }, { "MinimumLength" ,5 },
                    { "MaximumLength", 50},{ "TotalLength", (address!.Country == null) ? 0 : address.Country.Length }
                });
            if ((address == null) || (address.City == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "Address.City" } });
            if ((address == null) || (address.City == null) || (address.City.Length < 2) || (address.City.Length >= 75))
                ParseError(ref expectedErrors, lengthTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "Address.City" }, { "MinimumLength" ,2 },
                    { "MaximumLength", 75},{ "TotalLength", (address!.City == null) ? 0 : address.City.Length }
                });
            if (profile == null) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "SampleProfile" } });
            if ((profile == null) || (profile.Name == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "Name" } });
            if ((profile == null) || (profile.Name == null) || (profile.Name.Length < 2) || (profile.Name.Length >= 75))
                ParseError(ref expectedErrors, lengthTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "Name" }, { "MinimumLength" ,2 },
                    { "MaximumLength", 75},{ "TotalLength", (profile == null || profile!.Name == null) ? 0 : profile.Name.Length }
                });
            if ((profile == null) || (age < 18) || (age >= 65))
                ParseError(ref expectedErrors, minMaxTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "Age" }, { "MinimumValue" ,18 },
                    { "MaximumValue", 65},{ "PropertyValue", (profile == null) ? 0 : age}
                });
            if (imageUpload == null) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "ImageUpload" } });
            if ((imageUpload == null) || (imageUpload.FileName == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "ImageUpload.FileName" } });
            if ((imageUpload == null) || (imageUpload.FileName == null) || (imageUpload.FileName.Length < 5) || (imageUpload.FileName.Length >= 128))
                ParseError(ref expectedErrors, lengthTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "ImageUpload.FileName" }, { "MinimumLength" ,5 },
                    { "MaximumLength", 128},{ "TotalLength", (imageUpload!.FileName == null) ? 0 : imageUpload.FileName.Length }
                });
            if ((imageUpload == null) || (imageUpload.ImageFormat == null)) ParseError(ref expectedErrors, notNullTemplate, new Dictionary<string, object>() { { "PropertyName", "ImageUpload.ImageFormat" } });
            if ((imageUpload == null) || (imageUpload.ImageFormat == null) || (imageUpload.ImageFormat.Length != 3))
                ParseError(ref expectedErrors, equalTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "ImageUpload.ImageFormatLength" }, { "ComparisonValue" ,3 } });
            if ((imageUpload == null) || (imageUpload.ImageSize < 10000) || (imageUpload.ImageSize >= 64000))
                ParseError(ref expectedErrors, minMaxTemplate, new Dictionary<string, object>() {
                    { "PropertyName", "ImageUpload.ImageSize" }, { "MinimumValue" ,10000 },
                    { "MaximumValue", 64000},{ "PropertyValue", (imageUpload == null) ? 0 : imageUpload.ImageSize}
                });

            // Build object of test
            var validator = BuildProfileValidator();
            validator.Build();

            // Run test
            var actualErrors = validator.Validate(profile);

            // Verify
            int expectedErrorCount = expectedErrors.Count;
            int actualErrorsCount = actualErrors.Count();
            var expectedErrorSet= expectedErrors.ToHashSet();
            var actualErrorsSet = actualErrors.ToHashSet();
            Assert.Equivalent(expectedErrorSet, actualErrorsSet);
        }
    }
}
