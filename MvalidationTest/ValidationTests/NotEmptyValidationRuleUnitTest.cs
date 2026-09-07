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
    public class NotEmptyValidationRuleUnitTest
    {
        public static TestDatasourceFixture Datasource => new();

        [Fact]
        public void InvalidOperation()
        {
            //test data
            var subject = new Mock<SampleProfile>().Object;

            // build test object
            IValidationRule<long> rule = new NotEmptyValidationRule<long>();

            // run test
            Assert.Throws<InvalidOperationException>(() => rule.IsValid(subject.ImageSize));
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnLongTarget(SampleProfile subject)
        {
            // test data
            ValidationResult expected = ValidationResultHelper.CreateTestResult(subject != null
                && subject.ImageSize != long.MinValue && subject.ImageSize != long.MaxValue
                && subject.ImageSize != default);

            var imageSizeValue = subject == null ? long.MinValue : subject.ImageSize;

            //build test object
            var mockProvider = Mocking.CreateTargetProvider<long>(isNull: false, isEmpty: expected is ValidationResult.NonCompliant);
            var mockContext = Mocking.CreateContext(subject);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            IValidationRule<long> rule = new NotEmptyValidationRule<long>();
            rule.SetContext(mockContext.Object);

            //run
            var actual = rule.IsValid(imageSizeValue);

            //test
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            mockProvider.Verify(m => m.IsNull(imageSizeValue), Times.Once);
            mockProvider.Verify(m => m.IsEmpty(imageSizeValue), Times.Once);
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnName(SampleProfile subject)
        {
            //test data
            ValidationResult expected = ValidationResultHelper.CreateTestResult(subject != null
                && !string.IsNullOrEmpty(subject.Name));

            string name = subject == null ? null : subject.Name;

            //build test object
            var mockProvider = Mocking.CreateTargetProvider<string>(isNull: name == null, isEmpty: expected is ValidationResult.NonCompliant);
            var mockContext = Mocking.CreateContext(subject);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            IValidationRule<string> rule = new NotEmptyValidationRule<string>();
            rule.SetContext(mockContext.Object);

            //run
            var actual = rule.IsValid(name);

            //verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
            mockProvider.Verify(m => m.IsNull(name), Times.Once);
            if (name != null)
                mockProvider.Verify(m => m.IsEmpty(name), Times.Once);
        }
    }
}
