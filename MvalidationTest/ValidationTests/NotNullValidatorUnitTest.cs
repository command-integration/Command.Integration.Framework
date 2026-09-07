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
using MValidation.Implementations.Validators;
using MValidation.Interfaces.Validators;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    public class NotNullValidatorUnitTest
    {
        public static TestDatasourceFixture Datasource => new();

        [Fact]
        public void InvalidOperation()
        {
            // test data
            var subject = new Mock<SampleProfile>();

            // test object
            var validator = new NotNullValidationRule<SampleProfile>();

            //run
            Assert.Throws<InvalidOperationException>(() => validator.IsValid(subject.Object));
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnLongTarget(SampleProfile subject)
        {
            // test data
            ValidationResult expected = subject != null
                && subject.ImageSize != long.MinValue && subject.ImageSize != long.MaxValue
                ? new ValidationResult.Compliant()
                : new ValidationResult.NonCompliant();

            var imageSizeValue = subject == null ? long.MinValue : subject.ImageSize;

            // create test object
            var mockImageSizeProvider = Mocking.CreateTargetProvider<long>(isNull: expected is ValidationResult.NonCompliant);
            var mockContext = Mocking.CreateContext(subject);
            Mocking.ConfigureProviderOnContext(mockContext, mockImageSizeProvider);
            IValidationRule<long> rule = new NotNullValidationRule<long>();
            rule.SetContext(mockContext.Object);
            var actual = rule.IsValid(imageSizeValue);
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            mockImageSizeProvider.Verify(p => p.IsNull(imageSizeValue), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnDateTimeTarget(SampleProfile subject)
        {
            // test data
            ValidationResult expected = ValidationResultHelper.CreateTestResult(subject != null && subject.DateOfBirth != DateTime.MinValue && subject.DateOfBirth != DateTime.MaxValue);

            DateTime dateOfBirthValue = subject == null
                ? DateTime.MinValue : subject.DateOfBirth;

            //build test object
            var mockProvider = Mocking.CreateTargetProvider<DateTime>(isNull: expected is ValidationResult.NonCompliant);
            var mockContext = Mocking.CreateContext(subject);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);

            var rule = new NotNullValidationRule<DateTime>();
            rule.SetContext(mockContext.Object);

            //run
            var actual = rule.IsValid(dateOfBirthValue);

            //test
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            mockProvider.Verify(m => m.IsNull(dateOfBirthValue), Times.Once());
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnSampleProfile(SampleProfile subject)
        {
            //test data
            ValidationResult expected = ValidationResultHelper.CreateTestResult(subject != null);

            // build test object
            var providerMock = Mocking.CreateTargetProvider<SampleProfile>(isNull: expected is ValidationResult.NonCompliant);
            var mockContext = Mocking.CreateContext(subject);
            Mocking.ConfigureProviderOnContext(mockContext, providerMock);
            var rule = new NotNullValidationRule<SampleProfile>();
            rule.SetContext(mockContext.Object);

            // run
            var actual = rule.IsValid(subject);

            //test
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            providerMock.Verify(m => m.IsNull(subject), Times.Once());
        }
    }
}
