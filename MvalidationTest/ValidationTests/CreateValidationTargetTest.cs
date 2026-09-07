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
using MValidation.Implementations.Validators;
using MValidation.Interfaces.Validators;
using MvalidationTest.Utility;

namespace MvalidationTest.ValidationTests
{
    public class CreateValidationTargetTest
    {
        //[Fact]
        //public void OnSubjectValidationRule()
        //{
        //    var profile = new SampleProfile();
        //    var profileNotNullResult = ValidationResultHelper.CreateTestResult(profile != null);
        //    var mockNotNullValidationRule = Mocking.CreateRule<SampleProfile>(profileNotNullResult);

        //    var validationTarget = typeof(ValidationTarget<,>)
        //        .CreateValidationTarget<SampleProfile, SampleProfile>("", "", mockNotNullValidationRule.Object);
        //    Assert.NotNull(validationTarget);
        //    Assert.True(validationTarget is IValidationTarget<SampleProfile, SampleProfile>);
        //}

        //[Fact]
        //public void OnSubjectPropertyValidationRule()
        //{
        //    var profile = new SampleProfile();
        //    var nameNotNullResult = ValidationResultHelper.CreateTestResult(profile != null && profile.Name != null);
        //    var mockNameNotNullRule = Mocking.CreateRule<string>(nameNotNullResult);

        //    var validationTarget = typeof(ValidationTarget<,>)
        //        .CreateValidationTarget<SampleProfile, string>("Name", "Name", mockNameNotNullRule.Object);
        //    Assert.NotNull(validationTarget);
        //    Assert.True(validationTarget is IValidationTarget<SampleProfile, string>);
        //}

        //[Fact]
        //public void OnNestedPropertyValidationRule()
        //{
        //    var profile = new SampleProfile();
        //    var nameLengthResult = ValidationResultHelper.CreateTestResult(profile != null && profile.Name != null
        //        && profile.Name.Length >= 10 && profile.Name.Length < 20);
        //    var mockNameLengthRule = Mocking.CreateRule<int>(nameLengthResult);

        //    var validationTarget = typeof(ValidationTarget<,>)
        //        .CreateValidationTarget<SampleProfile, int>("Name", "Name.Length", mockNameLengthRule.Object);
        //    Assert.NotNull(validationTarget);
        //    Assert.True(validationTarget is IValidationTarget<SampleProfile, string>);
        //}
    }
}
