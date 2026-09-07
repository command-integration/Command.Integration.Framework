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

using MValidation.Implementations;
using MValidation.Entities;
using MvalidationTest.Utility;
using System.Linq.Expressions;
using MValidation.Interfaces.Context;
using MValidation.Interfaces.Validators;
using MValidation.Implementations.Builders;
using MValidation.Interfaces.Builders;
using MValidation.Interfaces;
using MValidation.Implementations.Validators;
using MValidation.Implementations.Visitors;

namespace MvalidationTest.ValidationTests
{
    public class ValidatorBuilderTest
    {
        public static TestDatasourceFixture Datasource = new();

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SingleRuleOnDTOTest(bool isNull)
        {
            // Test data
            SampleProfile? testData = isNull ? null : new SampleProfile();
            var expectedResult = ValidationResultHelper.CreateTestResult(!isNull);
            string[] expectedMessage = isNull ? ["SampleProfile is required."] : [];

            // Build test object
            ValidationPackage<SampleProfile> package = ValidationBuilder<SampleProfile>
                .Create()
                .On(target => target
                    .AddComparer(SampleProfileComparer.Default)
                    .AddFactory(() => new SampleProfile())
                    .Apply(new NotNullValidationRule<SampleProfile>()))
                .BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(package.Visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors;

            // Verify
            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SingleRuleOnPropertyTest(bool isEmpty)
        {
            // Test data
            SampleProfile testData = new SampleProfile();
            if (!isEmpty)
            {
                testData.Name = "Name";
            }
            var expectedResult = ValidationResultHelper.CreateTestResult(!isEmpty);
            string[] expectedMessage = isEmpty ? ["Name shall not be empty."] : [];

            // Build test object
            ValidationPackage<SampleProfile> package = ValidationBuilder<SampleProfile>
                .Create()
                .On<string>(
                    transformer => transformer.WithTransformerLambda(s => s.Name),
                    target => target
                        .AddFactory(() => string.Empty)
                        .Apply(new NotEmptyValidationRule<string>()))
                .BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(package.Visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors;

            // Verify
            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }


        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public void RulesOnDTOAndPropertyTest(bool isNull, bool isEmpty)
        {
            // Test data
            SampleProfile testData = isNull ? null : new SampleProfile();
            if (!isNull && !isEmpty)
            {
                testData!.Name = "Name";
            }
            var name = isNull ? null : isEmpty ? string.Empty : testData!.Name;
            var expectedResult = ValidationResultHelper.CreateTestResult(!isNull && !isEmpty);
            List<string> expectedMessage = [];
            if (isNull)
            {
                expectedMessage.AddRange(["SampleProfile is required.", "Name shall not be empty."]);
            }
            else if (isEmpty)
            {
                expectedMessage.Add("Name shall not be empty.");
            }

            // Build test object
            ValidationPackage<SampleProfile> package = ValidationBuilder<SampleProfile>
                .Create()
                .On(target => target
                    .AddComparer(SampleProfileComparer.Default)
                    .AddFactory(() => new())
                    .Apply(new NotNullValidationRule<SampleProfile>()))
                .On<string>(
                    transformer => transformer.WithTransformerLambda(s => s.Name),
                    target => target
                        .AddFactory(() => string.Empty)
                        .Apply(new NotEmptyValidationRule<string>()))
                .BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(package.Visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors;

            // Verify
            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SingleRuleOnNestedValidatorPropertyTest(bool compliant)
        {
            // Test data
            SampleProfile testData = new SampleProfile();
            if (compliant)
            {
                testData.Name = "Name";
            }
            int length = compliant ? 4 : 0;
            int lengthMin = 3;
            int lengthMax = 5;
            var expectedResult = ValidationResultHelper.CreateTestResult(compliant);
            string[] expectedMessage = !compliant ? [$"Name.Length shall be greater than or equal to {lengthMin} but less than {lengthMax}. It is {length}."] : [];

            // Build test object
            ValidationPackage<SampleProfile> package = ValidationBuilder<SampleProfile>
                .Create()
                .On<string>(
                    transformer => transformer.WithTransformerLambda(s => s.Name),
                    target => target
                        .AddFactory(() => string.Empty)
                        .AddValidator(validator => validator
                            .On<int>(
                                transformer => transformer.WithTransformerLambda(s => s.Length),
                                target => target.Apply(new MinMaxValidationRule<int>(), arguments => arguments
                                    .Add(ArgumentName.MinimumValue, lengthMin)
                                    .Add(ArgumentName.MaximumValue, lengthMax)
                                )
                            )
                        )
                ).BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(package.Visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors;

            // Verify
            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }


        [Theory]
        [InlineData("Name", true)]
        [InlineData("Name", false)]
        [InlineData("DateOfBirth", true)]
        [InlineData("DateOfBirth", false)]
        public void SingleRuleWithNoArgumentsOnAPropertyDTOTest(string property, bool isEmpty)
        {
            var testData = new SampleProfile();
            if (property == "Name")
            {
                testData.Name = (isEmpty) ? string.Empty : "Name";
            }
            else
            {
                testData.DateOfBirth = isEmpty ? DateTime.MinValue : DateTime.Now;
            }
            var expectedResult = ValidationResultHelper.CreateTestResult(!isEmpty);
            string[] expectedMessage = isEmpty ? [$"{property} shall not be empty."] : [];

            // Build test object
            var builder = ValidationBuilder<SampleProfile>
                .Create();
            if (property == "Name")
                builder
                    .On<string>(
                        transformOptions => transformOptions.WithTransformerLambda(s => s.Name),
                        target => target
                            .AddFactory(() => string.Empty)
                            .Apply(new NotEmptyValidationRule<string>()));
            else
                builder
                    .On<DateTime>(
                        transformOptions => transformOptions.WithTransformerLambda(s => s.DateOfBirth),
                        target => target
                            .AddFactory(() => DateTime.MinValue)
                            .Apply(new NotEmptyValidationRule<DateTime>()));
            ValidationPackage<SampleProfile> package = builder.BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(package.Visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors;

            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }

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
            mockRule.Setup(m => m.DefaultErrorMessage)
                .Returns("{PropertyName} is required.");
            var package = ValidationBuilder<SampleProfile>
                .Create()
                .On<ImageUpload>(
                    transformOptions => transformOptions
                    .WithPathAndTransformerLambda("ImageUpload",
                        ((Expression<Func<SampleProfile, ImageUpload>>)((s) => new ImageUpload()))
                            .Map(i => i.FileName, s => s.FileName)
                            .Map(i => i.ImageFormat, s => s.ImageFormat)
                            .Map(i => i.ImageSize, s => s.ImageSize)),
                    targetBuilder => targetBuilder
                        .AddComparer(ImageUploadComparer.Default)
                        .AddFactory(() => new())
                        .Apply(mockRule.Object))
                .BuildPackage();

            //run test
            package.Context.Subject = testData;
            package.Validator.Accept(package.Visitor);
            var actual = ValidationResultHelper.CreateTestResult(package.Visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = package.Visitor.Errors.ToArray();

            //verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void RollupAddressTest(SampleProfile profile)
        {
            // Test data
            Random rnd = new Random();
            SampleProfile? testData = (rnd.Next(5) == 0) ? null : profile;
            var address = testData == null ? null : new Address()
            {
                City = testData.City,
                Street = testData.Street,
            };
            int streetLength = (testData == null || testData.Street == null) ? 0 : testData.Street.Length;
            int streetLengthMin = 20;
            int streetLengthMax = 50;
            var errors = new string[]
            {
                    "SampleProfile is required.",
                    "Address is required.",
                    "Address.Street is required.",
                    $"Address.Street.Length shall be greater than or equal to {streetLengthMin} but less than {streetLengthMax}. It is {streetLength}."
            };
            var expectedResult = ValidationResultHelper.CreateTestResult(
                testData != null && testData.Street != null
                && testData.Street.Length >= streetLengthMin && testData.Street.Length < streetLengthMax);
            List<string> expectedMessage = [];
            if (testData == null) expectedMessage.Add(errors[0]);
            if (address == null) expectedMessage.Add(errors[1]);
            if (address == null || address.Street == null) expectedMessage.Add(errors[2]);
            if (address == null || address.Street == null
                || address.Street.Length < streetLengthMin
                || address.Street.Length >= streetLengthMax) expectedMessage.Add(errors[3]);

            //Building test object
            var package = ValidationBuilder<SampleProfile>
                .Create()
                .On(target => target
                    .AddComparer(SampleProfileComparer.Default)
                    .AddFactory(() => new SampleProfile())
                    .Apply(new NotNullValidationRule<SampleProfile>()))
                .On<Address>(transform => transform
                    .WithPathAndTransformerLambda(
                        "Address",
                        ((Expression<Func<SampleProfile, Address>>)((s) => new Address()))
                            .Map(a => a.Street, s => s.Street)
                    ), target => target
                        .AddValidator(validator => validator
                            .On(target => target
                                .AddFactory(() => new())
                                .AddComparer(AddressComparer.Default)
                                .Apply(new NotNullValidationRule<Address>()))
                            .On<string>(
                                transformOptions => transformOptions.WithTransformerLambda(address => address.Street),
                                target => target
                                    .AddValidator(validator => validator
                                        .On(target => target
                                            .AddFactory(() => string.Empty)
                                            .Apply(new NotNullValidationRule<string>()))
                                        .On<int>(
                                            transform => transform.WithTransformerLambda(street => street.Length),
                                            target => target.Apply(
                                                new MinMaxValidationRule<int>(),
                                                arguments => arguments
                                                    .Add(ArgumentName.MinimumValue, streetLengthMin)
                                                    .Add(ArgumentName.MaximumValue, streetLengthMax)
                                            )
                                        )
                                    )
                            )
                        )
                )
                .BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors.ToArray();

            // Verify
            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);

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
            int imageFormatLengthMin = 3, imageFormatLengthMax = 5;
            int cityLengthMin = 0, cityLengthMax = 25;
            int streetLengthMin = 0, streetLengthMax = 25;
            long imageSizeMin = 20000, imageSizeMax = 50000;
            DateTime dateOfBirthMin = DateTime.Now.AddYears(-65), dateOfBirthMax = DateTime.Now.AddYears(-18);
            var expectedResult = ValidationResultHelper.CreateTestResult(
                testData != null && testData.ImageFormat != null
                && testData.ImageFormat.Length >= imageFormatLengthMin && testData.ImageFormat.Length < imageFormatLengthMax
                && testData.City != null && testData.City.Length >= cityLengthMin && testData.City.Length < cityLengthMax
                && testData.ImageSize >= imageSizeMin && testData.ImageSize < imageSizeMax
                && testData.DateOfBirth >= dateOfBirthMin
                && testData.DateOfBirth < dateOfBirthMax
                && testData.Street != null && testData.Street.Length >= streetLengthMin
                && testData.Street.Length < streetLengthMax
                && testData.PostalCode != null && testData.PostalCode.Length > 0);

            List<string> expectedMessage = [];
            if (imageFormatLength < imageFormatLengthMin || imageFormatLength >= imageFormatLengthMax)
            {
                expectedMessage.Add($"ImageUpload.ImageFormat.Length shall be greater than or equal to 3 but less than 5. It is {imageFormatLength}.");
            }
            if (cityLength < cityLengthMin || cityLength >= cityLengthMax)
            {
                expectedMessage.Add($"Address.City.Length shall be greater than or equal to 0 but less than 25. It is {cityLength}.");
            }
            if (streetLength < streetLengthMin || streetLength >= streetLengthMax)
            {
                expectedMessage.Add($"Address.Street.Length shall be greater than or equal to 0 but less than 25. It is {streetLength}.");
            }
            if (imageSize < imageSizeMin || imageSize >= imageSizeMax)
            {
                expectedMessage.Add($"ImageUpload.ImageSize shall be greater than or equal to {imageSizeMin} but less than {imageSizeMax}. It is {imageSize}.");
            }
            if (age < dateOfBirthMin || age >= dateOfBirthMax)
            {
                expectedMessage.Add($"DateOfBirth shall be greater than or equal to {dateOfBirthMin} but less than {dateOfBirthMax}. It is {age}.");
            }
            if (address == null)
            {
                expectedMessage.Add($"Address is required.");
            }
            if (string.IsNullOrEmpty(postalCode))
            {
                expectedMessage.Add($"Address.PostalCode shall not be empty.");
            }
            if (testData == null)
            {
                expectedMessage.Add($"SampleProfile is required.");
            }
            if (imageUpload == null)
            {
                expectedMessage.Add($"ImageUpload is required.");
            }
            if (string.IsNullOrEmpty(imageFormat))
            {
                expectedMessage.Add($"ImageUpload.ImageFormat shall not be empty.");
            }

            //Building test object
            //Standalone address validation
            var addressPackage = ValidationBuilder<Address>
                .Create()
                .On(provider => provider
                    .AddComparer(AddressComparer.Default)
                    .AddFactory(() => new Address())
                    .Apply(new NotNullValidationRule<Address>()))
                .On<string>(
                    transformer => transformer.WithTransformerLambda(a => a.City),
                    target => target.AddValidator(validator => validator
                        .On<int>(
                            transform => transform.WithTransformerLambda(s => s.Length),
                            target => target.Apply(new MinMaxValidationRule<int>(), arguments => arguments
                                .Add(ArgumentName.MinimumValue, cityLengthMin)
                                .Add(ArgumentName.MaximumValue, cityLengthMax))
                        )
                    )
                ).On<string>(
                    transformer => transformer.WithTransformerLambda(a => a.Street),
                    target => target.AddValidator(validator => validator
                        .On<int>(
                            transform => transform.WithTransformerLambda(s => s.Length),
                            target => target.Apply(new MinMaxValidationRule<int>(), arguments => arguments
                                .Add(ArgumentName.MinimumValue, streetLengthMin)
                                .Add(ArgumentName.MaximumValue, streetLengthMax))
                        )
                    )
                ).On<string>(
                    transformer => transformer.WithTransformerLambda(a => a.PostalCode),
                    target => target
                        .AddFactory(() => string.Empty)
                        .Apply(new NotEmptyValidationRule<string>())
                ).BuildPackage();

            //root validation
            ValidationPackage<SampleProfile> package = ValidationBuilder<SampleProfile>
                .Create()
                .On(target => target
                    .AddComparer(SampleProfileComparer.Default)
                    .AddFactory(() => new SampleProfile())
                    .Apply(new NotNullValidationRule<SampleProfile>())
                ).On<ImageUpload>(
                    transform => transform
                        .WithPathAndTransformerLambda("ImageUpload", ((Expression<Func<SampleProfile, ImageUpload>>)(s => new ImageUpload()))
                            .Map(i => i.ImageFormat, s => s.ImageFormat)
                            .Map(i => i.ImageSize, s => s.ImageSize)),
                    target => target
                        .AddComparer(ImageUploadComparer.Default)
                        .AddFactory(() => new ImageUpload())
                        .AddValidator(validator => validator
                            .On(target => target.Apply(new NotNullValidationRule<ImageUpload>()))
                            .On<string>(
                                transformer => transformer.WithTransformerLambda(i => i.ImageFormat),
                                target => target
                                    .AddValidator(validator => validator
                                        .On(target => target
                                            .AddFactory(() => string.Empty)
                                            .Apply(new NotEmptyValidationRule<string>()))
                                        .On<int>(
                                            transformer => transformer.WithTransformerLambda(i => i.Length),
                                            target => target.Apply(new MinMaxValidationRule<int>(), arguments => arguments
                                                .Add(ArgumentName.MinimumValue, imageFormatLengthMin)
                                                .Add(ArgumentName.MaximumValue, imageFormatLengthMax))
                                        )
                                    )
                            ).On<long>(
                                transformer => transformer.WithTransformerLambda(i => i.ImageSize),
                                target => target.Apply(new MinMaxValidationRule<long>(), arguments => arguments
                                    .Add(ArgumentName.MinimumValue, imageSizeMin)
                                    .Add(ArgumentName.MaximumValue, imageSizeMax))
                            )
                        )
                    ).On<Address>(
                        transform => transform
                            .WithPathAndTransformerLambda("Address", ((Expression<Func<SampleProfile, Address>>)(s => new Address()))
                                .Map(a => a.City, p => p.City)
                                .Map(a => a.Street, p => p.Street)
                                .Map(a => a.PostalCode, p => p.PostalCode)),
                        target => target
                            .AddValidator(addressPackage)
                    ).On<DateTime>(
                        transform => transform.WithTransformerLambda(s => s.DateOfBirth),
                        target => target
                            .AddFactory(() => DateTime.MinValue)
                            .Apply(new MinMaxValidationRule<DateTime>(), arguments => arguments
                                .Add(ArgumentName.MinimumValue, dateOfBirthMin)
                                .Add(ArgumentName.MaximumValue, dateOfBirthMax))
                    ).BuildPackage();
            IValidationContext context = package.Context;
            ValidationVisitor<SampleProfile> visitor = package.Visitor;
            IValidator<SampleProfile> validator = package.Validator;

            // Run the test
            context.Subject = testData;
            validator.Accept(visitor);
            var actualResult = ValidationResultHelper.CreateTestResult(visitor.Result.All(r => r is ValidationResult.Compliant));
            var actualMessage = visitor.Errors.ToHashSet();

            // Verify
            Assert.Equal(expectedResult, actualResult, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage.ToHashSet(), actualMessage);
        }
    }
}
