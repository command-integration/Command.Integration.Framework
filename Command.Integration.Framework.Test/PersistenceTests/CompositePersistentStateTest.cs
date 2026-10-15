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
using MValidation.Context;
using MValidation.Context.DTO;
using MValidation.Context.Implementation;
using MValidation.Entities;
using MValidation.Persistence;
using MValidation.Persistence.Implementation;
using MValidation.Tree.Implementation;
using System.Linq.Expressions;
using System.Text.Json;

namespace MvalidationTest.PersistenceTest
{
    public class CompositePersistentStateTest : LoggingTest
    {

        (
            Mock<IPersistentStateFactory>, 
            Mock<ICompositePersistentState>, 
            Mock<IPersistentStateBuilder<Subject>>,
            Mock<IContextFactory>
        )
    MockStateFactory<Subject>(
        IEnumerable<Subject> emptyValues,
        IEnumerable<Subject> nullValues,
        IComparer<Subject> comparer
    )
        {
            var mockStateFactory = new Mock<IPersistentStateFactory>();
            var mockContextFactory = new Mock<IContextFactory>();
            var (mockRoot, mockRootBuilder) = MockCompositeState(
                mockStateFactory, null, string.Empty, emptyValues, nullValues, comparer);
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
            var mockContextStateFactory = new Mock<IContextStateFactory>();
            var mockTransformerCreator = new Mock<ITransformerCreator>();
            var mockComposite = new Mock<ICompositePersistentState>();
            var mockCompositeBuilder = new Mock<IPersistentStateBuilder<TComposite>>();
            var (mockState, mockStateBuilder) = MockPersistentState<TComposite>(
                mockFactory, name, null, emptyValues, nullValues, comparer);
            mockFactory.Setup(f => f.CreateCompositePersistentState<TComposite>(
                (mockParent == null) ? null : mockParent.Object, name, mockState.Object)).Returns(mockComposite.Object);
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TComposite>(mockComposite.Object))
                .Returns(mockCompositeBuilder.Object);
            mockComposite.Setup(b => b.Replace(It.IsAny<IPersistentState>(), It.IsAny<IPersistentState>()))
                .Verifiable();
            return (mockComposite, mockCompositeBuilder);
        }

        (Mock<ICompositePersistentState>, Mock<IPersistentStateBuilder<TComposite>>) MockCompositeState<TComposite, TState>(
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
                (mockParent == null)?null:mockParent.Object, name, emptyValues, nullValues, comparer)).Returns(mockState.Object);
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TTarget>(mockState.Object))
                .Returns(mockStateBuilder.Object);
            return (mockState, mockStateBuilder);
        }

        (Mock<IPersistentState>, Mock<IPersistentStateBuilder<TTarget>>)
            MockPersistentState<TTarget>(
            Mock<IPersistentStateFactory> mockFactory,
            string name,
            IEnumerable<TTarget> emptyValues,
            IEnumerable<TTarget> nullValues,
            IComparer<TTarget> comparer,
            Branch branch)
        {
            var mockState = new Mock<IPersistentState>();
            var mockStateBuilder = new Mock<IPersistentStateBuilder<TTarget>>();
            mockFactory.Setup(f => f.CreatePersistentState(
                null, name, emptyValues, nullValues, comparer)).Returns(
                ()=>
                {
                    return mockState.Object;
                }
            );
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TTarget>(mockState.Object))
                .Returns(mockStateBuilder.Object);
            mockState.Setup(s=>s.BuildBranch())
                .Returns(branch);
            return (mockState, mockStateBuilder);
        }
        (Mock<IPersistentState>, Mock<IPersistentStateBuilder<TTarget>>) MockPersistentState<TTarget>(
            Mock<IPersistentStateFactory> mockFactory,
            ICompositePersistentState parent,
            string name,
            IEnumerable<TTarget> emptyValues,
            IEnumerable<TTarget> nullValues,
            IComparer<TTarget> comparer,
            Branch branch)
        {
            var mockState = new Mock<IPersistentState>();
            var mockStateBuilder = new Mock<IPersistentStateBuilder<TTarget>>();
            mockFactory.Setup(f => f.CreatePersistentState(
                parent, name, emptyValues, nullValues, comparer)).Returns(
                () =>
                {
                    return mockState.Object;
                }
            );
            mockFactory.Setup(f => f.GetPersistentStateBuilder<TTarget>(mockState.Object))
                .Returns(mockStateBuilder.Object);
            mockState.Setup(s => s.BuildBranch())
                .Returns(branch);
            return (mockState, mockStateBuilder);
        }
        Mock<ITransformerCreator> MockTransformerCreator<Subject,TTarget>(Mock<IPersistentStateFactory> mockFactory, Transformer? transformer)
        {
            var mockTransformer = new Mock<ITransformerCreator>();
            mockFactory.Setup(f => f.CreateTransformerCreator())
                .Returns(mockTransformer.Object);
            mockTransformer.Setup(t=>t.CreateTransformer(It.IsAny<Expression<Func<Subject,TTarget>>>()))
                .Returns(transformer);
            return mockTransformer;
        }

        [Fact]
        public void CreateRootTest()
        {
            //Test data
            var mockTransformerCreator = new Mock<ITransformerCreator>(); 
            var mockContextFactory = new Mock<IContextFactory>();
            var mockPersistentStateFactory = new Mock<IPersistentStateFactory>();
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var tType = typeof(SampleProfile);
            var cType = typeof(SampleProfileComparer);
            var expectedBranch = new Branch(
                new TransformationType(tType.AssemblyQualifiedName!),
                string.Empty,
                new ProviderCreator().CreateProvider(
                    [],
                    [],
                    SampleProfileComparer.Default
                ),
                []
            );

            var expectedNode = new Node(
                expectedBranch,                
                []
            );
            var (defaultState, defaultStateBuilder) = MockPersistentState<SampleProfile>(mockPersistentStateFactory, string.Empty, [], [], SampleProfileComparer.Default, expectedBranch);

            //Test object
            var factory = new PersistentStateFactory(mockContextFactory.Object, mockPersistentStateFactory.Object, 
                mockTransformerCreator.Object, mockProviderCreator.Object, mockArgumentCreator.Object);
            var persistentCompositeState = factory.CreateCompositePersistentState(
                null, string.Empty, [], [], SampleProfileComparer.Default
            );

            //Verify
            Assert.NotNull( persistentCompositeState );
            var node = persistentCompositeState.BuildBranch();
            Assert.Equivalent(expectedNode, node );
        }

        [Fact]
        public void DefaultBranchWithNotNullRuleTest()
        {
            var comparer = Comparer<string>.Default;
            var cType = comparer.GetType();
            var sTransformationType = new TransformationType(typeof(SampleProfile).AssemblyQualifiedName!);
            var tTransformationType = new TransformationType(typeof(string).AssemblyQualifiedName!);
            var cTransformationType = new TransformationType(cType.AssemblyQualifiedName!);
            IEnumerable<string> emptyValues = [];
            IEnumerable<string> nullValues = [null];
            var expectedBranch = new Branch(
                tTransformationType,
                nameof(SampleProfile.Name),
                new ProviderCreator().CreateProvider(
                    emptyValues.Select(v => JsonSerializer.Serialize(v)),
                    nullValues.Select(v => JsonSerializer.Serialize(v)),
                    comparer
                ),
                [
                    new ValidationRule(MValidation.ValidationRuleName.NotNull, 0,
                        new NotNullValidationRule<string>().DefaultErrorMessage,[]
                    )
                ]
            );
            var expectedNode = new Node(
                expectedBranch,
                []
            );
            var (mockFactory, mockProfile, _, mockContextFactory) = MockStateFactory([], [], SampleProfileComparer.Default);
            var (mockName, mockNameBuilder) = MockPersistentState<string>(
                mockFactory, "Name", emptyValues, nullValues, comparer, expectedBranch
            );
            var mockTransformerCreator = MockTransformerCreator<SampleProfile, string>(mockFactory, null);
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var factory = new PersistentStateFactory(
                mockContextFactory.Object, mockFactory.Object, 
                mockTransformerCreator.Object, mockProviderCreator.Object,mockArgumentCreator.Object);
            var nameComposite = factory.CreateCompositePersistentState(mockProfile.Object, "Name", emptyValues, nullValues, comparer);
            var nameCompositeBuilder = factory.GetPersistentStateBuilder<string>(nameComposite);
            nameCompositeBuilder.ApplyRule(MValidation.ValidationRuleName.NotNull, []);
            var node = nameComposite.BuildBranch();
            Assert.Equivalent(expectedNode, node);
        }
        [Fact]
        public void DefaultBranchWithNotNullNotEmptyRulesTest()
        {
            var comparer = Comparer<string>.Default;
            var cType = comparer.GetType();
            var sTransformationType = new TransformationType(typeof(SampleProfile).AssemblyQualifiedName!);
            var nTransformationType = new TransformationType(typeof(string).AssemblyQualifiedName!);
            var cTransformationType = new TransformationGenericType(
                Comparer<string>.Default.GetType().AssemblyQualifiedName!,
                [nTransformationType]
            );
            IEnumerable<string> emptyValues = [];
            IEnumerable<string> nullValues = [null];
            var expectedBranch = new Branch(
                nTransformationType,
                nameof(SampleProfile.Name),
                new ProviderCreator().CreateProvider(
                    emptyValues.Select(v => JsonSerializer.Serialize(v)),
                    nullValues.Select(v => JsonSerializer.Serialize(v)),
                    comparer
                ),
                [
                    new ValidationRule(MValidation.ValidationRuleName.NotNull, 0,
                        new NotNullValidationRule<string>().DefaultErrorMessage,[]
                    ),
                    new ValidationRule(MValidation.ValidationRuleName.NotEmpty, 0,
                        new NotEmptyValidationRule<string>().DefaultErrorMessage,[]
                    )
                ]
            );
            var expectedNode = new Node(
                expectedBranch,
                []
            );
            var (mockFactory, mockProfile, _, mockContextStateFactory) = MockStateFactory([], [], SampleProfileComparer.Default);
            var (mockName, mockNameBuilder) = MockPersistentState<string>(
                mockFactory, "Name", emptyValues, nullValues, comparer, expectedBranch
            );
            var mockTransformerCreator = MockTransformerCreator<SampleProfile, string>(mockFactory, null);
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var factory = new PersistentStateFactory(mockContextStateFactory.Object, mockFactory.Object, 
                mockTransformerCreator.Object, mockProviderCreator.Object, mockArgumentCreator.Object);
            var nameComposite = factory.CreateCompositePersistentState<string>(mockProfile.Object, "Name", emptyValues, nullValues, comparer);
            var nameCompositeBuilder = factory.GetPersistentStateBuilder<string>(nameComposite);
            nameCompositeBuilder.ApplyRule(MValidation.ValidationRuleName.NotNull, []);
            var node = nameComposite.BuildBranch();
            Assert.Equivalent(expectedNode, node);
        }
        
        [Fact]
        public void CreateContextWithMinMaxRuleTest()
        {
            var transformerCreator = new TransformerCreator();
            var nComparer = Comparer<string>.Default;
            var ncType = nComparer.GetType();
            var lComparer = Comparer<int>.Default;
            var sTransformationType = new TransformationType(typeof(SampleProfile).AssemblyQualifiedName!);
            var nTransformationType = new TransformationType(typeof(string).AssemblyQualifiedName!);
            var lTransformationType = new TransformationType(typeof(int).AssemblyQualifiedName!);
            var ncTransformationType = new TransformationGenericType(
                Comparer<string>.Default.GetType().AssemblyQualifiedName!,
                [nTransformationType]
            );
            var lcTransformationType = new TransformationGenericType(
                Comparer<int>.Default.GetType().AssemblyQualifiedName!,
                [lTransformationType]
            );
            var argumentCreator = new ValidationArgumentCreator(transformerCreator);
            IEnumerable<string> emptyValues = [];
            IEnumerable<string> nullValues = [null];
            var expectedDefaultBranch = new Branch(
                nTransformationType,
                nameof(SampleProfile.Name),
                new ProviderCreator().CreateProvider(
                    emptyValues.Select(v => JsonSerializer.Serialize(v)),
                    nullValues.Select(v => JsonSerializer.Serialize(v)),
                    nComparer
                ),
                [
                    new ValidationRule(MValidation.ValidationRuleName.NotNull, 0,
                        new NotNullValidationRule<string>().DefaultErrorMessage,[]
                    ),
                    new ValidationRule(MValidation.ValidationRuleName.NotEmpty, 0,
                        new NotEmptyValidationRule<string>().DefaultErrorMessage,[]
                    )
                ]
            );
            var expectedLengthBranch = new Branch(
                lTransformationType,
                nameof(string.Length),
                new ProviderCreator().CreateProvider(
                    [],
                    [],
                    lComparer
                ),
                [
                    new ValidationRule(MValidation.ValidationRuleName.MinMax, 0,
                        new MinMaxValidationRule<string>().DefaultErrorMessage,
                        [
                            argumentCreator.CreateArgument(new ValueRuleArgument( ArgumentName.MinimumValue, 25, typeof(int))),
                            argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MaximumValue, 75, typeof(int)))
                        ]
                    )
                ]
            );
            var expectedTransformer = new TransformerCreator().CreateTransformer<string, int>(s => s.Length);
            var expectedNode = new Node(
                expectedDefaultBranch,
                [
                    new BranchWithTransformer(
                        nameof(string.Length),
                        expectedTransformer,
                        expectedLengthBranch
                    )
                ]
            );
            var (mockFactory, mockProfile, _, mockContextStateFactory) = MockStateFactory([], [], SampleProfileComparer.Default);
            var (mockName, mockNameBuilder) = MockPersistentState<string>(
                mockFactory, "Name", emptyValues, nullValues, nComparer, expectedDefaultBranch
            );
            var mockTransformerCreator = MockTransformerCreator<string, int>(mockFactory, expectedTransformer);
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var factory = new PersistentStateFactory(mockContextStateFactory.Object, mockFactory.Object, 
                mockTransformerCreator.Object, mockProviderCreator.Object, mockArgumentCreator.Object);
            var nameComposite = factory.CreateCompositePersistentState(mockProfile.Object, "Name", emptyValues, nullValues, nComparer);
            var nameCompositeBuilder = factory.GetPersistentStateBuilder<string>(nameComposite);
            var (mockLength, mockLengthBuilder) = MockPersistentState<int>(
                mockFactory, nameComposite, "Length", [], [], lComparer, expectedLengthBranch
            );
            nameCompositeBuilder.CreateContext(new ContextDTO<string, int>("Length", s => s.Length));

            var node = nameComposite.BuildBranch();
            Assert.Equivalent(expectedNode, node);
        }
        [Fact]
        public void CreateExtenderContextTest()
        {
            var pComparer = SampleProfileComparer.Default;
            var pcType = pComparer.GetType();
            var aComparer = AddressComparer.Default;
            var acType = aComparer.GetType();
            Expression<Func<SampleProfile, Address>> expression = p => new Address()
            {
                City = p.City,
                Country = p.Country,
                PostalCode = p.PostalCode,
                Street = p.Street
            };

            var pTransformationType = new TransformationType(typeof(SampleProfile).AssemblyQualifiedName!);
            var aTransformationType = new TransformationType(typeof(Address).AssemblyQualifiedName!);
            var pcTransformationType = new TransformationType(
                pComparer.GetType().AssemblyQualifiedName!);
            var acTransformationType = new TransformationType(
                aTransformationType.GetType().AssemblyQualifiedName!);
            IEnumerable<SampleProfile> emptyValues = [];
            IEnumerable<SampleProfile> nullValues = [null];
            var expectedDefaultBranch = new Branch(
                pTransformationType,
                string.Empty,
                new ProviderCreator().CreateProvider<SampleProfile>(
                    emptyValues,
                    nullValues,
                    pComparer
                ),
                [
                    new ValidationRule(MValidation.ValidationRuleName.NotNull, 0,
                        new NotNullValidationRule<string>().DefaultErrorMessage,[]
                    )
                ]
            );
            var extenderRootDefaultBranch = new Branch(
                aTransformationType,
                nameof(Address),
                new ProviderCreator().CreateProvider<Address>(
                    [],
                    [],
                    aComparer
                ),
                [
                    new ValidationRule(MValidation.ValidationRuleName.NotNull, 0,
                        new MinMaxValidationRule<string>().DefaultErrorMessage,
                        []
                    )
                ]
            );
            var expectedExtenderNode = new Node(
                extenderRootDefaultBranch,
                []
            );
            var expectedTransformer = new TransformerCreator().CreateTransformer(expression);
            var expectedNode = new Node(
                expectedDefaultBranch,
                [
                    new BranchWithTransformer(
                        nameof(Address),
                        expectedTransformer,
                        expectedExtenderNode
                    )
                ]
            );

            var mockFactory = new Mock<IPersistentStateFactory>();
            var mockContextFactory = new Mock<IContextFactory>();
            var mockTransformerCreator = MockTransformerCreator<SampleProfile, Address>(mockFactory, expectedTransformer);
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var (mockDefaultProfile, mockDefaultProfileBuilder) = MockPersistentState<SampleProfile>(
                mockFactory, string.Empty, emptyValues, nullValues, SampleProfileComparer.Default, expectedDefaultBranch);
            var mockExtender = new Mock<IPersistentValidationFunction>();
            var (mockRoot, mockRootBuilder) = MockCompositeState(mockFactory, null, string.Empty, [], [], aComparer);

            mockExtender.SetupGet(e => e.Root).Returns(mockRoot.Object);
            mockRoot.Setup(r => r.BuildBranch()).Returns(expectedExtenderNode);
            mockFactory.Setup(f => f.CreateTransformerCreator()).Returns(mockTransformerCreator.Object);

            var factory = new PersistentStateFactory(mockContextFactory.Object, mockFactory.Object, 
                mockTransformerCreator.Object, mockProviderCreator.Object, mockArgumentCreator.Object);
            var profileComposite = factory.CreateCompositePersistentState(null, string.Empty, emptyValues, nullValues, pComparer);
            var profileCompositeBuilder = factory.GetPersistentStateBuilder<SampleProfile>(profileComposite);
            profileCompositeBuilder.CreateContext(new ContextDTO<SampleProfile, Address>(nameof(Address), expression), mockExtender.Object);

            var node = profileComposite.BuildBranch();
            Assert.Equivalent(expectedNode, node);
        }
    }
}
