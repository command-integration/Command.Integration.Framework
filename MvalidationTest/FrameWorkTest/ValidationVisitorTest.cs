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
using MValidation.Builder.DTO;
using MValidation.Builder.Implementation;
using MValidation.Context;
using MValidation.Tree;
using MValidation.Tree.Implementation;

namespace MvalidationTest.FrameWorkTest
{
    public class ValidationVisitorTest : LoggingTest
    {

        [Fact]
        public void CreateTest()
        {
            var mockContext = new Mock<IValidationContext>();
            var mockErrorMessageHandler = new Mock<IValidationErrorMessageHandler>();
            var mockTargetFactory = new Mock<IValidationTargetFactory>();
            var factory = new ValidationTreeFactory(mockTargetFactory.Object);
            var visitor = factory.CreateVisitor(mockContext.Object, mockErrorMessageHandler.Object);
            Assert.NotNull(visitor);
        }

        [Fact]
        public void ValidateTest()
        {
            var profile = new SampleProfile();
            var mockContext = new Mock<IValidationContext>();
            var mockTreeRoot = new Mock<IVisitable>();
            var mockErrorMessageHandler = new Mock<IValidationErrorMessageHandler>();
            
            mockContext.Setup(c => c.SetTarget(It.IsAny<SampleProfile>()))
                .Verifiable();
            
            mockTreeRoot.Setup(r => r.Accept(It.IsAny<IValidationVisitor>()))
                .Verifiable();

            var mockTargetFactory = new Mock<IValidationTargetFactory>();
            var factory = new ValidationTreeFactory(mockTargetFactory.Object);
            var visitor = factory.CreateVisitor(mockContext.Object, mockErrorMessageHandler.Object);
            var errorMessages = visitor.Validate(mockTreeRoot.Object, profile);

            Assert.Empty(errorMessages);
            mockContext.Verify(c=>c.SetTarget(It.IsAny<SampleProfile>()), Times.Once);
            mockTreeRoot.Verify(r=>r.Accept(visitor), Times.Once);
        }

        [Fact]
        public void VisitCompliedValidationRuleTest()
        {
            var target = "Name";
            var compliance = new ValidationResult.Compliant();
            var mockContext = new Mock<IValidationContext>();
            var mockTreeRoot = new Mock<IVisitable>();
            var mockErrorMessageHandler = new Mock<IValidationErrorMessageHandler>();
            var mockRule = new Mock<IValidationRule<string>>();

            string? contextTarget = null;
            mockContext.Setup(c=>c.SetTarget(It.IsAny<string>()))
                .Callback((string t)=>contextTarget = t);
            mockContext.Setup(c=>c.GetTarget<string>())
                .Returns(()=>contextTarget)
                .Verifiable();

            string? actualTarget = null;
            mockRule.Setup(r => r.SetContext(mockContext.Object));
            mockRule.Setup(r=>r.IsValid(It.IsAny<string>()))
                .Callback((string t)=>actualTarget=t)
                .Returns(compliance);

            var mockTargetFactory = new Mock<IValidationTargetFactory>();
            var factory = new ValidationTreeFactory(mockTargetFactory.Object);

            var visitor = factory.CreateVisitor(mockContext.Object, mockErrorMessageHandler.Object);
            visitor.Validate(mockTreeRoot.Object, target);
            visitor.Visit(mockRule.Object);
            Assert.Equal(target, actualTarget);
        }

        [Fact]
        public void VisitNonCompliantTargetValidationRuleTest()
        {
            string? target = "Name";
            var compliance = new ValidationResult.NonCompliant();
            var mockContext = new Mock<IValidationContext>();
            var mockTreeRoot = new Mock<IVisitable>();
            var mockErrorMessageHandler = new Mock<IValidationErrorMessageHandler>();
            var mockRule = new Mock<IValidationRule<string>>();
            ValidationRuleName expectedRuleName = ValidationRuleName.NotEmpty;
            string? expectedTargetTypeName = "String";

            string? contextTarget = "Name";
            mockContext.Setup(c => c.SetTarget(It.IsAny<string>()))
                .Callback((string t) => contextTarget = t);
            mockContext.Setup(c => c.GetTarget<string>())
                .Returns(() => contextTarget)
                .Verifiable();

            string? actualTarget = null;
            mockRule.SetupGet(r=>r.Name).Returns(expectedRuleName);
            mockRule.Setup(r => r.SetContext(mockContext.Object));
            mockRule.Setup(r => r.IsValid(It.IsAny<string>()))
                .Callback((string t) => actualTarget = t)
                .Returns(compliance);

            ValidationRuleName actualRuleName = ValidationRuleName.None;
            string? actualTargetTypeName = null;
            mockErrorMessageHandler.Setup(h => h.ParseErrorMessage(It.IsAny<ValidationRuleName>(), It.IsAny<string>()))
                .Callback((ValidationRuleName n, string t) => { actualRuleName = n; actualTargetTypeName = t; });

            var mockTargetFactory = new Mock<IValidationTargetFactory>();
            var factory = new ValidationTreeFactory(mockTargetFactory.Object);

            var visitor = factory.CreateVisitor(mockContext.Object, mockErrorMessageHandler.Object);
            visitor.Validate(mockTreeRoot.Object, target);
            visitor.Visit(mockRule.Object);
            Assert.Equal(expectedTargetTypeName, actualTargetTypeName);
            Assert.Equal(expectedRuleName, actualRuleName);
        }

        [Fact]
        public void VisitTargetTest()
        {
            var mockContext = new Mock<IValidationContext>();
            var mockTreeRoot = new Mock<IVisitable>();
            var mockErrorMessageHandler = new Mock<IValidationErrorMessageHandler>();
            var mockTarget = new Mock<ValidationTarget<string>>();
            var mockRule = new Mock<IValidationRule<string>>();

            mockTarget.SetupGet(t => t.Rules).Returns([mockRule.Object]);

            var mockTargetFactory = new Mock<IValidationTargetFactory>();
            var factory = new ValidationTreeFactory(mockTargetFactory.Object);
            var visitor = factory.CreateVisitor(mockContext.Object, mockErrorMessageHandler.Object);
            mockRule.Setup(r => r.Accept(It.IsAny<ValidationVisitor>())).Verifiable();
            visitor.Visit(mockTarget.Object);
            mockRule.Verify(r=>r.Accept(visitor), Times.Once);
        }

        [Fact]
        public void VisitCompositeTargetTest()
        {
            var mockContext = new Mock<IValidationContext>();
            var mockTreeRoot = new Mock<IVisitable>();
            var mockErrorMessageHandler = new Mock<IValidationErrorMessageHandler>();
            var mockCompositeTarget = new Mock<CompositeValidationTarget<string>>();
            var mockTarget = new Mock<IValidationTarget>();

            mockCompositeTarget.SetupGet(t => t.Targets).Returns([mockTarget.Object]);

            var mockTargetFactory = new Mock<IValidationTargetFactory>();
            var factory = new ValidationTreeFactory(mockTargetFactory.Object);
            var visitor = factory.CreateVisitor(mockContext.Object, mockErrorMessageHandler.Object);
            mockTarget.Setup(r => r.Accept(It.IsAny<ValidationVisitor>())).Verifiable();
            visitor.Visit(mockCompositeTarget.Object);
            mockTarget.Verify(r => r.Accept(visitor), Times.Once);
        }
    }
}
