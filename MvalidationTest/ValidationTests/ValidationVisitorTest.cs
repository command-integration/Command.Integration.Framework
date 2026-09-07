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
using MValidation;
using MValidation.Implementations.Visitors;
using MValidation.Interfaces.Validators;
using MValidation.Interfaces.Visitors;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    public class ValidationVisitorTest
    {
        public static TestDatasourceFixture Datasource => new();

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnSubjectValidationTarget(SampleProfile profile)
        {
            // Test data
            var rnd = new Random();
            SampleProfile? testData = rnd.Next(5) == 0 ? null : profile;
            var profileNotNullResult = ValidationResultHelper.CreateTestResult(testData != null);
            var errorMessages = new string[] { "SampleProfile is required." };
            var expectedMessage = testData != null ? new string[] { } : errorMessages;

            // building test object
            var mockProfileNotNull = Mocking.CreateRuleWithName<SampleProfile>(ValidationRuleName.NotNull, profileNotNullResult);
            var mockValidationTarget = Mocking.CreateValidationTarget<SampleProfile>([mockProfileNotNull.Object]);
            var mockValidationContext = Mocking.CreateContext(testData);
            var mockErrorMessage = Mocking.CreateErrorMessage(new()
            {
                {ValidationRuleName.NotNull, errorMessages[0] }
            });
            var validationVisitor = new ValidationVisitor<SampleProfile>(
                //testData,
                mockValidationContext.Object,
                mockErrorMessage.Object);

            // running test
            validationVisitor.Visit(mockValidationTarget.Object);
            var actual = ValidationResultHelper.CreateTestResult(
                    !validationVisitor.Result.Any(r => r is ValidationResult.NonCompliant));
            var actualMessage = validationVisitor.Errors;
            // verifying
            Assert.Equal(profileNotNullResult, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);
            mockValidationTarget.Verify(m => m.GetRules(), Times.Once);
            mockProfileNotNull.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockProfileNotNull.Verify(m => m.IsValid(testData), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void RollupTypeValidationTarget(SampleProfile profile)
        {
            // Test data
            var rnd = new Random();
            SampleProfile? testData = rnd.Next(5) == 0 ? null : profile;
            ImageUpload? imageUpload = testData == null ? null : new ImageUpload()
            {
                FileName = testData.FileName,
                ImageFormat = testData.ImageFormat,
                ImageSize = testData.ImageSize
            };

            var imageUploadNotEmptyResult = ValidationResultHelper.CreateTestResult(testData != null &&
                (imageUpload!.ImageFormat != null || imageUpload!.ImageSize != default || imageUpload!.FileName != null));

            var errorMessages = new string[] { "ImageUpload can't be empty." };
            var expectedMessage = imageUploadNotEmptyResult is ValidationResult.Compliant ? new string[] { } : errorMessages;
            // building test object
            var mockTargetTransformer = Mocking.CreateTransformer<SampleProfile, ImageUpload>(imageUpload);
            var mockImageUploadNotEmpty = Mocking.CreateRuleWithName<ImageUpload>(ValidationRuleName.NotEmpty, imageUploadNotEmptyResult);
            var mockValidationTarget = Mocking.CreateValidationTarget<ImageUpload>(
                [mockImageUploadNotEmpty.Object],
                "{ImageUpload}"
                );
            var mockContext = Mocking.CreateContext(testData);
            Mocking.ConfigureTransformerOnContext(testData, mockContext, mockTargetTransformer);
            var mockErrorMessage = Mocking.CreateErrorMessage(new()
            {
                {ValidationRuleName.NotEmpty,errorMessages[0] }
            });
            ValidationVisitor<SampleProfile> validationVisitor = new ValidationVisitor<SampleProfile>(//testData,
                mockContext.Object, mockErrorMessage.Object);

            //Run Test
            validationVisitor.Visit(mockValidationTarget.Object);
            var actual = ValidationResultHelper.CreateTestResult(
                !validationVisitor.Result.Any(r => r is ValidationResult.NonCompliant));
            var actualMessage = validationVisitor.Errors;

            //Verify
            Assert.Equal(imageUploadNotEmptyResult, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualMessage);

            mockTargetTransformer.Verify(m => m.GetTarget(testData), Times.Once);
            mockValidationTarget.Verify(m => m.GetRules(), Times.Once);
            mockImageUploadNotEmpty.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockImageUploadNotEmpty.Verify(m => m.SetContext(mockContext.Object), Times.Once);
            mockImageUploadNotEmpty.Verify(m => m.IsValid(It.IsAny<ImageUpload>()), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnValidator(SampleProfile profile)
        {
            //Test data
            var rnd = new Random();
            SampleProfile? testData = rnd.Next(5) == 0 ? null : profile;

            var sampleProfileNotNullResult = ValidationResultHelper.CreateTestResult(testData != null);
            var nameNotEmptyResult = ValidationResultHelper.CreateTestResult(testData != null && !string.IsNullOrEmpty(testData.Name));
            var profileName = testData == null ? null : profile.Name;
            var expected = ValidationResultHelper.CreateTestResult(
                testData != null && testData.Name != null && !string.IsNullOrEmpty(testData.Name));
            var errorMessages = new string[]
            {
                "SampleProfile is required.",
                "Name can't be empty."
            };
            var expectedMessageList = new List<string> { };
            if (sampleProfileNotNullResult is ValidationResult.NonCompliant)
            {
                expectedMessageList.Add(errorMessages[0]);
            }
            if (nameNotEmptyResult is ValidationResult.NonCompliant)
            {
                expectedMessageList.Add(errorMessages[1]);
            }
            var expectedMessage = expectedMessageList.ToArray();

            //Building test object
            var mockSampleProfileNotNull = Mocking.CreateRuleWithName<SampleProfile>(ValidationRuleName.NotNull, sampleProfileNotNullResult);
            var mockNameNotEmpty = Mocking.CreateRuleWithName<string>(ValidationRuleName.NotEmpty, nameNotEmptyResult);
            var mockIdentityValidationTarget = Mocking.CreateValidationTarget([mockSampleProfileNotNull.Object]);
            var mockNameValidationTarget = Mocking.CreateValidationTarget<string>(
                [mockNameNotEmpty.Object], "Name");
            var mockValidator = Mocking.CreateValidator<SampleProfile>([
                mockIdentityValidationTarget.Object,
                mockNameValidationTarget.Object]);
            var mockNameTransformer = Mocking.CreateTransformer<SampleProfile, string>(profileName);
            var mockContext = Mocking.CreateContext(testData);
            Mocking.ConfigureTransformerOnContext(testData, mockContext, mockNameTransformer);
            var mockErrorMessage = Mocking.CreateErrorMessage(new()
            {
                {ValidationRuleName.NotNull,  errorMessages[0]},
                {ValidationRuleName.NotEmpty, errorMessages[1]},
            });

            ValidationVisitor<SampleProfile> validationVisitor = new ValidationVisitor<SampleProfile>(
                mockContext.Object, mockErrorMessage.Object);

            //Run test
            validationVisitor.Visit(mockValidator.Object);
            var actual = ValidationResultHelper.CreateTestResult(validationVisitor.Result.All(r => r is ValidationResult.Compliant));
            var actualError = validationVisitor.Errors;

            //Verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            Assert.Equal(expectedMessage, actualError);

            mockNameTransformer.Verify(m => m.GetTarget(testData));
            mockValidator.Verify(m => m.GetValidationTargets(), Times.Once());
            mockIdentityValidationTarget.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockIdentityValidationTarget.Verify(m => m.GetRules(), Times.Once());
            mockNameValidationTarget.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockNameValidationTarget.Verify(m => m.GetRules(), Times.Once());
            mockSampleProfileNotNull.Verify(m => m.SetContext(mockContext.Object), Times.Once());
            mockNameNotEmpty.Verify(m => m.SetContext(mockContext.Object), Times.Once());
            mockSampleProfileNotNull.Verify(m => m.IsValid(testData), Times.Once());
            mockNameNotEmpty.Verify(m => m.IsValid(profileName), Times.Once());
        }
    }
}
