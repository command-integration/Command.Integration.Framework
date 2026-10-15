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
using MValidation.Context;
using MValidation.Context.DTO;
using MValidation.Entities;
using MValidation.Persistence;
using MValidation.Persistence.Implementation;
using MValidation.Tree.Implementation;

namespace MvalidationTest.PersistenceTest
{
    public class PersistentStateTest : LoggingTest
    {
        (
            Mock<IPersistentStateFactory>, 
            Mock<ICompositePersistentState>, 
            Mock<IPersistentStateBuilder<Subject>>,
            Mock<IContextFactory>) 
            MockStateFactory<Subject>(
                IEnumerable<Subject> emptyValues,
                IEnumerable<Subject> nullValues,
                IComparer<Subject> comparer
            )
        {
            var mockContextFactory = new Mock<IContextFactory>();
            var mockStateFactory = new Mock<IPersistentStateFactory>();
            var mockTransformerCreator = new Mock<ITransformerCreator>();
            mockStateFactory.SetupGet(f=>f.ContextFactory).Returns(mockContextFactory.Object);
            mockStateFactory.Setup(f=>f.CreateTransformerCreator())
                .Returns(mockTransformerCreator.Object)
                .Verifiable();
            var (mockRoot, mockRootBuilder) = MockCompositeState(
                mockStateFactory, null,string.Empty,emptyValues, nullValues, comparer);
            return (mockStateFactory, mockRoot, mockRootBuilder, mockContextFactory);
        }

        (Mock<ICompositePersistentState>, Mock<IPersistentStateBuilder<TComposite>>) MockCompositeState<TComposite>(
            Mock<IPersistentStateFactory> mockFactory,
            Mock<ICompositePersistentState>? mockParent,
            string name,
            IEnumerable<TComposite> emptyValues,
            IEnumerable<TComposite> nullValues,
            IComparer<TComposite> comparer)
        {
            var mockComposite = new Mock<ICompositePersistentState>();
            var mockCompositeBuilder = new Mock<IPersistentStateBuilder<TComposite>>();
            var (mockState,mockStateBuilder) = MockPersistentState<TComposite>(
                mockFactory, name, null, emptyValues, nullValues, comparer);
            mockFactory.Setup(f => f.CreateCompositePersistentState<TComposite>(
                (mockParent == null) ? null : mockParent.Object, name, mockState.Object)).Returns(mockComposite.Object);
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TComposite>(mockComposite.Object))
                .Returns(mockCompositeBuilder.Object);
            mockComposite.Setup(b=>b.Replace(It.IsAny<IPersistentState>(), It.IsAny<IPersistentState>()))
                .Verifiable();
            return (mockComposite,mockCompositeBuilder);
        }

        (Mock<ICompositePersistentState>, Mock<IPersistentStateBuilder<TComposite>>) MockCompositeState<TComposite,TState>(
            Mock<IPersistentStateFactory> mockFactory,
            Mock<ICompositePersistentState>? mockParent,
            string name,
            IPersistentState state)
        {
            var mockComposite = new Mock<ICompositePersistentState>();
            var mockCompositeBuilder = new Mock<IPersistentStateBuilder<TComposite>>();
            mockFactory.Setup(f => f.CreateCompositePersistentState<TComposite>(
                (mockParent == null) ? null : mockParent.Object, name, state)).Returns(mockComposite.Object);
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TComposite>(mockComposite.Object))
                .Returns(mockCompositeBuilder.Object);
            mockCompositeBuilder.Setup(c => c.CreateContext(It.IsAny<ContextDTO<TComposite, TState>>(), It.IsAny<IComparer<TState>>()))
                .Verifiable();
            mockCompositeBuilder.Setup(c => c.CreateContext(It.IsAny<ContextDTO<TComposite, TState>>(), It.IsAny<IPersistentValidationFunction>()))
                .Verifiable();
            return (mockComposite, mockCompositeBuilder);
        }

        (Mock<IPersistentState>, Mock<IPersistentStateBuilder<TTarget>>)
            MockPersistentState<TTarget>(
            Mock<IPersistentStateFactory> mockFactory,
            string name,
            Mock<ICompositePersistentState> mockParent,
            IEnumerable<TTarget> emptyValues,
            IEnumerable<TTarget> nullValues,
            IComparer<TTarget> comparer)
        {
            var mockState = new Mock<IPersistentState>();
            var mockStateBuilder = new Mock<IPersistentStateBuilder<TTarget>>();
            mockFactory.Setup(f => f.CreatePersistentState(
                (mockParent == null) ? null : mockParent.Object, name, emptyValues, nullValues, comparer)).Returns(mockState.Object);
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TTarget>(mockState.Object))
                .Returns(mockStateBuilder.Object);
            return(mockState, mockStateBuilder);
        }

        [Fact]
        public void CreationTest()
        {
            var tType = typeof(SampleProfile);
            var cType = typeof(SampleProfileComparer);
            IEnumerable<SampleProfile> emptyValues = [new SampleProfile()];
            IEnumerable<SampleProfile> nullValues = [null];

            var expectedBranch = new Branch(
                new TransformationType(tType.AssemblyQualifiedName!),
                string.Empty,
                new ProviderCreator().CreateProvider<SampleProfile>(
                    emptyValues,
                    nullValues,
                    SampleProfileComparer.Default
                ),
                []
            );
            var mockPersistentStateFactory = new Mock<IPersistentStateFactory>();
            var mockPersistentFactory = new Mock<IPersistanceFactory>();
            var mockContextFactory = new Mock<IContextFactory>();
            var mockParent = new Mock<ICompositePersistentState>();
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            mockProviderCreator.Setup(c=>c.CreateProvider<SampleProfile>(emptyValues, nullValues, SampleProfileComparer.Default))
                .Returns(expectedBranch.Provider);
            //Build test object

            var factory = new PersistentStateFactory(
                mockContextFactory.Object, mockPersistentStateFactory.Object, new TransformerCreator(), mockProviderCreator.Object, mockArgumentCreator.Object);
            var persistentState = factory.CreatePersistentState(mockParent.Object, string.Empty,
                emptyValues, nullValues, SampleProfileComparer.Default);

            Assert.NotNull(persistentState);
            var branch = persistentState.BuildBranch();
            Assert.Equivalent(expectedBranch, branch);
        }

        [Fact]
        public void WithNotNullRuleTest()
        {
            var tType = typeof(string);
            var cType =Comparer<string>.Default.GetType();
            IEnumerable<string> emptyValues = [];
            IEnumerable<string> nullValues = [null];
            var expectedBranch = new Branch(
                new TransformationType(tType.AssemblyQualifiedName!),
                nameof(SampleProfile.Name),
                new ProviderCreator().CreateProvider<string>(
                    emptyValues,
                    nullValues,
                    Comparer<string>.Default
                ),
                [new ValidationRule(ValidationRuleName.NotNull, 0, 
                    new NotNullValidationRule<string>().DefaultErrorMessage,[])]
            );
            var mockPersistentStateFactory = new Mock<IPersistentStateFactory>();
            var mockContextFactory = new Mock<IContextFactory>();
            var mockParent = new Mock<ICompositePersistentState>();
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var mockTemplateRegister = new Mock<IErrorMessageTemplateRegister>();

            mockTemplateRegister.Setup(r => r.GetErrorMessageTemplates()).Returns(
                    new Dictionary<ValidationRuleName, string>()
                    {
                        { ValidationRuleName.NotNull, new NotNullValidationRule<string>().DefaultErrorMessage },
                        { ValidationRuleName.NotEmpty, new NotEmptyValidationRule<string>().DefaultErrorMessage },
                        { ValidationRuleName.MinMax, new MinMaxValidationRule<string>().DefaultErrorMessage }
                    }
                );
            mockContextFactory.Setup(f => f.GetMessageTemplateRegister()).Returns(mockTemplateRegister.Object);
            mockPersistentStateFactory.SetupGet(f => f.ContextFactory).Returns(mockContextFactory.Object);
            mockProviderCreator.Setup(c => c.CreateProvider<string>(emptyValues, nullValues, Comparer<string>.Default))
                .Returns(expectedBranch.Provider);
            //Build test object
            //Build test object

            var factory = new PersistentStateFactory(mockContextFactory.Object, mockPersistentStateFactory.Object, 
                new TransformerCreator(), mockProviderCreator.Object, mockArgumentCreator.Object);
            var persistentState = factory.CreatePersistentState(mockParent.Object, nameof(SampleProfile.Name),
                emptyValues, nullValues, Comparer<string>.Default);
            var persistentStateBuilder = factory.GetPersistentStateBuilder<string>(persistentState);
            persistentStateBuilder.ApplyRule(ValidationRuleName.NotNull, []);
            Assert.NotNull(persistentState);
            var branch = persistentState.BuildBranch();
            Assert.Equivalent(expectedBranch, branch);
        }

        [Fact]
        public void WithNotNullNotEmptyRulesTest()
        {
            var tType = typeof(string);
            var comparer = Comparer<string>.Default;
            var cType = Comparer<string>.Default.GetType();
            IEnumerable<string> emptyValues = [string.Empty];
            IEnumerable<string> nullValues = [null];
            var expectedBranch = new Branch(
                new TransformationType(tType.AssemblyQualifiedName!),
                nameof(SampleProfile.Name),
                new ProviderCreator().CreateProvider(
                    emptyValues,
                    nullValues,
                    comparer
                ),
                [
                    new ValidationRule(ValidationRuleName.NotNull, 0,
                        new NotNullValidationRule<string>().DefaultErrorMessage,[]),
                    new ValidationRule(ValidationRuleName.NotEmpty, 0,
                        new NotEmptyValidationRule<string>().DefaultErrorMessage, [])
                ]
            );
            var mockParent = new Mock<ICompositePersistentState>();
            var mockPersistentStateFactory = new Mock<IPersistentStateFactory>();
            var mockContextFactory = new Mock<IContextFactory>();
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var mockTemplateRegister = new Mock<IErrorMessageTemplateRegister>();

            mockTemplateRegister.Setup(r => r.GetErrorMessageTemplates()).Returns(
                    new Dictionary<ValidationRuleName, string>() 
                    { 
                        { ValidationRuleName.NotNull, new NotNullValidationRule<string>().DefaultErrorMessage },
                        { ValidationRuleName.NotEmpty, new NotEmptyValidationRule<string>().DefaultErrorMessage },
                        { ValidationRuleName.MinMax, new MinMaxValidationRule<string>().DefaultErrorMessage }
                    }
                );
            mockContextFactory.Setup(f => f.GetMessageTemplateRegister()).Returns(mockTemplateRegister.Object);
            mockPersistentStateFactory.SetupGet(f => f.ContextFactory).Returns(mockContextFactory.Object);
            mockProviderCreator.Setup(c => c.CreateProvider<string>(emptyValues, nullValues, comparer))
                .Returns(expectedBranch.Provider);
            //Build test object

            //Build test object

            var factory = new PersistentStateFactory(mockContextFactory.Object, mockPersistentStateFactory.Object, 
                new TransformerCreator(), mockProviderCreator.Object, mockArgumentCreator.Object);
            var persistentState = factory.CreatePersistentState(mockParent.Object, nameof(SampleProfile.Name),
                emptyValues, nullValues, Comparer<string>.Default);
            var persistentStateBuilder = factory.GetPersistentStateBuilder<string>(persistentState);
            mockPersistentStateFactory.SetupGet(f => f.ContextFactory).Returns(mockContextFactory.Object);
            persistentStateBuilder.ApplyRule(ValidationRuleName.NotNull, []);
            persistentStateBuilder.ApplyRule(ValidationRuleName.NotEmpty, []);
            Assert.NotNull(persistentState);
            var branch = persistentState.BuildBranch();
            Assert.Equivalent(expectedBranch, branch);
        }

        [Fact]
        public void WithMinMaxRuleTest()
        {
            var tType = typeof(int);
            var comparer = Comparer<int>.Default;
            var cType = Comparer<int>.Default.GetType();
            IEnumerable<int> emptyValues = [];
            IEnumerable<int> nullValues = [];
            var transformerCreator = new TransformerCreator();
            var argumentCreator = new ValidationArgumentCreator(transformerCreator);
            var expectedBranch = new Branch(
                new TransformationType(tType.AssemblyQualifiedName!),
                nameof(SampleProfile.Name.Length),
                new ProviderCreator().CreateProvider(
                    emptyValues,
                    nullValues,
                    comparer
                ),
                [
                    new ValidationRule(ValidationRuleName.MinMax, 0,
                        new MinMaxValidationRule<int>().DefaultErrorMessage,
                        [
                            argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MinimumValue, 18, typeof(int))),
                            argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MaximumValue, 65, typeof(int)))
                        ]
                    )
                ]
            );
            var mockParent = new Mock<ICompositePersistentState>();
            var mockPersistentStateFactory = new Mock<IPersistentStateFactory>();
            var mockContextFactory = new Mock<IContextFactory>();
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var mockTemplateRegister = new Mock<IErrorMessageTemplateRegister>();

            mockTemplateRegister.Setup(r => r.GetErrorMessageTemplates()).Returns(
                    new Dictionary<ValidationRuleName, string>() { { ValidationRuleName.MinMax, new MinMaxValidationRule<string>().DefaultErrorMessage } }
                );
            mockContextFactory.Setup(f => f.GetMessageTemplateRegister()).Returns(mockTemplateRegister.Object);
            mockPersistentStateFactory.SetupGet(f => f.ContextFactory).Returns(mockContextFactory.Object);
            mockProviderCreator.Setup(c => c.CreateProvider<int>(emptyValues, nullValues, comparer))
                .Returns(expectedBranch.Provider);
            mockArgumentCreator.Setup(c => c.CreateArgument(It.IsAny<RuleArgument>()))
                .Returns((RuleArgument a) =>
                {
                    return expectedBranch.Rules.SelectMany(r => r.Arguments).First(pa => pa.Name == a.Name);
                });
            //Build test object
            var factory = new PersistentStateFactory(mockContextFactory.Object, mockPersistentStateFactory.Object, 
                new TransformerCreator(), mockProviderCreator.Object, mockArgumentCreator.Object);
            var persistentState = factory.CreatePersistentState(mockParent.Object, nameof(SampleProfile.Name.Length),
                emptyValues, nullValues, Comparer<int>.Default);
            var persistentStateBuilder = factory.GetPersistentStateBuilder<int>(persistentState);
            persistentStateBuilder.ApplyRule(ValidationRuleName.MinMax, 
                [new ValueRuleArgument(ArgumentName.MinimumValue, 18, typeof(int)), new ValueRuleArgument(ArgumentName.MaximumValue, 65, typeof(int))]);
            Assert.NotNull(persistentState);
            var branch = persistentState.BuildBranch();
            Assert.Equivalent(expectedBranch, branch);
        }

        [Fact]
        public void CreateContextTest()
        {
            var comparer = Comparer<int>.Default;
            var contextDto = new ContextDTO<string, int>(nameof(SampleProfile.Name.Length), n => n.Length);
            var (mockFactory, mockProfile, mockProfileBuilder, mockContextFactory) = MockStateFactory<SampleProfile>([], [null], SampleProfileComparer.Default);
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            IEnumerable<int> emptyValues = [];
            IEnumerable<int> nullValues = [];
            mockProviderCreator.Setup(c => c.CreateProvider<int>(emptyValues, nullValues, comparer));
            var factory = new PersistentStateFactory(mockContextFactory.Object, mockFactory.Object, 
                new TransformerCreator(), mockProviderCreator.Object, mockArgumentCreator.Object);
            var persistentState = factory.CreatePersistentState<string>(mockProfile.Object, nameof(SampleProfile.Name), [], [null], Comparer<string>.Default);
            var persistentStateBuilder = factory.GetPersistentStateBuilder<string>(persistentState);
            var (mockNameComposite, mockNameCompositeBuilder) = MockCompositeState<string, int>(mockFactory, mockProfile, nameof(SampleProfile.Name), persistentState);
            persistentStateBuilder.CreateContext(contextDto);

            mockProfile.Verify(p=>p.Replace(persistentState, mockNameComposite.Object));
            mockNameCompositeBuilder.Verify(n => n.CreateContext(contextDto, Comparer<int>.Default));
        }

        [Fact]
        public void CreateExtenderContextTest()
        {
            var comparer = Comparer<TimeSpan>.Default;
            var contextDto = new ContextDTO<DateTime, TimeSpan>(nameof(SampleProfile.DateOfBirth.TimeOfDay), p=>p.TimeOfDay);
            var mockExtender = new Mock<IPersistentValidationFunction>();
            var (mockFactory, mockProfile, mockProfileBuilder, mockContextFactory) = MockStateFactory([], [], Comparer<SampleProfile>.Default);
            var transformerCreator = new TransformerCreator();
            var factory = new PersistentStateFactory(mockContextFactory.Object, mockFactory.Object, 
                transformerCreator, new ProviderCreator(), new ValidationArgumentCreator(transformerCreator));
            var persistentState = factory.CreatePersistentState<DateTime>(mockProfile.Object, nameof(SampleProfile.DateOfBirth), [], [], Comparer<DateTime>.Default);
            var persistentStateBuilder = factory.GetPersistentStateBuilder<DateTime>(persistentState);
            var (mockDateOfBirthComposite, mockDateOfBirthCompositeBuilder) = MockCompositeState<DateTime, TimeSpan>(mockFactory, mockProfile, nameof(SampleProfile.DateOfBirth), persistentState);
            persistentStateBuilder.CreateContext(contextDto, mockExtender.Object);
            mockProfile.Verify(p => p.Replace(persistentState, mockDateOfBirthComposite.Object));
            mockDateOfBirthCompositeBuilder.Verify(n => n.CreateContext(contextDto, mockExtender.Object));
        }
    }
}
