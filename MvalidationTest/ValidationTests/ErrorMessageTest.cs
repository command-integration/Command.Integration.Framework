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
using MValidation.Interfaces;
using MValidation.Interfaces.Context;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    public class ErrorMessageTest
    {
        public static TestDatasourceFixture Datasource = new();

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void VisitorOnProfileNotNullTest(SampleProfile profile)
        //{
        //    //Test data
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : profile;
        //    var expectedResult = ValidationResultHelper.CreateTestResult(testData != null);
        //    string[] errorMessages = ["SampleProfile is required"];
        //    string[] expectedErrorMessages = testData == null ? ["SampleProfile is required"] : [];
        //    // build test object
        //    var mockNotNull = Mocking.CreateRuleWithName<SampleProfile>(ValidationRuleName.NotNull, expectedResult);
        //    var mockValidationTarget = Mocking.CreateValidationTarget([mockNotNull.Object]);
        //    var mockErrorMessage = Mocking.CreateErrorMessage(new(){
        //        { ValidationRuleName.NotNull, errorMessages[0] }
        //    });
        //    var mockContext = Mocking.CreateContext(testData);
        //    var validationVisitor = new ValidationVisitor<SampleProfile>(/*testData, */mockContext.Object, mockErrorMessage.Object);
        //    validationVisitor.Visit(mockValidationTarget.Object);
        //    string[] actualMessages = validationVisitor.Errors.ToArray();
        //    Assert.Equal(expectedErrorMessages, actualMessages);
        //}

        //[Fact]
        //public void ValidationErrorMessageSingleParameterParsingTest()
        //{

        //    //Test data
        //    var template = "{PropertyName} is required.";
        //    var expected = "SampleProfile is required.";

        //    // building test object
        //    var context = Mocking.CreateContext(new SampleProfile());
        //    Mocking.ConfigureTemplateParametersOnContext(context, new()
        //    {
        //        {
        //            "PropertyName",
        //            "SampleProfile"
        //        }
        //    });

        //    var errorMessage = new ValidationErrorMessageHandler(context.Object);
        //    errorMessage.LoadTemplates(new() { { ValidationRuleName.NotNull, template } });
        //    var actual = errorMessage.ParseErrorMessage(ValidationRuleName.NotNull);
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void ValidationErrorMessageMultipleParametersParsingTest()
        //{

        //    //Test data
        //    var template = "{PropertyName} shall have a value between {Minimum} and {Maximum} exclusive, it has {PropertyValue}.";
        //    var expected = "Name.Length shall have a value between 5 and 25 exclusive, it has 35.";

        //    // building test object
        //    var context = Mocking.CreateContext(new SampleProfile());
        //    Mocking.ConfigureTemplateParametersOnContext(context, new()
        //    {
        //        { "PropertyName", "Name.Length" },
        //        { "PropertyValue", 35 },
        //        { "Minimum", 5 },
        //        { "Maximum", 25 },
        //    });

        //    var errorMessage = new ValidationErrorMessageHandler(context.Object);
        //    errorMessage.LoadTemplates(new() { { ValidationRuleName.MinMax, template } });
        //    var actual = errorMessage.ParseErrorMessage(ValidationRuleName.MinMax);
        //    Assert.Equal(expected, actual);
        //}

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void VisitorContextNotNullRuleOnNameIntegrationTest(SampleProfile profile)
        //{
        //    //Test data
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : profile;
        //    var name = testData == null ? null : testData.Name;
        //    var template = "{PropertyName} is required.";
        //    string[] expectedMessage = name == null ? ["Name is required."] : [];

        //    // Buliding test object
        //    var mockStringProvider = Mocking.CreateTargetProvider<string>(isNull: name == null, isEmpty: name == null || name == "");
        //    var nameNotNullRule = new NotNullValidationRule<string>();
        //    List<TemplateParameterRecord> parameters = [
        //        new TemplateParameterRecord("PropertyName", TemplateParameterType.Constant, "Name", "Name")
        //    ];
        //    var contextComposite = new CompositeContextComponent<SampleProfile>(
        //        string.Empty,
        //        null,
        //        ["Name"],
        //        [],
        //        new() {
        //            { "", new TargetProvider<SampleProfile>()},
        //            { "Name", mockStringProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            { "Name", [] },
        //        },
        //        new()
        //        {
        //            { "", [] },
        //            { "Name", parameters },
        //        });
        //    var context = new ValidationContext(contextComposite);
        //    var errorMessage = new ValidationErrorMessageHandler(context);
        //    errorMessage.LoadTemplates(new() { { ValidationRuleName.NotNull, template } });
        //    var visitor = new ValidationVisitor<SampleProfile>(/*testData, */context, errorMessage);

        //    //Run
        //    context.Subject = testData;
        //    context.CurrentPath = "Name";
        //    nameNotNullRule.Accept(visitor);
        //    var actualMessage = visitor.Errors.ToArray();

        //    //verify
        //    Assert.Equal(expectedMessage, actualMessage);
        //}
    }
}
