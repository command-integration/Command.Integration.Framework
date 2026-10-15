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
using MValidation.Entities;
using MValidation.Implementations;
using MValidation.Implementations.Context;
using MValidation.Interfaces;
using MValidation.Interfaces.Context;
using MvalidationTest.Utility;
using System.Linq.Expressions;

namespace MvalidationTest.ValidationTests
{
    public class CompositeContextComponentTest
    {

        public static TestDatasourceFixture Datasource = new();

        //[Fact]
        //public void RootContextConstructorTest()
        //{
        //    //test data
        //    var expected = false;

        //    //build test object
        //    var mockProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    CompositeContextComponent<SampleProfile> composite = new("", null,[],
        //        new() { { "", mockProvider.Object } },
        //        new() { { "", [] } },
        //        new() { { "", [] } });

        //    //run test
        //    var actual = composite.TargetProvider.IsNull(It.IsAny<SampleProfile>());
        //    Assert.Equal(expected, actual);
        //    mockProvider.Verify(m=>m.IsNull(It.IsAny<SampleProfile>()), Times.Once);
        //}

        //[Fact]
        //public void RootContextWithSimpleDownstreamPathTest()
        //{
        //    var expected = "Some Name";
        //    var mockProfileProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    var mockNameProvider = Mocking.CreateTargetProvider<string>(isNull: false);
        //    CompositeContextComponent<SampleProfile> composite = new("", null, ["Name"],
        //        new() {
        //            { "", mockProfileProvider.Object },
        //            { "Name", mockNameProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            {"Name", [] }
        //        },
        //        new() {
        //            { "", [] } ,
        //            { "Name", [] }
        //        });

        //    //run test
        //    composite.Set(new SampleProfile() { Name = expected });
        //    var actual = ((ISimpleValidationContext<string>)composite.Children["Name"]).GetTarget();
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void RootContextWithCompositeDownstreamPathTest()
        //{
        //    var testDate = DateTime.Now;
        //    var expected = testDate.Year;
        //    var mockProfileProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    var mockDateTimeProvider = Mocking.CreateTargetProvider<DateTime>(isNull: false);
        //    var mockIntProvider = Mocking.CreateTargetProvider<int>(isNull: false);
        //    CompositeContextComponent<SampleProfile> composite = new("", null, ["DateOfBirth", "DateOfBirth.Year"],
        //        new() {
        //            { "", mockProfileProvider.Object },
        //            { "DateOfBirth", mockDateTimeProvider.Object },
        //            { "DateOfBirth.Year", mockIntProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] }
        //        },
        //        new() {
        //            { "", [] } ,
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] }
        //        });

        //    //run test
        //    composite.Set(new SampleProfile() { DateOfBirth = testDate});
        //    var dateOfBirthContext = composite.Children["DateOfBirth"];
        //    Assert.True(dateOfBirthContext != null && dateOfBirthContext is ICompositeValidationContext<DateTime>);
        //    var yearContext = ((ICompositeValidationContext<DateTime>)dateOfBirthContext).Children["Year"];
        //    Assert.True(yearContext != null && yearContext is ISimpleValidationContext<int>);
        //    var actual = ((ISimpleValidationContext<int>)yearContext).GetTarget();
        //    Assert.Equal(expected, actual);

        //}

        //[Fact]
        //public void FindContextWithAbsolutePathTest()
        //{
        //    var testData = new SampleProfile() { Name = "Some Name", DateOfBirth = DateTime.Now };
        //    var expected = testData.DateOfBirth.Year;
        //    var mockProfileProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    var mockDateTimeProvider = Mocking.CreateTargetProvider<DateTime>(isNull: false);
        //    var mockIntProvider = Mocking.CreateTargetProvider<int>(isNull: false);
        //    var mockNameProvider = Mocking.CreateTargetProvider<string>(isNull: false);

        //    CompositeContextComponent<SampleProfile> composite = new("", null, ["DateOfBirth", "DateOfBirth.Year"],
        //        new() {
        //            { "", mockProfileProvider.Object },
        //            { "DateOfBirth", mockDateTimeProvider.Object },
        //            { "DateOfBirth.Year", mockIntProvider.Object },
        //            { "Name", mockNameProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] }
        //        },
        //        new() {
        //            { "", [] } ,
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] }
        //        });

        //    //run test
        //    composite.Set(testData);
        //    var context = composite.FindContext("DateOfBirth.Year");
        //    Assert.True(context != null && context is ISimpleValidationContext<int>);
        //    var actual = ((ISimpleValidationContext<int>)context).GetTarget();
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void FindContextWithRelativeChildPathTest()
        //{
        //    var testData = new SampleProfile() { Name = "Some Name", DateOfBirth = DateTime.Now };
        //    var expected = testData.DateOfBirth.Year;
        //    var mockProfileProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    var mockDateTimeProvider = Mocking.CreateTargetProvider<DateTime>(isNull: false);
        //    var mockIntProvider = Mocking.CreateTargetProvider<int>(isNull: false);
        //    var mockNameProvider = Mocking.CreateTargetProvider<string>(isNull: false);

        //    CompositeContextComponent<SampleProfile> composite = new("", null, ["DateOfBirth", "DateOfBirth.Year", "Name"],
        //        new() {
        //            { "", mockProfileProvider.Object },
        //            { "DateOfBirth", mockDateTimeProvider.Object },
        //            { "DateOfBirth.Year", mockIntProvider.Object },
        //            { "Name", mockNameProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] }
        //        },
        //        new() {
        //            { "", [] } ,
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] }
        //        });

        //    //run test
        //    composite.Set(testData);
        //    var context = composite.FindContext(".DateOfBirth.Year");
        //    Assert.True(context != null && context is ISimpleValidationContext<int>);
        //    var actual = ((ISimpleValidationContext<int>)context).GetTarget();
        //    Assert.Equal(expected, actual);

        //}

        //[Fact]
        //public void FindContextWithRelativeDifferentBranchPathTest()
        //{
        //    var testData = new SampleProfile() { Name = "Some Name", DateOfBirth = DateTime.Now };
        //    var expected = testData.Name;
        //    var mockProfileProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    var mockDateTimeProvider = Mocking.CreateTargetProvider<DateTime>(isNull: false);
        //    var mockIntProvider = Mocking.CreateTargetProvider<int>(isNull: false);
        //    var mockNameProvider = Mocking.CreateTargetProvider<string>(isNull: false);

        //    CompositeContextComponent<SampleProfile> composite = new("", null, ["DateOfBirth", "DateOfBirth.Year", "Name"],
        //        new() {
        //            { "", mockProfileProvider.Object },
        //            { "DateOfBirth", mockDateTimeProvider.Object },
        //            { "DateOfBirth.Year", mockIntProvider.Object },
        //            { "Name", mockNameProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] }
        //        },
        //        new() {
        //            { "", [] } ,
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] }
        //        });

        //    //run test
        //    composite.Set(testData);
        //    var currentContext = composite.Children["DateOfBirth"];
        //    var context = ((ICompositeValidationContext<DateTime>)currentContext).FindContext("..Name");
        //    Assert.True(context != null && context is ISimpleValidationContext<string>);
        //    var actual = ((ISimpleValidationContext<string>)context).GetTarget();
        //    Assert.Equal(expected, actual);
        //}
        //[Fact]
        //public void FindContextWithDeepRelativeDifferentBranchPathTest()
        //{
        //    var testData = new SampleProfile() { Name = "Some Name", DateOfBirth = DateTime.Now, City = "London" };
        //    var expected = testData.DateOfBirth.Year;
        //    var mockProfileProvider = Mocking.CreateTargetProvider<SampleProfile>(isNull: false);
        //    var mockDateTimeProvider = Mocking.CreateTargetProvider<DateTime>(isNull: false);
        //    var mockIntProvider = Mocking.CreateTargetProvider<int>(isNull: false);
        //    var mockNameProvider = Mocking.CreateTargetProvider<string>(isNull: false);
        //    var mockAddressProvider = Mocking.CreateTargetProvider<Address>(isNull: false);
        //    var mockCityProvider = Mocking.CreateTargetProvider<string>(isNull: false);
        //    var addressExpression = ((Expression<Func<SampleProfile, Address>>)(s => new()))
        //        .Map(a => a.City, s => s.City);
        //    var addressTransformer = new TargetTransformer<SampleProfile, Address>(addressExpression);
        //    var addressAsObject = new TargetTransformer<SampleProfile, object>(s => addressTransformer.GetTarget(s), typeof(Address));

        //    CompositeContextComponent<SampleProfile> composite = new("", null, ["DateOfBirth", "DateOfBirth.Year", "Name", 
        //        "{Address}", "{Address}.City", "{Address}.City.Length"],
        //        new()
        //        {
        //            { "{Address}", addressAsObject }
        //        },
        //        new() {
        //            { "", mockProfileProvider.Object },
        //            { "DateOfBirth", mockDateTimeProvider.Object },
        //            { "DateOfBirth.Year", mockIntProvider.Object },
        //            { "Name", mockNameProvider.Object },
        //            { "{Address}", mockAddressProvider.Object },
        //            { "{Address}.City", mockNameProvider.Object },
        //            { "{Address}.City.Length", mockIntProvider.Object },
        //        },
        //        new() {
        //            { "", [] },
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] },
        //            { "{Address}", [] },
        //            { "{Address}.City", [] },
        //            { "{Address}.City.Length", [] }
        //        },
        //        new() {
        //            { "", [] } ,
        //            { "DateOfBirth", [] },
        //            { "DateOfBirth.Year", [] },
        //            { "Name", [] },
        //            { "{Address}", [] },
        //            { "{Address}.City", [] },
        //            { "{Address}.City.Length", [] }
        //        });

        //    //run test
        //    composite.Set(testData);
        //    var currentContext = composite.Children["{Address}"];
        //    currentContext = ((ICompositeValidationContext<Address>)currentContext).Children["City"];
        //    var context = ((ICompositeValidationContext<string>)currentContext).FindContext("...DateOfBirth.Year");
        //    Assert.True(context != null && context is ISimpleValidationContext<int>);
        //    var actual = ((ISimpleValidationContext<int>)context).GetTarget();
        //    Assert.Equal(expected, actual);
        //}

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void ContextComponentsIntegrationTest(SampleProfile profile)
        //{
        //    var rnd = new Random();
        //    var testData = (rnd.Next(5) == 0) ? null : profile;
        //    var imageFormat = (testData == null) ? null : testData.ImageFormat;
        //    var imageFormatLength = (testData == null || testData.ImageFormat == null) ? default : testData.ImageFormat.Length;
        //    var cityLength = (testData == null || testData.City == null) ? default : testData.City.Length;
        //    var streetLength = (testData == null || testData.Street == null) ? default : testData.Street.Length;
        //    var age = (testData == null) ? default : testData.DateOfBirth;
        //    var imageSize = (testData == null) ? default : testData.ImageSize;
        //    var address = (testData == null)
        //        ? null
        //        : new Address()
        //        {
        //            City = testData.City,
        //            Country = testData.Country,
        //            PostalCode = testData.PostalCode,
        //            Street = testData.Street
        //        };
        //    var postalCode = (testData == null) ? null : testData.PostalCode;
        //    var imageUpload = (testData == null)
        //        ? null
        //        : new ImageUpload()
        //        {
        //            FileName = testData.FileName,
        //            ImageFormat = testData.ImageFormat,
        //            ImageSize = testData.ImageSize
        //        };

        //    var minImageFormatLengthArg = new ArgumentRecord("{ImageUpload}.ImageFormat.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, 3);
        //    var maxImageFormatLengthArg = new ArgumentRecord("{ImageUpload}.ImageFormat.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, 5);
        //    var minCityLengthArg = new ArgumentRecord("City.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, 0);
        //    var maxCityLengthArg = new ArgumentRecord("City.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, 25);
        //    var minStreetLengthArg = new ArgumentRecord("Street.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, 0);
        //    var maxStreetLengthArg = new ArgumentRecord("Street.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, 25);
        //    var minImageSizeArg = new ArgumentRecord("{ImageUpload}.ImageSize", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, (long)20000);
        //    var maxImageSizeArg = new ArgumentRecord("{ImageUpload}.ImageSize", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, (long)50000);
        //    var minDateOfBirthArg = new ArgumentRecord("DateOfBirth", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, DateTime.Now.AddYears(-65));
        //    var maxDateOfBirthArg = new ArgumentRecord("DateOfBirth", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, DateTime.Now.AddYears(-18));

        //    var expected = ValidationResultHelper.CreateTestResult(
        //        testData != null && testData.ImageFormat != null
        //        && testData.ImageFormat.Length >= (int)minImageFormatLengthArg.Value 
        //        && testData.ImageFormat.Length < (int)maxImageFormatLengthArg.Value
        //        && testData.City != null 
        //        && testData.City.Length >= (int)minCityLengthArg.Value 
        //        && testData.City.Length < (int)maxCityLengthArg.Value
        //        && testData.ImageSize >= (long)minImageSizeArg.Value
        //        && testData.ImageSize < (long)maxImageSizeArg.Value
        //        && testData.DateOfBirth >= (DateTime)minDateOfBirthArg.Value
        //        && testData.DateOfBirth < (DateTime)maxDateOfBirthArg.Value
        //        && testData.Street != null 
        //        && testData.Street.Length >= (int)minStreetLengthArg.Value
        //        && testData.Street.Length < (int)maxStreetLengthArg.Value
        //        && testData.PostalCode != null && testData.PostalCode.Length > 0);

        //    var templates = new Dictionary<ValidationRuleName, string>(){
        //        { ValidationRuleName.NotNull , "{PropertyName} is required."},
        //        { ValidationRuleName.NotEmpty , "{PropertyName} shall not be empty."},
        //        { ValidationRuleName.MinMax, "{PropertyName} shall be greater than or equal to {MinimumValue} but " +
        //            "less than {MaximumValue}. It is {PropertyValue}."}
        //    };

        //    // Building context test object

        //    // providers
        //    var profileProvider = new TargetProvider<SampleProfile>(SampleProfileComparer.Default, () => new());
        //    var addressProvider = new TargetProvider<Address>(AddressComparer.Default, () => new());
        //    var intProvider = new TargetProvider<int>(() => int.MinValue);
        //    var stringProvider = new TargetProvider<string>(() => string.Empty);
        //    var imageUploadProvider = new TargetProvider<ImageUpload>(ImageUploadComparer.Default, () => new());
        //    var longProvider = new TargetProvider<long>(() => long.MinValue);
        //    var dateTimeProvider = new TargetProvider<DateTime>();

        //    // essential transformers
        //    var addressTransformExpress = ((Expression<Func<SampleProfile, Address>>)(s => new()))
        //        .Map(a => a.City, s => s.City)
        //        .Map(a => a.Country, s => s.Country)
        //        .Map(a => a.PostalCode, s => s.PostalCode)
        //        .Map(a => a.Street, s => s.Street);
        //    var addressTransformer = new TargetTransformer<SampleProfile, Address>(addressTransformExpress);

        //    var imageUploadTransformExpress = ((Expression<Func<SampleProfile, ImageUpload>>)(s => new()))
        //        .Map(i => i.FileName, s => s.FileName)
        //        .Map(i => i.ImageFormat, s => s.ImageFormat)
        //        .Map(i => i.ImageSize, s => s.ImageSize);
        //    var imageUploadTransformer = new TargetTransformer<SampleProfile, ImageUpload>(imageUploadTransformExpress);
            
        //    var propertyParameter = new TemplateParameterRecord("PropertyName", TemplateParameterType.Path, ".");
        //    var minParameter = new TemplateParameterRecord("MinimumValue", TemplateParameterType.Argument, null, new ArgumentRecord(null, ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MinimumValue, null));
        //    var maxParameter = new TemplateParameterRecord("MaximumValue", TemplateParameterType.Argument, null, new ArgumentRecord(null, ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue, null));
        //    var propertyValueParameter = new TemplateParameterRecord("PropertyValue", TemplateParameterType.Target, ".");

        //    var expectedParameters = ((object[])[
        //        "{Address}.Street.Length",
        //        minStreetLengthArg.Value,
        //        maxStreetLengthArg.Value,
        //        streetLength
        //    ]).ToHashSet();

        //    //Address composite to be nested in to the root composite
        //    CompositeContextComponent<Address> addressComposite = new(
        //        "", 
        //        null, 
        //        ["City", "Street", "City.Length", "Street.Length", "PostalCode"],
        //        [], // no explicit transformers are needed as all would be generated automatically
        //        new() 
        //        {
        //            { "", addressProvider },
        //            { "City", stringProvider},
        //            { "Street", stringProvider},
        //            { "City.Length", intProvider},
        //            { "Street.Length", intProvider},
        //            { "PostalCode", stringProvider },
        //        },
        //        new() 
        //        {
        //            { "", [] }, //not null rule assumed
        //            { "City", [] },
        //            { "Street", [] },
        //            { "City.Length", [minCityLengthArg, maxCityLengthArg]}, //minmax rule assumed
        //            { "Street.Length", [minStreetLengthArg, maxStreetLengthArg]}, //minmax rule assumed
        //            { "PostalCode", [] }, //not empty rule assumed
        //        },
        //        new() 
        //        {
        //            { "", [propertyParameter] }, //not null rule assumed
        //            { "City", [] },
        //            { "Street", [] },
        //            { "City.Length", [propertyParameter, minParameter, maxParameter, propertyValueParameter]}, //minmax rule assumed
        //            { "Street.Length", [propertyParameter, minParameter, maxParameter, propertyValueParameter]}, //minmax rule assumed
        //            { "PostalCode", [propertyParameter] }, //not empty rule assumed
        //        });

        //    //Root composite
        //    CompositeContextComponent<SampleProfile> rootComposite = new(
        //        "",
        //        null,
        //        [
        //            "{ImageUpload}", 
        //            "{ImageUpload}.ImageFormat", 
        //            "{ImageUpload}.ImageFormat.Length", 
        //            "{ImageUpload}.ImageSize",
        //            "DateOfBirth"
        //        ],
        //        new()
        //        {
        //            { "{ImageUpload}", new TargetTransformer<SampleProfile,object>(s=>imageUploadTransformer.GetTarget(s), typeof(ImageUpload))}
        //        }, // notice that we are creating an ITargetTransformer<SampleProfile, objects> instances
        //        new()
        //        {
        //            { "", profileProvider },
        //            { "{ImageUpload}", imageUploadProvider},
        //            { "{ImageUpload}.ImageFormat", stringProvider},
        //            { "{ImageUpload}.ImageFormat.Length", intProvider},
        //            { "{ImageUpload}.ImageSize", longProvider},
        //            { "DateOfBirth", dateTimeProvider },
        //        },
        //        new()
        //        {
        //            { "", [] }, //not null rule assumed
        //            { "{ImageUpload}", [] }, //not null rule assumed
        //            { "{ImageUpload}.ImageFormat", [] }, //not empty rule assumed
        //            { "{ImageUpload}.ImageFormat.Length", [minImageFormatLengthArg, minImageFormatLengthArg]}, //minmax rule assumed
        //            { "{ImageUpload}.ImageSize", [minImageSizeArg, maxImageSizeArg]}, //minmax rule assumed
        //            { "DateOfBirth", [minDateOfBirthArg, maxDateOfBirthArg]}, //minmax rule assumed
        //        },
        //        new()
        //        {
        //            { "", [propertyParameter] }, //not null rule assumed
        //            { "{ImageUpload}", [propertyParameter] }, //not null rule assumed
        //            { "{ImageUpload}.ImageFormat", [propertyParameter] }, //not empty rule assumed
        //            { "{ImageUpload}.ImageFormat.Length", [propertyParameter, minParameter, maxParameter, propertyValueParameter]}, //minmax rule assumed
        //            { "{ImageUpload}.ImageSize", [propertyParameter, minParameter, maxParameter, propertyValueParameter]}, //minmax rule assumed
        //            { "DateOfBirth", [propertyParameter, minParameter, maxParameter, propertyValueParameter]}, //minmax rule assumed
        //        });

        //    //Nest the address composite inside the root composite
        //    rootComposite.AddComposite(
        //        "{Address}", 
        //        addressComposite,
        //        new TargetTransformer<SampleProfile, object>(s => addressTransformer.GetTarget(s), typeof(Address)));

        //    //Run test
        //    rootComposite.Set(testData);
        //    var streetLengthComponent =  (ISimpleValidationContext<int>)rootComposite.FindContext("{Address}.Street.Length");
        //    Assert.NotNull(streetLengthComponent);
        //    var actualParameters = ((string[])["PropertyName", "MinimumValue", "MaximumValue", "PropertyValue"])
        //        .Select(p=>streetLengthComponent.GetTemplateParameter(p))
        //        .ToHashSet();
        //    Assert.Equal(expectedParameters, actualParameters);

        //}
    }
}
