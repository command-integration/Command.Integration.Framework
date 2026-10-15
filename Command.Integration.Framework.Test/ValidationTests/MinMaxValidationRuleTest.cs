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
using MValidation.Entities;
using MValidation.Implementations.Validators;
using MValidation.Interfaces.Validators;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    public class MinMaxValidationRuleTest
    {
        public static TestDatasourceFixture Datasource => new();

        [Fact]
        public void ThrowInvalidOperationOnContextNotAttached()
        {
            Random rnd = new Random();
            IValidationRule<int> rule = new MinMaxValidationRule<int>();
            Assert.Throws<InvalidOperationException>(() => rule.IsValid(rnd.Next()));
        }

        [Fact]
        public void ThrowArgumentNullExceptionOnNullMinAndMax()
        {
            Random rnd = new Random();
            var mockProvider = Mocking.CreateTargetProvider<int>(isNull: true);
            var mockContext = Mocking.CreateContext<SampleProfile>(null);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            Mocking.ConfigureNamedArgument(mockContext, new Dictionary<ArgumentName, int>(){
                { ArgumentName.MinimumValue, 10},
                { ArgumentName.MaximumValue, 20}
            }, ValidationRuleName.MinMax);
            IValidationRule<int> rule = new MinMaxValidationRule<int>();
            Assert.Throws<ArgumentNullException>(() => rule.SetContext(mockContext.Object));
        }

        [Fact]
        public void ThrowArgumentNullExceptionOnNullMinimumValue()
        {
            Random rnd = new Random();
            var mockProvider = Mocking.CreateTargetProvider<int>(isNull: t => t == int.MinValue);
            var mockContext = Mocking.CreateContext<SampleProfile>(null);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            Mocking.ConfigureNamedArgument(mockContext, new Dictionary<ArgumentName, int>(){
                { ArgumentName.MinimumValue, int.MinValue},
                { ArgumentName.MaximumValue, rnd.Next(100, 200)}
            }, ValidationRuleName.MinMax);
            IValidationRule<int> rule = new MinMaxValidationRule<int>();
            Assert.Throws<ArgumentNullException>(() => rule.SetContext(mockContext.Object));

        }

        [Fact]
        public void ThrowArgumentNullExceptionOnNullMaximumValue()
        {
            Random rnd = new Random();
            var mockProvider = Mocking.CreateTargetProvider<int>(isNull: t => t == int.MinValue);
            var mockContext = Mocking.CreateContext<SampleProfile>(null);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            Mocking.ConfigureNamedArgument(mockContext, new Dictionary<ArgumentName, int>(){
                { ArgumentName.MinimumValue, rnd.Next(100, 200)},
                { ArgumentName.MaximumValue, int.MinValue}
            }, ValidationRuleName.MinMax);
            IValidationRule<int> rule = new MinMaxValidationRule<int>();
            Assert.Throws<ArgumentNullException>(() => rule.SetContext(mockContext.Object));

        }

        [Fact]
        public void ThrowArgumentExceptionOnMaxLessThanMin()
        {
            Random rnd = new Random();
            var mockProvider = Mocking.CreateTargetProvider<int>(isNull: false);
            var mockContext = Mocking.CreateContext<SampleProfile>(null);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            Mocking.ConfigureNamedArgument(mockContext, new Dictionary<ArgumentName, int>()
            {
                { ArgumentName.MinimumValue, rnd.Next(100, 200)},
                { ArgumentName.MaximumValue, rnd.Next(100)}
            }, ValidationRuleName.MinMax);
            IValidationRule<int> rule = new MinMaxValidationRule<int>();
            Assert.Throws<ArgumentException>(() => rule.SetContext(mockContext.Object));
        }

        [Theory]
        [MemberData(nameof(Datasource))]
        public void OnInt64Target(SampleProfile subject)
        {
            //Test data
            Random rnd = new Random();
            var min = rnd.NextInt64(20000);
            var max = rnd.NextInt64(20000, 50000);
            ValidationResult expected = ValidationResultHelper.CreateTestResult(subject != null && subject.ImageSize >= min
                && subject.ImageSize < max);
            long imageSizeValue = subject == null ? long.MinValue : subject.ImageSize;

            //build test object
            var mockProvider = Mocking.CreateTargetProvider<long>(isNull: x => x == long.MinValue);
            var mockContext = Mocking.CreateContext(subject);
            Mocking.ConfigureProviderOnContext(mockContext, mockProvider);
            Mocking.ConfigureNamedArgument(mockContext, new Dictionary<ArgumentName, long>()
            {
                { ArgumentName.MinimumValue, min},
                { ArgumentName.MaximumValue, max}
            }, ValidationRuleName.MinMax);

            IValidationRule<long> rule = new MinMaxValidationRule<long>();
            rule.SetContext(mockContext.Object);

            //run test
            var actual = rule.IsValid(imageSizeValue);

            //verify
            Assert.Equal(expected, actual, Comparers.ValidationResultsAreEqual);
        }
    }
}
