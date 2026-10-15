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

namespace MvalidationTest.ValidationTests
{
    public class SimpleContextComponentTest
    {
        //[Fact]
        //public void NameTest()
        //{
        //    IContextComponent context = new SimpleContextComponent<string>(
        //        nameof(SampleProfile.Name), null, new TargetProvider<string>(()=>string.Empty), [], []);
        //    Assert.Equal(nameof(SampleProfile.Name), context.Name);
        //}

        //[Fact]
        //public void RootParentPathTest()
        //{
        //    var expected = nameof(SampleProfile.Name);
        //    var mockParent = new Mock<IContextComponent>();
        //    mockParent.Setup(m => m.Path)
        //        .Returns(string.Empty);
        //    IContextComponent context = new SimpleContextComponent<string>(nameof(SampleProfile.Name), 
        //        mockParent.Object, new TargetProvider<string>(()=>string.Empty), [], []);
        //    var actual = context.Path;
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void IntermediateParentPathTest()
        //{
        //    var expected = $"{nameof(SampleProfile.Name)}.{nameof(string.Length)}";
        //    var mockParent = new Mock<IContextComponent>();
        //    mockParent.Setup(m => m.Path).Returns(nameof(SampleProfile.Name));
        //    IContextComponent context = new SimpleContextComponent<int>(
        //        nameof(string.Length),
        //        mockParent.Object,
        //        new TargetProvider<int>(), [], []);
        //    var actual = context.Path;
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void StringTargetTest()
        //{
        //    var expected = "NameValue";
        //    ISimpleValidationContext<string> context = new SimpleContextComponent<string>(
        //        nameof(SampleProfile.Name),
        //        null,
        //        new TargetProvider<string>(()=>string.Empty), [], []);
        //    context.Set(expected);
        //    var actual = context.GetTarget();
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void RootTargetTest()
        //{
        //    var expected = new SampleProfile() { Name = "Name", City = "City", DateOfBirth = DateTime.Now.AddYears(-35), ImageSize = (long)7000 };
        //    ISimpleValidationContext<SampleProfile> context = new SimpleContextComponent<SampleProfile>(
        //        "", null, new TargetProvider<SampleProfile>(SampleProfileComparer.Default, () => new SampleProfile()), [], []);
        //    context.Set(expected);
        //    var actual = context.GetTarget();
        //    Assert.Equal(expected, actual, (first, second)=>SampleProfileComparer.Default.Compare(first,second)==0);
        //}

        //[Fact]
        //public void GetConstantArgumentTest()
        //{
        //    var expected = (long)20000;
        //    var argRecord = new ArgumentRecord(".", ArgumentType.Constant, ValidationRuleName.MinMax,
        //        ArgumentName.MinimumValue, expected);
        //    ISimpleValidationContext<long> context = new SimpleContextComponent<long>(
        //        nameof(SampleProfile.ImageSize), null, new TargetProvider<long>(), [argRecord], []);
        //    var actual = context.GetNamedArgument(ValidationRuleName.MinMax, ArgumentName.MinimumValue);
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void GetTargetArgumentTest()
        //{
        //    var expected = 20;
        //    var argRecord = new ArgumentRecord(".", ArgumentType.Target, ValidationRuleName.MinMax,
        //        ArgumentName.MaximumValue);
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), null, new TargetProvider<int>(), [argRecord], []);
        //    context.Set(expected);
        //    var actual = context.GetNamedArgument(ValidationRuleName.MinMax, ArgumentName.MaximumValue);
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void GetFromPathArgumentTest()
        //{
        //    var expected = 15;
        //    var argRecord = new ArgumentRecord(
        //        $"..{nameof(SampleProfile.Street)}.{nameof(string.Length)}",
        //        ArgumentType.FromPath, ValidationRuleName.MinMax, ArgumentName.MinimumValue);
        //    var mockStreetLengthContext = new Mock<ISimpleValidationContext<int>>();
        //    mockStreetLengthContext.Setup(m => m.GetTarget())
        //        .Returns(expected);
        //    var mockParent = new Mock<ICompositeValidationContext<SampleProfile>>();
        //    mockParent.Setup(m => m.FindContext(argRecord.Path.Substring(1)))
        //        .Returns(mockStreetLengthContext.Object);
        //    mockParent.Setup(m=>m.TargetType)
        //        .Returns(typeof(SampleProfile));
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), mockParent.Object, new TargetProvider<int>(), [argRecord], []);
        //    var actual = context.GetNamedArgument(ValidationRuleName.MinMax, ArgumentName.MinimumValue);
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void ArgumentNotFoundExceptionTest()
        //{
        //    var argRecord = new ArgumentRecord(
        //        ".", ArgumentType.Constant, ValidationRuleName.MinMax, ArgumentName.MaximumValue);
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), null, new TargetProvider<int>(), [argRecord], []);
        //    Assert.Throws<ArgumentException>(() => context.GetNamedArgument(ValidationRuleName.NotNull,
        //        ArgumentName.MaximumValue));
        //}

        //[Fact]
        //public void ArgumentNotOfExpectedTypeTest()
        //{
        //    var argRecord = new ArgumentRecord(
        //        $"..{nameof(SampleProfile.FileName)}.{nameof(string.Length)}",
        //        ArgumentType.FromPath, ValidationRuleName.MinMax, ArgumentName.MaximumValue);
        //    var mockParent = new Mock<ICompositeValidationContext<SampleProfile>>();
        //    mockParent.Setup(m=>m.TargetType).Returns(typeof(SampleProfile));
        //    mockParent.Setup(m=>m.FindContext(It.IsAny<string>()))
        //        .Returns(mockParent.Object);
        //    mockParent.Setup(m=>m.GetTarget())
        //        .Returns(new SampleProfile());
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), mockParent.Object, new TargetProvider<int>(), [argRecord], []);
        //    Assert.Throws<ArgumentException>(()=>context.GetNamedArgument(ValidationRuleName.NotNull,
        //        ArgumentName.MaximumValue));
        //}

        //[Fact]
        //public void ConstantTemplateParameterTest()
        //{
        //    var expected = "Name";
        //    var paramRecord = new TemplateParameterRecord("Property", TemplateParameterType.Constant,
        //        string.Empty, expected);
        //    ISimpleValidationContext<string> context = new SimpleContextComponent<string>(
        //        nameof(SampleProfile.Name), null, new  TargetProvider<string>(), [], [paramRecord]);
        //    var actual = context.GetTemplateParameter("Property");
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void PathTemplateParameterTest()
        //{
        //    var expected = "Name.Length";
        //    var parameterRecord = new TemplateParameterRecord("Property", TemplateParameterType.Path, ".");
        //    var mockParent = new Mock<ICompositeValidationContext<string>>();
        //    mockParent.Setup(m=>m.TargetType).Returns(typeof(string));
        //    mockParent.Setup(m => m.Path).Returns("Name");
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), mockParent.Object, new TargetProvider<int>(), [], [parameterRecord]);
        //    var actual = context.GetTemplateParameter("Property");
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void PathTemplateParameterAtDifferentContextTest()
        //{
        //    var expected = "Street.Length";
        //    var parameterRecord = new TemplateParameterRecord("Property", TemplateParameterType.Path, "...Street.Length");
        //    var mockStreetLengthContext = new Mock<ISimpleValidationContext<int>>();
        //    mockStreetLengthContext.Setup(m=>m.Path).Returns(expected);
        //    var mockParent = new Mock<ICompositeValidationContext<string>>();
        //    mockParent.Setup(m=>m.TargetType).Returns(typeof(string));
        //    mockParent.Setup(m=>m.FindContext(parameterRecord.Path!.Substring(1)))
        //        .Returns(mockStreetLengthContext.Object);

        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), mockParent.Object, new TargetProvider<int>(), [], [parameterRecord]);
        //    var actual = context.GetTemplateParameter("Property");
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void NameTemplateParameterTest()
        //{
        //    var expected = "Length";
        //    var parameterRecord = new TemplateParameterRecord("Property", TemplateParameterType.Name, ".");
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(string.Length), null, new TargetProvider<int>(), [], [parameterRecord]);
        //    var actual = context.GetTemplateParameter("Property");
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void NameTemplateParameterAtDifferentContextTest()
        //{
        //    var expected = "Year";
        //    var parameterRecord = new TemplateParameterRecord("Property", TemplateParameterType.Name, "..DateOfBirth.Year");
        //    var mockYearContext = new Mock<ISimpleValidationContext<int>>();
        //    mockYearContext.Setup(m => m.Path).Returns(expected);
        //    var mockParent = new Mock<ICompositeValidationContext<DateTime>>();
        //    mockParent.Setup(m => m.TargetType).Returns(typeof(DateTime));
        //    mockParent.Setup(m => m.FindContext(parameterRecord.Path!.Substring(1)))
        //        .Returns(mockYearContext.Object);

        //    ISimpleValidationContext<string> context = new SimpleContextComponent<string>(
        //        nameof(SampleProfile.Country), mockParent.Object, new TargetProvider<string>(), [],
        //        [parameterRecord]);
        //}

        //[Fact]
        //public void TargetTemplateParameterTest()
        //{
        //    var expected = DateTime.Now.Year;
        //    var parameterRecord = new TemplateParameterRecord("PropertyValue", TemplateParameterType.Target, ".");
        //    ISimpleValidationContext<int> context = new SimpleContextComponent<int>(
        //        nameof(DateTime.Year), null, new TargetProvider<int>(), [], [parameterRecord]);
        //    context.Set(DateTime.Now.Year);
        //    var actual = context.GetTemplateParameter("PropertyValue");
        //    Assert.Equal(expected, actual);
        //}

        //[Fact]
        //public void TargetTemplateParameterAtDifferentContextTest()
        //{
        //    var expected = "JPEG";
        //    var parameterRecord = new TemplateParameterRecord("ContentType", TemplateParameterType.Target, "..ImageFormat");
        //    var mockImageFormatContext = new Mock<ISimpleValidationContext<string>>();
        //    mockImageFormatContext.Setup(m => m.GetTarget()).Returns(expected);
        //    var mockParent = new Mock<ICompositeValidationContext<SampleProfile>>();
        //    mockParent.Setup(m=>m.TargetType).Returns(typeof(SampleProfile));
        //    mockParent.Setup(m=>m.FindContext(parameterRecord.Path!.Substring(1)))
        //        .Returns(mockImageFormatContext.Object);

        //    ISimpleValidationContext<string> context = new SimpleContextComponent<string>(
        //        nameof(SampleProfile.FileName), mockParent.Object, new TargetProvider<string>(), [], [parameterRecord]);
        //    var actual = context.GetTemplateParameter("ContentType");
        //    Assert.Equal(expected, actual);
        //}
    }
}
