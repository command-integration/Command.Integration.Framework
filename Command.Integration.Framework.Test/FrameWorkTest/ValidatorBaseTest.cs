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
using MValidation;
using MValidation.Builder;
using MValidation.Builder.DTO;
using MValidation.Context;
using MValidation.Context.DTO;
using MValidation.Extensions;
using MValidation.Implementation;
using MValidation.Tree;
using MValidation.Tree.Implementation;
using System.Linq.Expressions;

namespace MvalidationTest.FrameWorkTest
{
    public class ValidatorBaseTest : LoggingTest
    {
        Mock<IBuilder<Subject>> CreateMockBuilder<Subject>(
                Mock<IBuilderFactory> factory)
        {
            var mockBuilder = new Mock<IBuilder<Subject>>();

            factory.Setup(f => f.CreateBuilder<Subject>())
                .Returns(mockBuilder.Object);
            return mockBuilder;
        }
        Mock<IBuilder<Subject>> CreateMockBuilder<Subject>(
                Mock<IBuilderFactory> factory, 

                ValidatorBuild validatorBuild,
                Mock<ITargetBuilder<Subject>> targetBuilder,
                Mock<IValidationVisitor> visitor)
        {
            var mockBuilder = new Mock<IBuilder<Subject>>();
            
            factory.Setup(f=>f.CreateBuilder<Subject>())
                .Returns(mockBuilder.Object);
            factory.Setup(f=>f.CreateVisitor(validatorBuild))
                .Returns(visitor.Object);
            mockBuilder.Setup(f => f.Build())
                .Returns(validatorBuild);
            mockBuilder.Setup(f => f.On()).Returns(targetBuilder.Object);
            return (mockBuilder);
        }
        void ConfigureBuilder<Subject, TTarget>(
            Mock<IBuilder<Subject>> mockBuilder,
            Mock<ITransformerBuilder<Subject,TTarget>> mockTransformerBuilder)
        {
            mockBuilder.Setup(b=>b.On(It.IsAny<string>(), It.IsAny<Expression<Func<Subject,TTarget>>>()))
                .Returns(mockTransformerBuilder.Object);
        }
        void ConfigureBuilder<Subject, TTarget>(
            Mock<IBuilder<Subject>> mockBuilder,
            Mock<ITargetBuilder<TTarget>> mockTargetBuilder)
        {
            mockBuilder.Setup(b=>b.On(It.IsAny<Expression<Func<Subject,TTarget>>>()))
                .Returns(mockTargetBuilder.Object);
        }

        [Fact]
        public void BuildDefaultBranchTest()
        {
            var mockBuilderFactory = new Mock<IBuilderFactory>();
            var validatorBuild = new ValidatorBuild(
                new Mock<IValidationTree>().Object,
                new Mock<IValidationTreeBuilder>().Object,
                new Mock<IValidationContext>().Object,
                new Mock<IContextBuilder>().Object,
                new Mock<IValidationErrorMessageHandler>().Object
            );
            var mockTargetBuilder = new Mock<ITargetBuilder<SampleProfile>>();
            var mockVisitor = new Mock<IValidationVisitor>();
            var mockBuilder = CreateMockBuilder(
                mockBuilderFactory, validatorBuild, mockTargetBuilder, mockVisitor);
            var validator = new ValidatorBase<SampleProfile>(mockBuilderFactory.Object);
            var actualTargetBuilder = validator.On();
            var actualValidatorBuild = validator.Build();
            Assert.Same(mockTargetBuilder.Object, actualValidatorBuild);
            Assert.Same(validatorBuild, actualValidatorBuild);
        }

        [Fact]
        public void BuildBranchTest()
        {
            var mockBuilderFactory = new Mock<IBuilderFactory>();
            var mockBuilder = CreateMockBuilder<SampleProfile>(mockBuilderFactory);
            var mockTargetBuilder = new Mock<ITargetBuilder<string>>();
            ConfigureBuilder(mockBuilder, mockTargetBuilder);
            var validator = new ValidatorBase<SampleProfile>(mockBuilderFactory.Object);

            var actualTargetBuilder = validator.On(s => s.Name);

            Assert.Same(mockTargetBuilder.Object, actualTargetBuilder);
        }


        [Fact]
        public void BuildTransformBranchTest()
        {
            var mockBuilderFactory = new Mock<IBuilderFactory>();
            var mockBuilder = CreateMockBuilder<SampleProfile>(mockBuilderFactory);
            var mockTransformerBuild = new Mock<ITransformerBuilder<SampleProfile,Address>>();
            ConfigureBuilder(mockBuilder, mockTransformerBuild);
            var validator = new ValidatorBase<SampleProfile>(mockBuilderFactory.Object);
            var actualTransformerBuilder = validator.On("Address", p=>new Address());
            Assert.Same(mockTransformerBuild.Object, actualTransformerBuilder);

        }

        [Fact] 
        public void ValidateTest()
        {
            var mockBuilderFactory = new Mock<IBuilderFactory>();
            var validatorBuild = new ValidatorBuild(
                new Mock<IValidationTree>().Object,
                new Mock<IValidationTreeBuilder>().Object,
                new Mock<IValidationContext>().Object,
                new Mock<IContextBuilder>().Object,
                new Mock<IValidationErrorMessageHandler>().Object
            );
            var mockTargetBuilder = new Mock<ITargetBuilder<SampleProfile>>();
            var mockVisitor = new Mock<IValidationVisitor>();
            mockVisitor.Setup(v => v.Validate(It.IsAny<IVisitable>(), It.IsAny<SampleProfile>()))
                .Returns([]);
            var mockBuilder = CreateMockBuilder(
                mockBuilderFactory, validatorBuild, mockTargetBuilder, mockVisitor);
            var validator = new ValidatorBase<SampleProfile>(mockBuilderFactory.Object);
            var actualErrors = validator.Validate(new SampleProfile());
            Assert.Empty(actualErrors);
        }
    }
}
