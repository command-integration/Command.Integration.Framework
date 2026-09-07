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
    public class IValidationTargetUnitTest
    {
        public static TestDatasourceFixture Datasource => new();

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void ConstructorExpressionTargetInjectionTest(bool isCompliant)
        //{
        //    // Test data
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Setup Test target
        //    var mockRule = Mocking.CreateRule<long>(expected);
        //    ValidationTarget<SampleProfile, long> target = new("ImageSize", mockRule.Object);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, long>(10000);

        //    //Run the test
        //    target.Accept(mockValidationVisitor.Object);

        //    //Verify
        //    mockRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void ConstructorPathTargetInjectionTest(bool isCompliant)
        //{
        //    // Test data
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Building Test Target
        //    var mockRule = Mocking.CreateRule<int>(expected);
        //    ValidationTarget<SampleProfile, int> target = new("Name.Length", mockRule.Object);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, int>(10);

        //    //Run test
        //    target.Accept(mockValidationVisitor.Object);

        //    //verify
        //    mockRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]

        //public void AddOnImageSizeRuleTest(bool isCompliant)
        //{
        //    // Test data
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Building Test Target
        //    var mockConstructorRule = Mocking.CreateRule<long>(expected);
        //    var mockAddRule = Mocking.CreateRule<long>(expected);


        //    //Creating the target with rule on ImageSize
        //    ValidationTarget<SampleProfile, long> target = new("ImageSize", mockConstructorRule.Object);

        //    //Then add another rule on ImageIze
        //    var addTarget = target.Add<long>(mockAddRule.Object);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, long>(10000);

        //    //Run test
        //    target.Accept(mockValidationVisitor.Object);

        //    //verify constructor rule has been invoked
        //    mockConstructorRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockAddRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);

        //}

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]

        //public void AddOnNameRuleTest(bool isCompliant)
        //{
        //    // Test data
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Building Test Target
        //    var mockRule = Mocking.CreateRule<string>(expected);
        //    var mockAddRule = Mocking.CreateRule<string>(expected);

        //    ValidationTarget<SampleProfile, string> target = new("Name", mockRule.Object);
        //    target.Add<string>(mockAddRule.Object);

        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, string>("10000");

        //    //Run test
        //    target.Accept(mockValidationVisitor.Object);

        //    //verify 
        //    mockRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockAddRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);
        //}


        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void AddOnStreetLengthTest(bool isCompliant)
        //{
        //    // Test data
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Building Test Target
        //    var mockRule = Mocking.CreateRule<string>(expected);
        //    var mockAddRule = Mocking.CreateRule<int>(expected);

        //    ValidationTarget<SampleProfile, string> target = new("Street", mockRule.Object);
        //    target.Add<int>(mockAddRule.Object, "Street.Length");

        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, string>("10000");
        //    Mocking.ConfigureValidationVisitor<string, int>(mockValidationVisitor, 5);

        //    //Run test
        //    target.Accept(mockValidationVisitor.Object);

        //    //verify
        //    mockRule.Verify(m => m.Accept(mockValidationVisitor.Object), Times.Once);
        //}
    }
}
