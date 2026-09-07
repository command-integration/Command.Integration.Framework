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
using MValidation.Implementations;
using MValidation.Implementations.Visitors;
using MValidation.Interfaces.Context;
using MValidation.Interfaces.Visitors;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    public class ContextProvisionTest
    {
        public static TestDatasourceFixture Datasource => new();

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnRuleTest(SampleProfile profile)
        {
            //Test data
            var rnd = new Random();
            SampleProfile testData = rnd.Next(5) == 0 ? null : profile;
            string name = testData == null ? null : testData.Name;
            var nameNotNull = ValidationResultHelper.CreateTestResult(testData != null && testData.Name != null);

            //Building test object
            var mockNameNotNull = Mocking.CreateRuleWithName<string>(ValidationRuleName.NotNull, nameNotNull);
            var mockValidationContext = Mocking.CreateContext(testData);
            var transformer = Mocking.CreateTransformer<SampleProfile, string>(name);
            Mocking.ConfigureTransformerOnContext(testData, mockValidationContext, transformer);
            var mockErrorMessage = Mocking.CreateErrorMessage(new() { { ValidationRuleName.NotNull, "Name is required." } });
            IValidationVisitor visitor = new ValidationVisitor<SampleProfile>(/*testData, */mockValidationContext.Object, mockErrorMessage.Object);

            //run test
            mockNameNotNull.Object.Accept(visitor);

            //verify
            mockNameNotNull.Verify(m => m.SetContext(It.IsAny<IValidationContext>()), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnSubjectValidationTargetTest(SampleProfile profile)
        {
            // Test data
            var rnd = new Random();
            SampleProfile? testData = rnd.Next(5) == 0 ? null : profile;

            var profileNotNullResult = ValidationResultHelper.CreateTestResult(testData != null);

            // building test object
            var mockProfileNotNull = Mocking.CreateRuleWithName<SampleProfile>(ValidationRuleName.NotNull, profileNotNullResult);
            var mockValidationTarget = Mocking.CreateValidationTarget([mockProfileNotNull.Object]);
            var mockValidationContext = Mocking.CreateContext(testData);
            var mockErrorMessage = Mocking.CreateErrorMessage(new() { { ValidationRuleName.NotNull, "SampleProfile is required" } });
            IValidationVisitor visitor = new ValidationVisitor<SampleProfile>(/*testData, */mockValidationContext.Object, mockErrorMessage.Object);

            // running test
            visitor.Visit(mockValidationTarget.Object);

            // verifying
            mockValidationTarget.Verify(m => m.GetRules(), Times.Once);
            mockProfileNotNull.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockProfileNotNull.Verify(m => m.SetContext(It.IsAny<IValidationContext>()), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnRollUpValidationTarget(SampleProfile profile)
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

            // building test object
            var mockImageUploadNotEmpty = Mocking.CreateRuleWithName<ImageUpload>(ValidationRuleName.NotEmpty, imageUploadNotEmptyResult);
            var mockValidationTarget = Mocking.CreateValidationTarget<ImageUpload>([mockImageUploadNotEmpty.Object]);
            var mockTransformer = Mocking.CreateTransformer<SampleProfile, ImageUpload>(imageUpload);
            var mockValidationContext = Mocking.CreateContext(testData);
            var mockErrorMessage = Mocking.CreateErrorMessage(new() { { ValidationRuleName.NotNull, "ImageUpload can't be empty." } });
            Mocking.ConfigureTransformerOnContext(testData, mockValidationContext, mockTransformer);
            IValidationVisitor visitor = new ValidationVisitor<SampleProfile>(/*testData, */mockValidationContext.Object, mockErrorMessage.Object);

            //Run Test
            visitor.Visit(mockValidationTarget.Object);

            //Verify
            mockValidationTarget.Verify(m => m.GetRules(), Times.Once);
            mockImageUploadNotEmpty.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockImageUploadNotEmpty.Verify(m => m.SetContext(It.IsAny<IValidationContext>()), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnRulesInValidator(SampleProfile profile)
        {
            //Test data
            var rnd = new Random();
            SampleProfile? testData = rnd.Next(5) == 0 ? null : profile;
            string? name = testData == null ? null : testData.Name;

            var sampleProfileNotNullResult = ValidationResultHelper.CreateTestResult(testData != null);
            var nameNotNullResult = ValidationResultHelper.CreateTestResult(testData != null && testData.Name != null);

            //Building test object
            var mockSampleProfileNotNull = Mocking.CreateRuleWithName<SampleProfile>(ValidationRuleName.NotNull, sampleProfileNotNullResult);
            var mockNameNotNull = Mocking.CreateRuleWithName<string>(ValidationRuleName.NotNull, nameNotNullResult);
            var mockValidationTarget = Mocking.CreateValidationTarget([mockSampleProfileNotNull.Object]);
            var mockNameValidationTarget = Mocking.CreateValidationTarget<string>([mockNameNotNull.Object]);
            var mockNameTransformer = Mocking.CreateTransformer<SampleProfile, string>(name);
            var mockValidationContext = Mocking.CreateContext(testData);
            Mocking.ConfigureTransformerOnContext(testData, mockValidationContext, mockNameTransformer);
            var mockErrorMessage = Mocking.CreateErrorMessage(new()
            {
                {ValidationRuleName.NotNull, "SampleProfile is required" }
            });
            var mockValidator = Mocking.CreateValidator<SampleProfile>([
                mockValidationTarget.Object,
                mockNameValidationTarget.Object]);

            IValidationVisitor visitor = new ValidationVisitor<SampleProfile>(/*testData, */mockValidationContext.Object, mockErrorMessage.Object);

            //Run test
            visitor.Visit(mockValidator.Object);

            //Verify
            mockValidator.Verify(m => m.GetValidationTargets(), Times.Once());
            mockValidationTarget.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockValidationTarget.Verify(m => m.GetRules(), Times.Once());
            mockNameValidationTarget.Verify(m => m.Accept(It.IsAny<IValidationVisitor>()), Times.Once());
            mockNameValidationTarget.Verify(m => m.GetRules(), Times.Once());
            mockSampleProfileNotNull.Verify(m => m.SetContext(mockValidationContext.Object), Times.Once());
            mockSampleProfileNotNull.Verify(m => m.Accept(visitor));
            mockSampleProfileNotNull.Verify(m => m.IsValid(testData), Times.Once);
            mockNameNotNull.Verify(m => m.SetContext(mockValidationContext.Object), Times.Once());
            mockNameNotNull.Verify(m => m.Accept(visitor));
            mockNameNotNull.Verify(m => m.IsValid(It.IsAny<string>()), Times.Once);
        }
    }
}
