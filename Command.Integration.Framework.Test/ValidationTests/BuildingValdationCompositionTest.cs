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
    public class BuildingValidationCompositionTest
    {
        public static TestDatasourceFixture Datasource => new();

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void IValidatorAddRuleOnAnySubjectTest(bool isCompliant)
        //{
        //    //Test data
        //    var testData = new SampleProfile();
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Building test object            
        //    var mockRule = Mocking.CreateRule<SampleProfile>(expected);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, SampleProfile>(testData);

        //    Validator<SampleProfile> validator = new Validator<SampleProfile>();

        //    //Test the Add method
        //    validator.Add<SampleProfile>(mockRule.Object);

        //    //verify that it invokes the mock rule once
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockRule.Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, SampleProfile>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockRule.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void IValidatorAddRuleOnImageSizeTest(bool isCompliant)
        //{
        //    var testData = new SampleProfile();
        //    var imageSize = testData == null ? default : testData.ImageSize;
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);

        //    //Building test object
        //    var mockRule = Mocking.CreateRule<long>(expected);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, long>(imageSize);

        //    IValidator<SampleProfile> validator = new Validator<SampleProfile>();

        //    //Test the Add method
        //    validator.Add<long>(mockRule.Object, "ImageSize");


        //    //verify that it invokes the mock rule once
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockRule.Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, long>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockRule.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void IValidatorAddRuleOnNameTest(bool isCompliant)
        //{
        //    var testData = new SampleProfile();
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);
        //    var name = testData == null ? null : testData.Name;

        //    //Building test object
        //    var mockRule = Mocking.CreateRule<string?>(expected);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, string>(name);

        //    Validator<SampleProfile> validator = new Validator<SampleProfile>();

        //    //Test the Add
        //    validator.Add<string>(mockRule.Object, "Name");

        //    //verify that it invokes the mock rule once
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockRule.Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, string>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockRule.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true)]
        //[InlineData(false)]
        //public void IValidatorAddRuleOnDateOfBirthTest(bool isCompliant)
        //{
        //    var testData = new SampleProfile();
        //    ValidationResult expected = ValidationResultHelper.CreateTestResult(isCompliant);
        //    var dateOfBirth = testData == null ? default : testData.DateOfBirth;

        //    //Building test object
        //    var mockRule = Mocking.CreateRule<DateTime>(expected);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, DateTime>(dateOfBirth);

        //    Validator<SampleProfile> validator = new Validator<SampleProfile>();

        //    //Test the Add method
        //    validator.Add<DateTime>(mockRule.Object, "DateOfBirth");

        //    //verify that it invokes the mock rule once
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockRule.Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, DateTime>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockRule.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true, true)]
        //[InlineData(true, false)]
        //[InlineData(false, true)]
        //[InlineData(false, false)]
        //public void IValidatorAddTwoRulesOnTheSameTargetTest(params bool[] results)
        //{
        //    //Test data
        //    SampleProfile testData = new SampleProfile();
        //    var imageSize = testData == null ? default : testData.ImageSize;
        //    List<ValidationResult> twoRules = results
        //        .Select(r => ValidationResultHelper.CreateTestResult(r))
        //        .ToList();

        //    //Build test object
        //    var mockRules = twoRules.Select(r => Mocking.CreateRule<long>(r))
        //        .ToList();
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, long>(imageSize);

        //    Validator<SampleProfile> validator = new Validator<SampleProfile>();

        //    //Test the Add method
        //    validator
        //        .Add<long>(mockRules[0].Object, "ImageSize")
        //        .Add<long>(mockRules[1].Object, "ImageSize");

        //    //verify that it invokes the mock rule once
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockRules[0].Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockRules[1].Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, long>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockRules[0].Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockRules[1].Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true, true)]
        //[InlineData(true, false)]
        //[InlineData(false, true)]
        //[InlineData(false, false)]
        //public void AddProfileAndNameRulesTest(params bool[] isCompliant)
        //{
        //    var testData = new SampleProfile();
        //    List<ValidationResult> results = isCompliant
        //        .Select(c => ValidationResultHelper.CreateTestResult(c)).ToList();
        //    var name = testData == null ? null : testData.Name;

        //    //Build test object
        //    var mockProfileRule = Mocking.CreateRule<SampleProfile>(results[0]);
        //    var mockNameRule = Mocking.CreateRule<string?>(results[1]);
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, SampleProfile>(testData);
        //    Mocking.ConfigureValidationVisitor<SampleProfile, string>(mockValidationVisitor, name);

        //    Validator<SampleProfile> validator = new Validator<SampleProfile>();

        //    //Test the Add method
        //    var validationTarget = validator
        //        .Add<SampleProfile>(mockProfileRule.Object)
        //        .Add<string>(mockNameRule.Object, "Name");

        //    //verify that each of the mock rules is invoked once
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockProfileRule.Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockNameRule.Verify(r => r.Accept(mockValidationVisitor.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, SampleProfile>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, string>>()), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockProfileRule.Object), Times.Once);
        //    mockValidationVisitor.Verify(m => m.Visit(mockNameRule.Object), Times.Once);
        //}

        //[Theory]
        //[InlineData(true, "", nameof(SampleProfile.ImageSize))]
        //[InlineData(false, "", nameof(SampleProfile.ImageSize))]
        //[InlineData(true, "", nameof(SampleProfile.Name))]
        //[InlineData(false, "", nameof(SampleProfile.Name))]
        //[InlineData(true, "", nameof(SampleProfile.DateOfBirth), "")]
        //[InlineData(false, "", nameof(SampleProfile.DateOfBirth))]
        //[InlineData(true, "", nameof(SampleProfile.City), nameof(SampleProfile.Name))]
        //[InlineData(false, "", nameof(SampleProfile.City), nameof(SampleProfile.DateOfBirth))]
        //[InlineData(true, "", nameof(SampleProfile.Street), nameof(SampleProfile.DateOfBirth))]
        //[InlineData(false, "", nameof(SampleProfile.Street), nameof(SampleProfile.ImageFormat), nameof(SampleProfile.Name))]
        //[InlineData(true, "", nameof(SampleProfile.PostalCode), nameof(SampleProfile.ImageFormat))]
        //[InlineData(false, "", nameof(SampleProfile.PostalCode), nameof(SampleProfile.City))]
        //public void AddValidationDifferentTargetsValidatorTest(bool isCompliant, params string[] targetNames)
        //{
        //    //Test data
        //    var testData = new SampleProfile();
        //    ValidationResult compliance = ValidationResultHelper.CreateTestResult(isCompliant);
        //    var expectedValidationTargetsVisit = targetNames.GroupBy(n => n).Count();
        //    //Build the test object
        //    var mockValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile>();
        //    var validator = new Validator<SampleProfile>();
        //    foreach (string targetPath in targetNames)
        //    {
        //        if (string.IsNullOrEmpty(targetPath))
        //        {
        //            Mocking.ConfigureValidationVisitor<SampleProfile, SampleProfile>(mockValidationVisitor, testData);
        //            validator.Add<SampleProfile>(Mocking.CreateRule<SampleProfile>(compliance).Object);
        //        }
        //        else if (nameof(SampleProfile.DateOfBirth) == targetPath)
        //        {
        //            Mocking.ConfigureValidationVisitor<SampleProfile, DateTime>(mockValidationVisitor, testData.DateOfBirth);
        //            validator.Add<DateTime>(Mocking.CreateRule<DateTime>(compliance).Object, targetPath);
        //        }
        //        else if (nameof(SampleProfile.ImageSize) == targetPath)
        //        {
        //            Mocking.ConfigureValidationVisitor<SampleProfile, long>(mockValidationVisitor, testData.ImageSize);
        //            validator.Add<long>(Mocking.CreateRule<long>(compliance).Object, targetPath);
        //        }
        //        else
        //        {
        //            var value = (string?)typeof(SampleProfile).GetProperty(targetPath)!.GetValue(testData);
        //            Mocking.ConfigureValidationVisitor<SampleProfile, string?>(mockValidationVisitor, value);
        //            validator.Add<string>(Mocking.CreateRule<string?>(compliance).Object, targetPath);
        //        }
        //    }

        //    //verify that mock visitor is invoked appropriately
        //    validator.Accept(mockValidationVisitor.Object);
        //    mockValidationVisitor.Verify(m => m.Visit(validator), Times.Once());
        //    mockValidationVisitor.Verify(m => m.Visit(
        //        It.IsAny<IValidationTarget<SampleProfile, It.IsAnyType>>()),
        //        Times.Exactly(expectedValidationTargetsVisit));
        //    mockValidationVisitor.Verify(m => m.Visit(
        //        It.IsAny<IValidationRule<It.IsAnyType>>()),
        //        Times.Exactly(targetNames.Length));
        //}

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void GeneralBuildingTest(SampleProfile subject)
        //{
        //    // Test data
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : subject;
        //    var imageSize = testData == null ? default : testData.ImageSize;
        //    var name = testData == null ? null : testData.Name;
        //    var nameLength = testData == null || testData.Name == null ? default : testData.Name.Length;
        //    var street = testData == null ? null : testData.Street;

        //    var notNullResult = ValidationResultHelper.CreateTestResult(subject != null);
        //    var imageSizeMinMaxResult = ValidationResultHelper.CreateTestResult(subject != null &&
        //        subject!.ImageSize >= 20000 && subject.ImageSize < 50000);
        //    var nameNotNullResult = ValidationResultHelper.CreateTestResult(subject != null &&
        //        subject.Name != null);
        //    var nameLengthMinMaxResult = ValidationResultHelper.CreateTestResult(subject != null &&
        //        subject.Name != null && subject.Name.Length >= 5 && subject.Name.Length < 20);
        //    var streetNotNullResult = ValidationResultHelper.CreateTestResult(subject != null &&
        //        subject.Street != null);
        //    var streetNotEmptyResult = ValidationResultHelper.CreateTestResult(subject != null &&
        //        subject.Street != null && subject.Street.Length > 0);

        //    //building the validator
        //    var mockNotNullRule = Mocking.CreateRule<SampleProfile>(notNullResult);
        //    var mockImageSizeMinMaxRule = Mocking.CreateRule<long>(imageSizeMinMaxResult);
        //    var mockNameNotNullRule = Mocking.CreateRule<string?>(nameNotNullResult);
        //    var mockNameLengthMinMaxRule = Mocking.CreateRule<int>(nameLengthMinMaxResult);
        //    var mockStreetNotNullRule = Mocking.CreateRule<string?>(streetNotNullResult);
        //    var mockStreetNotEmptyRule = Mocking.CreateRule<string?>(streetNotEmptyResult);

        //    var mockProfileValidationVisitor = Mocking.CreateValidationVisitor<SampleProfile, SampleProfile>(testData);
        //    Mocking.ConfigureValidationVisitor<SampleProfile, long>(mockProfileValidationVisitor, imageSize);
        //    Mocking.ConfigureValidationVisitor<SampleProfile, string>(mockProfileValidationVisitor, name);
        //    Mocking.ConfigureValidationVisitor<SampleProfile, int>(mockProfileValidationVisitor, nameLength);
        //    Mocking.ConfigureValidationVisitor<SampleProfile, string>(mockProfileValidationVisitor, street);

        //    var mockNameValidationVisitor = Mocking.CreateValidationVisitor<string, int>(nameLength);
        //    Mocking.ConfigureValidationVisitor<string>(mockProfileValidationVisitor, mockNameValidationVisitor);

        //    Validator<SampleProfile> validator = new Validator<SampleProfile>();
        //    validator.Add<SampleProfile>(mockNotNullRule.Object)
        //        .Add<long>(mockImageSizeMinMaxRule.Object, "ImageSize")
        //        .Add<string>(mockNameNotNullRule.Object, "Name");
        //    validator.Add<int>(mockNameLengthMinMaxRule.Object, "Name.Length")
        //            .Add<string>(mockStreetNotNullRule.Object, "Street")
        //            .Add<string>(mockStreetNotEmptyRule.Object, "Street");

        //    //test
        //    validator.Accept(mockProfileValidationVisitor.Object);

        //    //verify
        //    mockNotNullRule.Verify(r => r.Accept(mockProfileValidationVisitor.Object), Times.Once);
        //    mockImageSizeMinMaxRule.Verify(r => r.Accept(mockProfileValidationVisitor.Object), Times.Once);
        //    mockNameNotNullRule.Verify(r => r.Accept(mockProfileValidationVisitor.Object), Times.Once);
        //    mockStreetNotNullRule.Verify(r => r.Accept(mockProfileValidationVisitor.Object), Times.Once);
        //    mockStreetNotEmptyRule.Verify(r => r.Accept(mockProfileValidationVisitor.Object), Times.Once); mockProfileValidationVisitor.Verify(m => m.Visit(validator), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, SampleProfile>>()), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, string>>()), Times.Exactly(2));
        //    mockProfileValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<SampleProfile, long>>()), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(mockNotNullRule.Object), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(mockImageSizeMinMaxRule.Object), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(mockNameNotNullRule.Object), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(mockStreetNotNullRule.Object), Times.Once);
        //    mockProfileValidationVisitor.Verify(m => m.Visit(mockStreetNotEmptyRule.Object), Times.Once);

        //    mockNameLengthMinMaxRule.Verify(r => r.Accept(mockNameValidationVisitor.Object), Times.Once);
        //    mockNameValidationVisitor.Verify(m => m.Visit(It.IsAny<IValidationTarget<string, int>>()), Times.Once);
        //    mockNameValidationVisitor.Verify(m => m.Visit(mockNameLengthMinMaxRule.Object), Times.Once);
        //}
    }
}
