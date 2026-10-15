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


using Moq;
using MValidation.Entities;
using MValidation.Implementations;
using MValidation.Implementations.Context;
using MValidation.Implementations.Validators;
using MValidation.Implementations.Visitors;
using MValidation.Interfaces;
using MValidation.Interfaces.Context;
using MValidation.Interfaces.Validators;
using MvalidationTest.Utility;
using System.Linq.Expressions;

namespace MvalidationTest.ValidationTests
{
    public class MultiPropertyRollupIntegrationTest
    {
        public static TestDatasourceFixture Datasource => new();

        [Theory]
        [MemberData(nameof(Datasource))]
        public void RollImageUploadWithValidationVisitorTest(SampleProfile profile)
        {
            //Testdata
            Random rnd = new Random();

            //make 1/5th of the input null
            SampleProfile? testData = rnd.Next(5) == 0 ? null : profile;
            ValidationResult expected = ValidationResultHelper.CreateTestResult(testData != null);
            string[] errors = ["ImageUpload is required."];
            var expectedMessage = testData == null
                ? [errors[0]]
                : Array.Empty<string>();

            //build test object
            var mockRule = Mocking.CreateRuleWithName<ImageUpload>(ValidationRuleName.NotNull, expected);
            mockRule.Setup(m=>m.DefaultErrorMessage)
                .Returns("{PropertyName} is required.");
            var validationTarget = new ValidationTarget<ImageUpload>("ImageUpload", [mockRule.Object]);
            var validator = new Validator<SampleProfile>(new() { { "ImageUpload", validationTarget} });
            var imageUploadContext = new SimpleContextComponent<ImageUpload>("ImageUpload", null, new TargetProvider<ImageUpload>(
                ImageUploadComparer.Default, () => new()), [], [new TemplateParameterRecord("PropertyName", TemplateParameterType.Path, ".")]);
            var composite = new CompositeContextComponent<SampleProfile>("", null, new() { { "ImageUpload",  imageUploadContext } },
                new() { {"ImageUpload", new TargetTransformer<SampleProfile,ImageUpload>(
                    ((Expression<Func<SampleProfile,ImageUpload>>)((s)=>new()))
                        .Map(i=>i.FileName, s=>s.FileName)
                        .Map(i=>i.ImageFormat, s=>s.ImageFormat)
                        .Map(i=>i.ImageSize, s=>s.ImageSize))} }, new TargetProvider<SampleProfile>(), [], []);
            imageUploadContext.Parent = composite;
            var context = new ValidationContext(composite);
            var errorMessageHandler = new ValidationErrorMessageHandler(context);
            errorMessageHandler.LoadTemplates(new() { { ValidationRuleName.NotNull, "{PropertyName} is required." } });
            var visitor = new ValidationVisitor<SampleProfile>(context, errorMessageHandler);
            
            //run test
            context.Subject = testData;
            validator.Accept(visitor);
            var actual = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors.ToArray();

            //verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void RollAddressWithValidatorTest(SampleProfile profile)
        {
            //Test data
            var rnd = new Random();

            //Turn 1/5th of input to null
            var testData = rnd.Next(5) == 0 ? null : profile;
            var address = testData == null ? null : new Address()
            {
                City = testData.City,
                Street = testData.Street,
            };
            var errors = new string[]
            {
                "SampleProfile is required.",
                "Address is required.",
                "Address.Street is required.",
                "Address.Street.Length shall be between 20 and 50."
            };

            var expected = ValidationResultHelper.CreateTestResult(
                testData != null && testData.Street != null
                && testData.Street.Length >= 20 && testData.Street.Length < 50);

            var testDataNotNullResult = ValidationResultHelper.CreateTestResult(
                testData != null);

            var addressNotNullResult = ValidationResultHelper.CreateTestResult(
                address != null);

            var streetNotNullResult = ValidationResultHelper.CreateTestResult(
                address != null && address.Street != null);

            var streetLengthMinMaxResult = ValidationResultHelper.CreateTestResult(
                address != null && address.Street != null &&
                address.Street.Length >= 20 && address.Street.Length < 50);

            var expectedMessage = new List<string>();
            if (testDataNotNullResult is ValidationResult.NonCompliant)
            {
                expectedMessage.Add(errors[0]);
            }
            if (addressNotNullResult is ValidationResult.NonCompliant)
            {
                expectedMessage.Add(errors[1]);
            }
            if (streetNotNullResult is ValidationResult.NonCompliant)
            {
                expectedMessage.Add(errors[2]);
            }
            if (streetLengthMinMaxResult is ValidationResult.NonCompliant)
            {
                expectedMessage.Add(errors[3]);
            }

            //Building test object
            var testDataNotNullMock = Mocking.CreateRuleWithName<SampleProfile>(ValidationRuleName.NotNull, testDataNotNullResult);

            var mapper = new TargetTransformer<SampleProfile, Address>(
                ((Expression<Func<SampleProfile, Address>>)(s => new Address()))
                    .Map(a => a.City, p => p.City)
                    .Map(a => a.Street, p => p.Street));

            var addressNotNullMock = Mocking.CreateRuleWithName<Address>(ValidationRuleName.NotNull, addressNotNullResult);
            var streetNotNullMock = Mocking.CreateRuleWithName<string>(ValidationRuleName.NotNull, streetNotNullResult);
            var streetLengthMinMaxMock = Mocking.CreateRuleWithName<int>(ValidationRuleName.MinMax, streetLengthMinMaxResult);
            var mockAddressProvider = Mocking.CreateTargetProvider(AddressComparer.Default, a => a == null);
            var mockContext = Mocking.CreateContext(testData);
            Mocking.ConfigureNamedArgument<int>(mockContext, new()
            {
                {ArgumentName.MinimumValue, 20 },
                {ArgumentName.MaximumValue, 50 }
            }, ValidationRuleName.MinMax);
            Mocking.ConfigureProviderOnContext(mockContext, mockAddressProvider);
            Mocking.ConfigureTransformerOnContext(testData, mockContext, mapper);
            var mockErrorMessage = Mocking.CreateErrorMessage(new()
            {
                {
                    "", new Dictionary<ValidationRuleName, string>()
                    {
                        {ValidationRuleName.NotNull, errors[0] }
                    }
                },
                {
                    "{Address}", new Dictionary<ValidationRuleName, string>()
                    {
                        {ValidationRuleName.NotNull, errors[1] }
                    }

                },
                {
                    "{Address}.Street", new Dictionary<ValidationRuleName, string>()
                    {
                        {ValidationRuleName.NotNull, errors[2] }
                    }
                },
                {
                    "{Address}.Street.Length", new Dictionary<ValidationRuleName, string>()
                    {
                        {ValidationRuleName.MinMax, errors[3] }
                    }
                }
            }, mockContext.Object);
            var streetLengthValidationTarget = new ValidationTarget<int>("Length", [streetLengthMinMaxMock.Object]);
            var streetValidator = new Validator<string>(new() { { "Length", streetLengthValidationTarget } });
            var streetValidationTarget = new ValidationTarget<string>("Street", [streetNotNullMock.Object, streetValidator]);
            var addressValidator = new Validator<Address>(new() { { "Street", streetValidationTarget } });
            var addressValidationTarget = new ValidationTarget<Address>("{Address}", [
                addressNotNullMock.Object, addressValidator]);
            var sampleProfileValidationTarget = new ValidationTarget<SampleProfile>("", [testDataNotNullMock.Object]);
            IValidator<SampleProfile> validator = new Validator<SampleProfile>(new() {
                {"", sampleProfileValidationTarget },
                { "{Address}", addressValidationTarget } 
            });
            var visitor = new ValidationVisitor<SampleProfile>(/*testData, */mockContext.Object, mockErrorMessage.Object);

            // Run test
            validator.Accept(visitor);
            var actual = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors.ToArray();

            // verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage.ToArray(), actualMessage);

            testDataNotNullMock.Verify(m => m.IsValid(testData), Times.Once);
            addressNotNullMock.Verify(m => m.IsValid(It.IsAny<Address>()), Times.Once);
            streetNotNullMock.Verify(m => m.IsValid(It.IsAny<string>()), Times.Once);
            streetLengthMinMaxMock.Verify(m => m.IsValid(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public void ValidatorTargetThrowsExceptionWhenConstructedWithAnother()
        {
            var mockValidationTargetToAdd = new Mock<IValidationTarget<Address>>();
            Assert.Throws<ArgumentException>(() => new
                ValidationTarget<Address>(
                    "{Address}",
                    [mockValidationTargetToAdd.Object]));
        }

        [Fact]
        public void ValidationTargetThrowsExceptionWhenAnOtherValidationTargetIsAmongRulesAndValidators()
        {
            var mockValidationTargetToAdd =
                new Mock<IValidationTarget<SampleProfile>>();
            var mockProfileRule = new Mock<IValidationRule<SampleProfile>>();
            Assert.Throws<ArgumentException>(() => new ValidationTarget<SampleProfile>("", [mockProfileRule.Object, mockValidationTargetToAdd.Object]));
        }

        [Fact]
        public void ThrowsExceptionWhenDeepNestingValidationTargetInToAnOther()
        {
            var mockStringValidationTargetToAdd =
                new Mock<IValidationTarget<string>>();
            var mockStringRule = new Mock<IValidationRule<string>>();
            var mockAddressRule = new Mock<IValidationRule<Address>>();
            var validationStringTarget = new ValidationTarget<string>("Name", [mockStringRule.Object]);
            Assert.Throws<ArgumentException>(() => new ValidationTarget<Address>("{Address}", [mockAddressRule.Object, mockStringValidationTargetToAdd.Object]));
        }
        [Fact]
        public void ValidatorThrowsArgumentExceptionWhenValidationTargetAddedToValidator()
        {
            var mockValidationTarget = new Mock<IValidationTarget<Address>>();
            var mockRule = new Mock<IValidationRule<Address>>();
            Assert.Throws<ArgumentException>(() => new Validator<SampleProfile>(new() {
                {
                    "Address", mockValidationTarget.Object
                },
                {
                    "SomeRule", mockRule.Object

                }
            }));
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void CompleteIntegrationTest(SampleProfile profile)
        {
            var rnd = new Random();

            //Turn 1/5th of input to null
            var testData = rnd.Next(5) == 0 ? null : profile;
            var imageFormat = testData == null ? null : testData.ImageFormat;
            var imageFormatLength = testData == null || testData.ImageFormat == null ? default : testData.ImageFormat.Length;
            var cityLength = testData == null || testData.City == null ? default : testData.City.Length;
            var streetLength = testData == null || testData.Street == null ? default : testData.Street.Length;
            var age = testData == null ? default : testData.DateOfBirth;
            var imageSize = testData == null ? default : testData.ImageSize;
            var address = testData == null
                ? null
                : new Address()
                {
                    City = testData.City,
                    Country = testData.Country,
                    PostalCode = testData.PostalCode,
                    Street = testData.Street
                };
            var postalCode = testData == null ? null : testData.PostalCode;
            var imageUpload = testData == null
                ? null
                : new ImageUpload()
                {
                    FileName = testData.FileName,
                    ImageFormat = testData.ImageFormat,
                    ImageSize = testData.ImageSize
                };

            var expected = ValidationResultHelper.CreateTestResult(
                testData != null && testData.ImageFormat != null
                && testData.ImageFormat.Length >= 3 && testData.ImageFormat.Length < 5
                && testData.City != null && testData.City.Length >= 0 && testData.City.Length < 25
                && testData.ImageSize >= 20000 && testData.ImageSize < 50000
                && testData.DateOfBirth >= DateTime.Now.AddYears(-65)
                && testData.DateOfBirth < DateTime.Now.AddYears(-18)
                && testData.Street != null && testData.Street.Length >= 0
                && testData.Street.Length < 25
                && testData.PostalCode != null && testData.PostalCode.Length > 0);

            var templates = new Dictionary<ValidationRuleName, string>(){
                { ValidationRuleName.NotNull , "{PropertyName} is required."},
                { ValidationRuleName.NotEmpty , "{PropertyName} shall not be empty."},
                { ValidationRuleName.MinMax, "{PropertyName} shall be greater than or equal to {MinimumValue} but " +
                    "less than {MaximumValue}. It is {PropertyValue}."}
            };

            //build test object
            //creating rules 
            var imageFormatLengthRule = new MinMaxValidationRule<int>();
            var cityLengthRule = new MinMaxValidationRule<int>();
            var streetLengthRule = new MinMaxValidationRule<int>();
            var ageRule = new MinMaxValidationRule<DateTime>();
            var imageSizeRule = new MinMaxValidationRule<long>();
            var addressNotNullRule = new NotNullValidationRule<Address>();
            var postalCodeNotEmptyRule = new NotEmptyValidationRule<string>();
            var profileNotNullRule = new NotNullValidationRule<SampleProfile>();
            var imageUploadNotNullRule = new NotNullValidationRule<ImageUpload>();
            var imageFormatNotEmptyRule = new NotEmptyValidationRule<string>();

            // create explicit validator rule for Address
            var cityLengthTarget = new ValidationTarget<int>("Length", [cityLengthRule]);
            var cityValidator = new Validator<string>(new() { {"Length", cityLengthTarget } } );
            var streetLengthTarget = new ValidationTarget<int>("Length", [streetLengthRule]);
            var streetValidator = new Validator<string>(new() { { "Length", streetLengthTarget} });
            var cityTarget = new ValidationTarget<string>("City", [cityValidator]);
            var streetTarget = new ValidationTarget<string>("Street", [streetValidator]);
            var postalCodeTarget = new ValidationTarget<string>("PostalCode", [postalCodeNotEmptyRule]);
            var addressTarget = new ValidationTarget<Address>("", [addressNotNullRule]);
            var addressValidator = new Validator<Address>(new() {
                { "", addressTarget },
                { "City", cityTarget },
                { "Street", streetTarget },
                { "PostalCode", postalCodeTarget }
            });

            var imageFormatLengthTarget = new ValidationTarget<int>("Length", [imageFormatLengthRule]);
            var imageFormatValidator = new Validator<string>(new(){
                { "", imageFormatLengthTarget },
                { "Length", imageFormatLengthTarget }
            });
            var imageFormatTarget = new ValidationTarget<string>("ImageFormat", [imageFormatNotEmptyRule, imageFormatValidator]);
            var imageSizeTarget = new ValidationTarget<long>("ImageSize", [imageSizeRule]);
            var imageUploadTarget = new ValidationTarget<ImageUpload>("", [imageUploadNotNullRule]);
            var imageUploadValidator = new Validator<ImageUpload>(new() {
                { "", imageUploadTarget },
                { "ImageFormat", imageFormatTarget },
                { "ImageSize", imageSizeTarget }
            });
            var imageUploadNestingTarget = new ValidationTarget<ImageUpload>("{ImageUpload}", [imageUploadValidator]);
            var addressNestingTarget = new ValidationTarget<Address>("{Address}", [addressValidator]); 
            var dateOfBirthTarget = new ValidationTarget<DateTime>("DateOfBirth", [ageRule]);
            var profileTarget = new ValidationTarget<SampleProfile>("", [profileNotNullRule]);
            // create the root validator
            ///TODO: A temporary fix to a bug in handling RollingUp objects. Review this when actual resolution to the bug is ready
            var rootValidator = new Validator<SampleProfile>(new() {
                { "", profileTarget },
                { "{ImageUpload}", imageUploadNestingTarget }, 
                { "{Address}", addressNestingTarget },
                {"DateOfBirth", dateOfBirthTarget }
            });

            var imageUploadMapper = new TargetTransformer<SampleProfile, ImageUpload>(
                    ((Expression<Func<SampleProfile, ImageUpload>>)(s => new ImageUpload()))
                        .Map(i => i.ImageFormat, p => p.ImageFormat)
                        .Map(i => i.ImageSize, p => p.ImageSize));

            var addressMapper = new TargetTransformer<SampleProfile, Address>(
                ((Expression<Func<SampleProfile, Address>>)(s => new Address()))
                    .Map(a => a.City, p => p.City)
                    .Map(a => a.Street, p => p.Street)
                    .Map(a => a.PostalCode, p => p.PostalCode));

            // setting up transformers
            var transformers = new Dictionary<string, ITargetTransformer>() {
                {"{ImageUpload}", imageUploadMapper },
                {"{Address}", addressMapper },
                {"City.Length", new TargetTransformer<string,int>(s=>s.Length) },
                {"Street.Length", new TargetTransformer<string,int>(s=>s.Length) },
                {"PostalCode", new TargetTransformer<Address,string>(a=>a.PostalCode) },
                {"{ImageUpload}.ImageFormat", new TargetTransformer<ImageUpload, string>(i=>i.ImageFormat) },
                {"{ImageUpload}.ImageFormat.Length", new TargetTransformer<string,int>(s=>s.Length) },
                {"{ImageUpload}.ImageSize", new TargetTransformer<ImageUpload, long>(i=>i.ImageSize) },
                {"DateOfBirth", new TargetTransformer<SampleProfile,DateTime>(p=>p.DateOfBirth) }
            };

            // setting up named arguments
            List<ArgumentRecord> arguments = [
                new ArgumentRecord("{ImageUpload}.ImageFormat.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, 3 ),
                new ArgumentRecord("{ImageUpload}.ImageFormat.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, 5 ),
                new ArgumentRecord("City.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, 0 ),
                new ArgumentRecord("City.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, 25 ),
                new ArgumentRecord("Street.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, 0 ),
                new ArgumentRecord("Street.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, 25 ),
                new ArgumentRecord("{ImageUpload}.ImageSize", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, (long)20000 ),
                new ArgumentRecord("{ImageUpload}.ImageSize", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, (long)50000 ),
                new ArgumentRecord("DateOfBirth", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, DateTime.Now.AddYears(-65) ),
                new ArgumentRecord("DateOfBirth", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, DateTime.Now.AddYears(-18) ),
            ];
            List<string> expectedMessage = [];
            if (imageFormatLength < (int)arguments[0].Value || imageFormatLength >= (int)arguments[1].Value)
            {
                expectedMessage.Add($"{{ImageUpload}}.ImageFormat.Length shall be greater than or equal to 3 but less than 5. It is {imageFormatLength}.");
            }
            if (cityLength < (int)arguments[2].Value || cityLength >= (int)arguments[3].Value)
            {
                expectedMessage.Add($"{{Address}}.City.Length shall be greater than or equal to 0 but less than 25. It is {cityLength}.");
            }
            if (streetLength < (int)arguments[4].Value || streetLength >= (int)arguments[5].Value)
            {
                expectedMessage.Add($"{{Address}}.Street.Length shall be greater than or equal to 0 but less than 25. It is {streetLength}.");
            }
            if (imageSize < (long)arguments[6].Value || imageSize >= (long)arguments[7].Value)
            {
                expectedMessage.Add($"{{ImageUpload}}.ImageSize shall be greater than or equal to {arguments[6].Value} but less than {arguments[7].Value}. It is {imageSize}.");
            }
            if (age < (DateTime)arguments[8].Value || age >= (DateTime)arguments[9].Value)
            {
                expectedMessage.Add($"DateOfBirth shall be greater than or equal to {arguments[8].Value} but less than {arguments[9].Value}. It is {age}.");
            }
            if (address == null)
            {
                expectedMessage.Add($"{{Address}} is required.");
            }
            if (string.IsNullOrEmpty(postalCode))
            {
                expectedMessage.Add($"{{Address}}.PostalCode shall not be empty.");
            }
            if (testData == null)
            {
                expectedMessage.Add($"SampleProfile is required.");
            }
            if (imageUpload == null)
            {
                expectedMessage.Add($"{{ImageUpload}} is required.");
            }
            if (string.IsNullOrEmpty(imageFormat))
            {
                expectedMessage.Add($"{{ImageUpload}}.ImageFormat shall not be empty.");
            }

            List<ITargetProvider> targetProviders = [
                    new TargetProvider<SampleProfile>(SampleProfileComparer.Default,()=>new SampleProfile()),
                    new TargetProvider<ImageUpload>(ImageUploadComparer.Default, ()=> new ImageUpload()),
                    new TargetProvider<Address>(AddressComparer.Default, ()=> new Address()),
                    new TargetProvider<int>(()=>int.MaxValue),
                    new TargetProvider<string>(()=>string.Empty),
                    new TargetProvider<long>(()=>long.MinValue),
                    new TargetProvider<DateTime>(()=>DateTime.MinValue),
            ];

            // setting up template parameters
            var templateParameters = new List<TemplateParameterRecord>()
            {
                new TemplateParameterRecord("PropertyName", TemplateParameterType.Path, "."),
                new TemplateParameterRecord("MinimumValue", TemplateParameterType.Argument, null, new ArgumentRecord(null, ArgumentType.Constant,ValidationRuleName.MinMax, ArgumentName.MinimumValue, null)),
                new TemplateParameterRecord("MaximumValue", TemplateParameterType.Argument, null, new ArgumentRecord(null, ArgumentType.Constant,ValidationRuleName.MinMax, ArgumentName.MaximumValue, null)),
                new TemplateParameterRecord("PropertyValue", TemplateParameterType.Target, ".")
            };

            var cityLengthContext = new SimpleContextComponent<int>("Length", null, (TargetProvider<int>)targetProviders[3],
                [arguments[2], arguments[3]], templateParameters);
            var cityContext = new CompositeContextComponent<string>("City", null, new() { { "Length", cityLengthContext } },
                new() { { "Length", transformers["City.Length"] } }, (TargetProvider<string>)targetProviders[4], [], []);
            var streetLengthContext = new SimpleContextComponent<int>("Length", null, (TargetProvider<int>)targetProviders[3],
                [arguments[4], arguments[5]], templateParameters);
            var streetContext = new CompositeContextComponent<string>("Street", null, new() { { "Length", streetLengthContext } },
                new() { { "Length", transformers["Street.Length"] } }, (TargetProvider<string>)targetProviders[4], [], []);
            var postalCodeContext = new SimpleContextComponent<string>("PostalCode", null, (TargetProvider<string>)targetProviders[4],
                [], [templateParameters[0]]);
            var addressContext = new CompositeContextComponent<Address>("{Address}", null, new() {
                {"City", cityContext},
                {"Street", streetContext },
                {"PostalCode", postalCodeContext},
            }, new() {
                { "City", new TargetTransformer<Address, string>(s=>s.City)},
                { "Street", new TargetTransformer<Address, string>(s=>s.Street)},
                { "PostalCode", transformers["PostalCode"] }
            }, (TargetProvider<Address>)targetProviders[2], [], [templateParameters[0]]);
            var imageFormatLengthContext = new SimpleContextComponent<int>("Length", null, (TargetProvider<int>)targetProviders[3],
                [arguments[0], arguments[1]], templateParameters);
            var imageFormatComposite = new CompositeContextComponent<string>("ImageFormat", null, new() { { "Length", imageFormatLengthContext } },
                new() { { "Length", new TargetTransformer<string, int>(s => s.Length) } }, (TargetProvider<string>)targetProviders[4],
                [], [templateParameters[0]]);
            var imageSizeContext = new SimpleContextComponent<long>("ImageSize", null, (TargetProvider<long>)targetProviders[5],
                [arguments[6], arguments[7]], templateParameters);
            var imageUploadContext = new CompositeContextComponent<ImageUpload>("{ImageUpload}", null, new()
            {
                {"ImageFormat", imageFormatComposite },
                {"ImageSize", imageSizeContext }
            }, new()
            {
                {"ImageFormat", transformers["{ImageUpload}.ImageFormat"] },
                {"ImageSize", transformers["{ImageUpload}.ImageSize"] }
            }, (TargetProvider<ImageUpload>)targetProviders[1], [], [templateParameters[0]]);
            var ageContext = new SimpleContextComponent<DateTime>("DateOfBirth", null, (TargetProvider<DateTime>)targetProviders[6],
                [arguments[8], arguments[9]], templateParameters);
            var profileContext = new CompositeContextComponent<SampleProfile>("", null, new()
            {
                {"{ImageUpload}", imageUploadContext },
                {"{Address}", addressContext },
                {"DateOfBirth", ageContext }
            }, new()
            {
                {"{ImageUpload}", transformers["{ImageUpload}"] },
                {"{Address}", transformers["{Address}"] },
                {"DateOfBirth", transformers["DateOfBirth"] }
            }, (TargetProvider<SampleProfile>)targetProviders[0], [], [templateParameters[0]]);
            var context = new ValidationContext(profileContext);
            var errorMessage = new ValidationErrorMessageHandler(context);
            errorMessage.LoadTemplates(templates);
            var visitor = new ValidationVisitor<SampleProfile>(context, errorMessage);

            //run test 
            context.Subject = testData;
            rootValidator.Accept(visitor);
            var actual = ValidationResultHelper.CreateTestResult(
                visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors.ToArray();
            
            //verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage.ToHashSet(), actualMessage.ToHashSet());
        }
    }
}
