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
using MValidation.Interfaces;
using MValidation.Interfaces.Context;
using MValidation.Interfaces.Validators;

namespace MvalidationTest.ValidationTests
{
    public class IValidationContextUnitTest
    {
        public static TestDatasourceFixture Datasource = new();

        //[Fact]
        //public void CurrentPathTest()
        //{
        //    string expected = "some.path";
        //    var mockContext = new Mock<ISimpleValidationContext<SampleProfile>>();
        //    var mockSomePath = new Mock<ISimpleValidationContext<SampleProfile>>();
        //    var mockComposite = new Mock<ICompositeValidationContext<SampleProfile>>();
        //    mockSomePath.Setup(m => m.Path)
        //        .Returns(expected);
        //    mockContext.Setup(m => m.Path)
        //        .Returns(".");
        //    mockComposite.Setup(m=>m.FindContext("."))
        //        .Returns(mockContext.Object);
        //    mockComposite.Setup(m => m.FindContext(expected))
        //        .Returns(mockSomePath.Object);
        //    mockComposite.Setup(m => m.Name)
        //        .Returns(string.Empty);
        //    IValidationContext context = new ValidationContext(mockComposite.Object);
        //    context.CurrentPath = expected;
        //    var actual = context.CurrentPath;
        //    Assert.Equal(expected, actual);
        //}

        //[Theory]
        //[InlineData("", ValidationRuleName.NotNull, ArgumentName.PropertyValue)]
        //[InlineData("Name", ValidationRuleName.NotEmpty, ArgumentName.PropertyName)]
        //[InlineData("Name.Length", ValidationRuleName.MinMax, ArgumentName.MaximumValue)]
        //public void NamedArgumentTest(string path, ValidationRuleName ruleName, ArgumentName argumentName)
        //{
        //    var arguments = new List<ArgumentRecord>()
        //    {
        //        new("",ArgumentType.Constant, ValidationRuleName.NotNull, ArgumentName.PropertyValue, new SampleProfile()),
        //        new("Name", ArgumentType.Constant,ValidationRuleName.NotEmpty, ArgumentName.PropertyName,"Name"),
        //        new("Name.Length", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue,15)
        //    };
        //    var expected = arguments
        //        .Where(a => a.Path == path &&
        //            a.RuleName == ruleName && a.ArgumentName == argumentName)
        //        .Select(a => a.Value)
        //        .FirstOrDefault();
        //    var composite = new CompositeContextComponent<SampleProfile>(
        //        "",
        //        null,
        //        ["Name", "Name.Length"],
        //        new()
        //        {
        //            {"", new TargetProvider<SampleProfile>() },
        //            {"Name", new TargetProvider<string>() },
        //            {"Name.Length", new TargetProvider<int>() },
        //        },
        //        new()
        //        {
        //            {"",[arguments[0]] },
        //            {"Name",[arguments[1]] },
        //            {"Name.Length", [arguments[2]] }
        //        },
        //        new()
        //        {
        //            {"",[] },
        //            {"Name",[] },
        //            {"Name.Length", [] }
        //        });
        //    var context = new ValidationContext(composite);
        //    context.CurrentPath = path;
        //    object? actual;
        //    var argumentRecord = arguments.FirstOrDefault(a => a.Path == path);
        //    if(path == "")
        //        actual = context.GetNamedArgument<SampleProfile>(argumentRecord.RuleName, argumentRecord.ArgumentName);
        //    else if (path == "Name")
        //        actual = context.GetNamedArgument<string>(argumentRecord.RuleName, argumentRecord.ArgumentName);
        //    else
        //        actual = context.GetNamedArgument<int>(argumentRecord.RuleName, argumentRecord.ArgumentName);
        //    Assert.Equal(expected, actual);
        //}

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void SampleProfileTargetProviderTest(SampleProfile profile)
        //{
        //    //Test data
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : profile;
        //    var expected = testData == null;
        //    List<ITargetProvider> providers = [
        //        new TargetProvider<string>(()=>""),
        //        new TargetProvider<ImageUpload>(ImageUploadComparer.Default, ()=>new ImageUpload()),
        //        new TargetProvider<Address>(AddressComparer.Default, ()=>new Address()),
        //        new TargetProvider<SampleProfile>(SampleProfileComparer.Default, ()=>new SampleProfile()),
        //        ];
        //    var composite = new CompositeContextComponent<SampleProfile>(
        //        "",
        //        null,
        //        ["Name", "{ImageUpload}", "{Address}"],
        //        new()
        //        {
        //            { "{ImageUpload}", new TargetTransformer<SampleProfile,object>(s=>new ImageUpload(), typeof(ImageUpload)) },
        //            { "{Address}", new TargetTransformer<SampleProfile,object>(s=>new Address(), typeof(Address)) }
        //        },
        //        new()
        //        {
        //            {"", providers[3] },
        //            {"Name", providers[0] },
        //            {"{ImageUpload}", providers[1] },
        //            {"{Address}", providers[2] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        });
        //    var context = new ValidationContext(composite);
        //    var provider = context.GetProvider<SampleProfile>();
        //    var actual = provider!.IsNull(testData);
        //    Assert.Equal(expected, actual);
        //}
        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void ImageUploadTargetProviderTest(SampleProfile profile)
        //{
        //    //Test data
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : profile;
        //    var imageUploadData = testData == null ? null : new ImageUpload()
        //    {
        //        FileName = testData.FileName,
        //        ImageFormat = testData.ImageFormat,
        //        ImageSize = testData.ImageSize
        //    };
        //    var expected = ImageUploadComparer.Default.Compare(imageUploadData, new ImageUpload()) == 0;
        //    List<ITargetProvider> providers = [
        //        new TargetProvider<string>(()=>""),
        //        new TargetProvider<ImageUpload>(ImageUploadComparer.Default, ()=>new ImageUpload()),
        //        new TargetProvider<Address>(AddressComparer.Default, ()=>new Address()),
        //        new TargetProvider<SampleProfile>(SampleProfileComparer.Default, ()=>new SampleProfile()),
        //        ];
        //    var composite = new CompositeContextComponent<SampleProfile>(
        //        "",
        //        null,
        //        ["Name", "{ImageUpload}", "{Address}"],
        //        new()
        //        {
        //            { "{ImageUpload}", new TargetTransformer<SampleProfile,object>(s=>imageUploadData, typeof(ImageUpload)) },
        //            { "{Address}", new TargetTransformer<SampleProfile,object>(s=>new Address(), typeof(Address)) }
        //        },
        //        new()
        //        {
        //            {"", providers[3] },
        //            {"Name", providers[0] },
        //            {"{ImageUpload}", providers[1] },
        //            {"{Address}", providers[2] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        });
        //    var context = new ValidationContext(composite);
        //    context.CurrentPath = "{ImageUpload}";
        //    var provider = context.GetProvider<ImageUpload>();
        //    var actual = provider!.IsEmpty(imageUploadData);
        //    Assert.Equal(expected, actual);
        //}

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void StringTargetProviderTest(SampleProfile profile)
        //{
        //    //Test data
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : profile;
        //    var name = testData == null ? null : testData.Name;
        //    var expected = name == "";
        //    List<ITargetProvider> providers = [
        //        new TargetProvider<string>(()=>""),
        //        new TargetProvider<ImageUpload>(ImageUploadComparer.Default, ()=>new ImageUpload()),
        //        new TargetProvider<Address>(AddressComparer.Default, ()=>new Address()),
        //        new TargetProvider<SampleProfile>(SampleProfileComparer.Default, ()=>new SampleProfile()),
        //        ];

        //    var composite = new CompositeContextComponent<SampleProfile>(
        //        "",
        //        null,
        //        ["Name", "{ImageUpload}", "{Address}"],
        //        new()
        //        {
        //            { "{ImageUpload}", new TargetTransformer<SampleProfile,object>(s=>new ImageUpload(), typeof(ImageUpload)) },
        //            { "{Address}", new TargetTransformer<SampleProfile,object>(s=>new Address(), typeof(Address)) }
        //        },
        //        new()
        //        {
        //            {"", providers[3] },
        //            {"Name", providers[0] },
        //            {"{ImageUpload}", providers[1] },
        //            {"{Address}", providers[2] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        });
        //    var context = new ValidationContext(composite);
        //    context.CurrentPath = "Name";
        //    var provider = context.GetProvider<string>();
        //    var actual = provider!.IsEmpty(name);
        //    Assert.Equal(expected, actual);
        //}

        //[Theory]
        //[MemberData(nameof(Datasource))]
        //public void PropertyTemplateParameterTest(SampleProfile profile)
        //{
        //    var rnd = new Random();
        //    var testData = rnd.Next(5) == 0 ? null : profile;
        //    var expecected = "SampleProfile is required.";
        //    List<ITargetProvider> providers = [
        //        new TargetProvider<string>(()=>""),
        //        new TargetProvider<ImageUpload>(ImageUploadComparer.Default, ()=>new ImageUpload()),
        //        new TargetProvider<Address>(AddressComparer.Default, ()=>new Address()),
        //        new TargetProvider<SampleProfile>(SampleProfileComparer.Default, ()=>new SampleProfile()),
        //        ];
        //    //Building test object
        //    var templateParameters = new List<TemplateParameterRecord>()
        //    {
        //        new("PropertyName", TemplateParameterType.Constant, "", "SampleProfile"),
        //        new("PropertyValue", TemplateParameterType.Constant, "", "Null"),
        //    };
        //    var composite = new CompositeContextComponent<SampleProfile>(
        //        "",
        //        null,
        //        ["Name", "{ImageUpload}", "{Address}"],
        //        new()
        //        {
        //            { "{ImageUpload}", new TargetTransformer<SampleProfile,object>(s=>new ImageUpload(), typeof(ImageUpload)) },
        //            { "{Address}", new TargetTransformer<SampleProfile,object>(s=>new Address(), typeof(Address)) }
        //        },
        //        new()
        //        {
        //            {"", providers[3] },
        //            {"Name", providers[0] },
        //            {"{ImageUpload}", providers[1] },
        //            {"{Address}", providers[2] }
        //        },
        //        new()
        //        {
        //            {"", [] },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        },
        //        new()
        //        {
        //            {"", templateParameters },
        //            {"Name", [] },
        //            {"{ImageUpload}", [] },
        //            {"{Address}", [] }
        //        });
        //    var context = new ValidationContext(composite);
        //    var actual = $"{context.GetTemplateParameter("PropertyName")} is required.";
        //    Assert.Equal(expecected, actual);
        //}

    }
}
