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

using Microsoft.Extensions.Hosting;
using Moq;
using MValidation;
using MValidation.Builder;
using MValidation.Builder.DTO;
using MValidation.Builder.Implementation;
using MValidation.Context;
using MValidation.Context.DTO;
using MValidation.Context.Implementation;
using MValidation.Context.Interfaces;
using MValidation.Entities;
using MValidation.Persistence;
using MValidation.Persistence.Implementation;
using MValidation.Tree;
using MValidation.Tree.Implementation;
using System.Linq.Expressions;
using System.Text.Json;

namespace MvalidationTest.PersistenceTest
{
    public class ValidationFunctionLoaderTest : LoggingTest
    {
        (
            Mock<IBuilderFactory>, Mock<IPersistentStateFactory>, Mock<IValidationRuleFactory>,
            Mock<ITransformerCreator>, Mock<IProviderCreator>, Mock<IValidationArgumentCreator>
        )
        MockBuilderFactory()
        {
            var mockRuleFactory = new Mock<IValidationRuleFactory>();
            var mockTransformerCreator = new Mock<ITransformerCreator>();
            var mockProviderCreator = new Mock<IProviderCreator>();
            var mockBuilderFactory = new Mock<IBuilderFactory>();
            var mockArgumentCreator = new Mock<IValidationArgumentCreator>();
            var mockPersistentStateFactory = new Mock<IPersistentStateFactory>();
            mockPersistentStateFactory.Setup(f=>f.CreateTransformerCreator())
                .Returns(mockTransformerCreator.Object);
            mockPersistentStateFactory.Setup(f=>f.CreateProviderCreator())
                .Returns(mockProviderCreator.Object);
            mockBuilderFactory.Setup(f => f.GetRuleFactory()).Returns(mockRuleFactory.Object);
            return (mockBuilderFactory, mockPersistentStateFactory, mockRuleFactory, mockTransformerCreator, mockProviderCreator, mockArgumentCreator);
        }

        (Mock<IValidationContext>, Mock<IContextBuilder>,
            Mock<IValidationTree>, Mock<IValidationTreeBuilder>,
            Mock<IValidationErrorMessageHandler>)
        MockValidationTree(Mock<IBuilderFactory> mockBuilderFactory)
        {
            var mockValidationContext = new Mock<IValidationContext>();
            var mockContextBuilder = new Mock<IContextBuilder>();
            var mockValidationTree = new Mock<IValidationTree>();
            var mockValidationTreeBuilder = new Mock<IValidationTreeBuilder>();
            var mockMessageHandler = new Mock<IValidationErrorMessageHandler>();
            var mockBuildFlow = new Mock<IBuildFlow>();

            return (mockValidationContext, mockContextBuilder,
                mockValidationTree, mockValidationTreeBuilder, mockMessageHandler
            );
        }

        (Mock<IBuilder<Subject>>,
            Mock<ITargetBuilder<Subject>>
        ) MockBuilder<Subject>(
            Mock<IBuilderFactory> mockBuilderFactory,
            (Mock<IProviderCreator> Creator, Provider Provider, (IEnumerable<Subject> EmptyValues, IEnumerable<Subject> NullValues, IComparer<Subject> Comparer) Data) provider,
            (Mock<IValidationArgumentCreator> Creator, IEnumerable<PersistentValidationRuleArgument> Arguments) arguments
            )
        {
            var transformerCreator = new TransformerCreator();
            var argumentCreator = new ValidationArgumentCreator(transformerCreator);
            var mockBuilder = new Mock<IBuilder<Subject>>();
            var mockTargetBuilder = MockTargetBuilder(mockBuilderFactory, provider);
            mockBuilderFactory.Setup(f => f.CreateBuilder<Subject>())
                .Returns(mockBuilder.Object);
            
            mockBuilder.Setup(b => b.On()).Returns(mockTargetBuilder.Object);
            
            provider.Creator.Setup(p => p.Load<Subject>(provider.Provider))
                .Returns((provider.Data.EmptyValues, provider.Data.NullValues, provider.Data.Comparer));
            
            arguments.Creator.Setup(c=>c.LoadArgument(It.IsAny<PersistentValidationRuleArgument>()))
                .Returns((PersistentValidationRuleArgument pa) =>
                {
                    var persistent = arguments.Arguments.First(a => a.Name == pa.Name);
                    return argumentCreator.LoadArgument(persistent);
                }
            );         
            return (mockBuilder, mockTargetBuilder);
        }

        (
            Mock<ITransformerBuilder<Subject, TTarget>>,
            Mock<ITargetBuilder<TTarget>>
        ) MockBranchBuilders<Subject, TTarget>(
            Mock<IBuilderFactory> builderFactory,
            Mock<IBuilder<Subject>> mockBuilder,
            (Mock<ITransformerCreator> Creator, Transformer Transformer, Expression<Func<Subject, TTarget>> Expression) transformer,
            (Mock<IProviderCreator> Creator, Provider Provider, (IEnumerable<TTarget> EmptyValues, IEnumerable<TTarget> NullValues, IComparer<TTarget> Comparer) Data) provider,
            (Mock<IValidationArgumentCreator> Creator, IEnumerable<PersistentValidationRuleArgument> Arguments) arguments,
            string path)
        {
            var transformerCreator = new TransformerCreator();
            var argumentCreator = new ValidationArgumentCreator(transformerCreator);
            var mockTransformerBuilder = new Mock<ITransformerBuilder<Subject, TTarget>>();
            var mockTargetBuilder = MockTargetBuilder(builderFactory, provider);
            var mockBuildFlow = new Mock<IBuildFlow>();
            builderFactory.Setup(f => f.CreateTransformerBuilder(mockBuildFlow.Object,
                path, transformer.Expression)).Returns(mockTransformerBuilder.Object);
            
            mockTransformerBuilder.Setup(b=>b.Map(It.IsAny<Expression<Func<TTarget,object>>>(), It.IsAny<Expression<Func<Subject, object>>>()))
                .Returns(mockTransformerBuilder.Object);
            mockTransformerBuilder.Setup(b=>b.And())
                .Returns(mockTargetBuilder.Object);

            mockBuilder.Setup(b => b.On(It.IsAny<Expression<Func<Subject, TTarget>>>()))
                .Returns(mockTargetBuilder.Object);
            mockBuilder.Setup(b => b.On(It.IsAny<string>(), It.IsAny<Expression<Func<Subject,TTarget>>>()))
                .Returns(mockTransformerBuilder.Object);

            transformer.Creator.Setup(c => c.Load<Subject, TTarget>(transformer.Transformer))
                .Returns(()=>
                {
                    return transformer.Expression;
                });
            
            provider.Creator.Setup(p => p.Load<TTarget>(provider.Provider))
                .Returns((provider.Data.EmptyValues, provider.Data.NullValues, provider.Data.Comparer));
            
            arguments.Creator.Setup(a => a.LoadArgument(It.IsAny<PersistentValidationRuleArgument>()))
                .Returns((PersistentValidationRuleArgument pa) =>
                {
                    var persistent = arguments.Arguments.First(a => a.Name == pa.Name);
                    return argumentCreator.LoadArgument(persistent);
                });   
            return (mockTransformerBuilder, mockTargetBuilder);
        }

        private static Mock<ITargetBuilder<TTarget>> MockTargetBuilder<TTarget>(
            Mock<IBuilderFactory> mockBuilderFactory, 
            (Mock<IProviderCreator> Creator, Provider Provider, (IEnumerable<TTarget> EmptyValues, IEnumerable<TTarget> NullValues, IComparer<TTarget> Comparer) Data) provider
        )
        {
            var mockRule = new Mock<IValidationRule<TTarget>>();
            var mockTargetBuilder = new Mock<ITargetBuilder<TTarget>>();
            var mockBuildFlow = new Mock<IBuildFlow>();

            mockBuilderFactory.Setup(f => f.CreateTargetBuilder<TTarget>(mockBuildFlow.Object))
                .Returns(mockTargetBuilder.Object);
            mockBuilderFactory.Setup(f => f.CreateTargetBuilder<TTarget>(mockBuildFlow.Object, It.IsAny<string>(), It.IsAny<Expression>()))
                .Returns(mockTargetBuilder.Object);
            mockTargetBuilder.Setup(b => b.WithComparer(provider.Data.Comparer))
                .Returns(mockTargetBuilder.Object);
            mockTargetBuilder.Setup(b => b.WithNull(It.IsAny<TTarget>()))
                .Returns(mockTargetBuilder.Object);
            mockTargetBuilder.Setup(b => b.WithEmpty(It.IsAny<TTarget>()))
                .Returns(mockTargetBuilder.Object);
            mockTargetBuilder.Setup(b => b.Compliance(It.IsAny<IValidationRule<TTarget>>(), It.IsAny<IEnumerable<RuleArgument>>()))
                .Returns(mockTargetBuilder.Object);

            return mockTargetBuilder;
        }


        [Fact]
        public void LoadRootWithDefaultBranchOnlyFunctionTest()
        {
            ITransformerCreator creator = new TransformerCreator();
            
            //Test data
            IComparer<SampleProfile> comparer = SampleProfileComparer.Default; 
            var sType = typeof(SampleProfile);
            var cType = typeof(SampleProfileComparer);
            var stType = new TransformationType(sType.AssemblyQualifiedName!);
            IEnumerable<SampleProfile> emptyValues = [];
            IEnumerable<SampleProfile> nullValues = [null];
            Node root = new Node(
                new Branch(
                    stType, 
                    string.Empty,
                    new Provider(
                        emptyValues.Select(p=>JsonSerializer.Serialize(p)),
                        nullValues.Select(p=>JsonSerializer.Serialize(p)),
                        new TransformationType(SampleProfileComparer.Default.GetType().AssemblyQualifiedName!)
                    ),
                    [
                        new ValidationRule(
                            ValidationRuleName.NotNull,
                            0,
                            new NotNullValidationRule<SampleProfile>().DefaultErrorMessage,
                            []
                        )
                    ]
                ),
                []
            );
            var validationFunction = new ValidationFunction() { Root = root };

            // Create object under test
            var mockValidationFunctionRepository = new Mock<IValidationFunctionRepository>();
            var (mockBuilderFactory, mockPersistentStateFactory, mockRuleFactory, mockTransformerCreator, mockProviderCreator, mockArgumentCreator) = MockBuilderFactory();
            var (mockContext, mockContextBuilder, mockTree, mockTreeBuilder, mockMessageHandler) = MockValidationTree(mockBuilderFactory);
            var (mockBuilder,mockTargetBuilder) = MockBuilder<SampleProfile>(
                    mockBuilderFactory,(mockProviderCreator, ((Branch)root.DefaultBranch).Provider, (emptyValues, nullValues, comparer)), (mockArgumentCreator, [])
                );
            var mockPersistanceFactory = new Mock<IPersistanceFactory>();
            var profileNotNullRule = new Mock<IValidationRule<SampleProfile>>();
            profileNotNullRule.SetupGet(r=>r.Name).Returns(ValidationRuleName.NotNull);
            mockRuleFactory.Setup(f => f.Create<SampleProfile>(ValidationRuleName.NotNull, 0))
                .Returns((ValidationRuleName n, int id)=> {
                    return profileNotNullRule.Object;
                    });
            var mockNodeLoader = new Mock<INodeLoader>();
            var mockBranchLoader = new Mock<IBranchLoader>();
            mockBuilderFactory.Setup(f => f.GetPersistanceFactory()).Returns(mockPersistanceFactory.Object);
            mockPersistanceFactory.SetupGet(f => f.StateFactory).Returns(mockPersistentStateFactory.Object);
            mockPersistanceFactory.Setup(f => f.CreateNodeLoader(mockBuilderFactory.Object, It.IsAny<IBuilder<It.IsAnyType>>()))
                .Returns(mockNodeLoader.Object);
            mockPersistanceFactory.Setup(f => f.CreateBranchLoader<It.IsAnyType, It.IsAnyType>(mockBuilderFactory.Object, It.IsAny<ITargetBuilder<It.IsAnyType>>()))
                .Returns(mockBranchLoader.Object);
            IValidationFunctionLoader loader = new ValidationFunctionLoader<SampleProfile>(
                mockBuilderFactory.Object,
                mockValidationFunctionRepository.Object
            );

            // Run test
            ValidatorBuild build = loader.Load(validationFunction);

            // Verify
            mockBuilderFactory.Verify(
                f => f.CreateBuilder<SampleProfile>(),
                Times.Once);
            //mockBuilderFactory.Verify(
            //    f=>f.CreateBuild(),
            //    Times.Once);
            //mockProviderCreator.Verify(
            //    c=>c.Load<SampleProfile>(root.DefaultBranch.Provider),
            //    Times.Once);
            //mockBuilder.Verify(b => b.On(), Times.Once);
            //mockTargetBuilder.Verify(
            //    c => c.Apply<SampleProfile>(),
            //    Times.Once);
        }

        [Fact]
        public void LoadRootWithDefaultAndTargetBranchTest()
        {
            ITransformerCreator transformerCreator = new TransformerCreator();
            IProviderCreator providerCreator = new ProviderCreator();
            
            //Test data
            IComparer<SampleProfile> profilerComparer = SampleProfileComparer.Default;
            IComparer<string> nameComparer = Comparer<string>.Default;
            var sType = typeof(SampleProfile);
            var nType = typeof(string);

            var pcType = profilerComparer.GetType();
            var ncType = nameComparer.GetType();
            var ptType = new TransformationType(sType.AssemblyQualifiedName!);
            var ntType = new TransformationType(nType.AssemblyQualifiedName!);
            IEnumerable<SampleProfile> pEmptyValues = [];
            IEnumerable<SampleProfile> pNullValues = [null];
            IEnumerable<string> nEmptyValues = [string.Empty];
            IEnumerable<string> nNullValues = [null];
            var variable = new VariableTransformerExpression(
                ptType,
                "s"
            );
            Node root = new Node(
                new Branch(
                    ptType,
                    string.Empty,
                    providerCreator.CreateProvider(
                        pEmptyValues, pNullValues, profilerComparer
                    ),
                    [
                        new ValidationRule(
                            ValidationRuleName.NotNull,
                            0,
                            new NotNullValidationRule<SampleProfile>().DefaultErrorMessage,
                            []
                        )
                    ]
                ),
                [new BranchWithTransformer(
                    "Name",
                    transformerCreator.CreateTransformer<SampleProfile,string>(p=>p.Name),
                    new Branch(
                        ntType,
                        "Name",
                        providerCreator.CreateProvider(
                            nEmptyValues,
                            nNullValues,
                            nameComparer
                        ),
                        [
                            new ValidationRule(
                                ValidationRuleName.NotEmpty,
                                0,
                                new NotEmptyValidationRule<string>().DefaultErrorMessage,
                                []
                            )
                        ]
                    )
                )]
            );
            var validationFunction = new ValidationFunction() { Root = root };

            // Create object under test
            var mockValidationFunctionRepository = new Mock<IValidationFunctionRepository>();
            var (mockBuilderFactory, mockPersistentStateFactory, mockRuleFactory, mockTransformerCreator, mockProviderCreator, mockArgumentCreator) = MockBuilderFactory();
            var (mockContext, mockContextBuilder, mockTree, mockTreeBuilder, mockMessageHandler) = MockValidationTree(mockBuilderFactory);
            var (mockBuilder, mockPTargetBuilder) = MockBuilder<SampleProfile>(
                mockBuilderFactory, (mockProviderCreator, ((Branch)root.DefaultBranch).Provider, (pEmptyValues, pNullValues, profilerComparer)), (mockArgumentCreator, [])
            );
            var mockPersistanceFactory = new Mock<IPersistanceFactory>();
            var mockNodeLoader = new Mock<INodeLoader>();
            var mockBranchLoader = new Mock<IBranchLoader>();
            mockBuilderFactory.Setup(f => f.GetPersistanceFactory()).Returns(mockPersistanceFactory.Object);
            mockPersistanceFactory.SetupGet(f => f.StateFactory).Returns(mockPersistentStateFactory.Object);
            mockPersistanceFactory.Setup(f => f.CreateNodeLoader(mockBuilderFactory.Object, It.IsAny<IBuilder<It.IsAnyType>>()))
                .Returns(mockNodeLoader.Object);
            mockPersistanceFactory.Setup(f => f.CreateBranchLoader<It.IsAnyType, It.IsAnyType>(mockBuilderFactory.Object, It.IsAny<ITargetBuilder<It.IsAnyType>>()))
                .Returns(mockBranchLoader.Object);
            var profileNotNull = new Mock<IValidationRule<SampleProfile>>();
            profileNotNull.SetupGet(r=>r.Name).Returns(ValidationRuleName.NotNull);
            var nameNotEmpty = new Mock<IValidationRule<string>>();
            nameNotEmpty.SetupGet(r=>r.Name).Returns(ValidationRuleName.NotEqual);

            mockRuleFactory.Setup(f => f.Create<SampleProfile>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(profileNotNull.Object);
            mockRuleFactory.Setup(f => f.Create<string>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(nameNotEmpty.Object);

            var branch = root.Branches.First();
            var (mockNTransformer, mockNTargetBuilder) = MockBranchBuilders<SampleProfile, string>(
                mockBuilderFactory, mockBuilder,
                (
                    mockTransformerCreator,
                    branch.Transformer,
                    p => p.Name
                ),
                (
                    mockProviderCreator,
                    ((Branch)branch.Branch).Provider,
                    (nEmptyValues, nNullValues, nameComparer)
                ),
                (
                    mockArgumentCreator,
                    []
                ),
                "Name"
            );
            IValidationFunctionLoader loader = new ValidationFunctionLoader<SampleProfile>(
                mockBuilderFactory.Object,
                mockValidationFunctionRepository.Object
            );

            // Run test
            ValidatorBuild build = loader.Load(validationFunction);

            // Verify
            mockBuilderFactory.Verify(
                f => f.CreateBuilder<SampleProfile>(),
                Times.Once);
            //mockBuilderFactory.Verify(
            //    f => f.CreateBuild(),
            //    Times.Once);
            //mockProviderCreator.Verify(
            //    c => c.Load<SampleProfile>(root.DefaultBranch.Provider),
            //    Times.Once);
            //mockBuilder.Verify(b => b.On(), Times.Once);
            //mockBuilder.Verify(b=>b.On(p=>p.Name), Times.Once);
            //mockPTargetBuilder.Verify(
            //    c => c.Apply<SampleProfile>(),
            //    Times.Once);
            //mockNTargetBuilder.Verify(
            //    b=>b.Apply<SampleProfile>(),
            //    Times.Once);
        }

        [Fact]
        public void LoadRootWithDefaultAndMultipleTargetBranchesTest()
        {
            ITransformerCreator transformerCreator = new TransformerCreator();
            IProviderCreator providerCreator = new ProviderCreator();

            //Test data
            IComparer<SampleProfile> profilerComparer = SampleProfileComparer.Default;
            IComparer<string> nameComparer = Comparer<string>.Default;
            IComparer<int> ageComparer = Comparer<int>.Default;

            var sType = typeof(SampleProfile);
            var nType = typeof(string);
            var aType = typeof(int);

            var pcType = profilerComparer.GetType();
            var ncType = nameComparer.GetType();
            var acType = ageComparer.GetType();

            var ptType = new TransformationType(sType.AssemblyQualifiedName!);
            var ntType = new TransformationType(nType.AssemblyQualifiedName!);
            var atType = new TransformationType(aType.AssemblyQualifiedName!);

            IEnumerable<SampleProfile> pEmptyValues = [];
            IEnumerable<SampleProfile> pNullValues = [null];
            IEnumerable<string> nEmptyValues = [string.Empty];
            IEnumerable<string> nNullValues = [null];
            IEnumerable<int> aEmptyValues = [];
            IEnumerable<int> aNullValues = [];

            var nExpression = (Expression<Func<SampleProfile, string>>)(p => p.Name);
            var aExpression = (Expression<Func<SampleProfile, int>>)(p => (DateTime.Now.Year - p.DateOfBirth.Year));

            var argumentCreator = new ValidationArgumentCreator(transformerCreator);
            Node root = new Node(
                new Branch(
                    ptType,
                    string.Empty,
                    providerCreator.CreateProvider(
                        pEmptyValues, pNullValues, profilerComparer
                    ),
                    [
                        new ValidationRule(
                            ValidationRuleName.NotNull,
                            0,
                            new NotNullValidationRule<SampleProfile>().DefaultErrorMessage,
                            []
                        )
                    ]
                ),
                [
                    new BranchWithTransformer(
                        "Name",
                        transformerCreator.CreateTransformer(nExpression),
                        new Branch(
                            ntType,
                            "Name",
                            providerCreator.CreateProvider(
                                nEmptyValues,
                                nNullValues,
                                nameComparer
                            ),
                            [
                                new ValidationRule(
                                    ValidationRuleName.NotEmpty,
                                    0,
                                    new NotEmptyValidationRule<string>().DefaultErrorMessage,
                                    []
                                )
                            ]
                        )
                    ),
                    new BranchWithTransformer(
                        "Age",
                        transformerCreator.CreateTransformer(aExpression),
                        new Branch(
                            atType,
                            "Age",
                            providerCreator.CreateProvider(
                                aEmptyValues,
                                aNullValues,
                                ageComparer
                            ),
                            [
                                new ValidationRule(
                                    ValidationRuleName.MinMax,
                                    0,
                                    new NotNullValidationRule<int>().DefaultErrorMessage,
                                    [
                                        argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MinimumValue, 18, typeof(int))),
                                        argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MaximumValue, 65, typeof(int)))
                                    ]
                                )
                            ]
                        )
                    )
                ]
            );
            var validationFunction = new ValidationFunction() { Root = root };

            // Create object under test
            var mockValidationFunctionRepository = new Mock<IValidationFunctionRepository>();
            var (mockBuilderFactory, mockPersistentStateFactory, mockRuleFactory, mockTransformerCreator, mockProviderCreator, mockArgumentCreator) = MockBuilderFactory();
            var (mockContext, mockContextBuilder, mockTree, mockTreeBuilder, mockMessageHandler) = MockValidationTree(mockBuilderFactory);
            var (mockBuilder, mockPTargetBuilder) = MockBuilder<SampleProfile>(
                mockBuilderFactory, (mockProviderCreator, ((Branch)root.DefaultBranch).Provider, (pEmptyValues, pNullValues, profilerComparer)), (mockArgumentCreator, [])
            );
            var mockPersistanceFactory = new Mock<IPersistanceFactory>();
            var mockNodeLoader = new Mock<INodeLoader>();
            var mockBranchLoader = new Mock<IBranchLoader>();
            mockBuilderFactory.Setup(f => f.GetPersistanceFactory()).Returns(mockPersistanceFactory.Object);
            mockPersistanceFactory.SetupGet(f => f.StateFactory).Returns(mockPersistentStateFactory.Object);
            mockPersistanceFactory.Setup(f => f.CreateNodeLoader(mockBuilderFactory.Object, It.IsAny<IBuilder<It.IsAnyType>>()))
                .Returns(mockNodeLoader.Object);
            mockPersistanceFactory.Setup(f=>f.CreateBranchLoader<It.IsAnyType, It.IsAnyType>(mockBuilderFactory.Object, It.IsAny<ITargetBuilder<It.IsAnyType>>()))
                .Returns(mockBranchLoader.Object);
            var profileNotNull = new Mock<IValidationRule<SampleProfile>>();
            profileNotNull.SetupGet(r => r.Name).Returns(ValidationRuleName.NotNull);
            var nameNotEmpty = new Mock<IValidationRule<string>>();
            nameNotEmpty.SetupGet(r => r.Name).Returns(ValidationRuleName.NotEmpty);
            var ageMinMax = new Mock<IValidationRule<int>>();
            ageMinMax.SetupGet(r => r.Name).Returns(ValidationRuleName.MinMax);

            mockRuleFactory.Setup(f => f.Create<SampleProfile>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(profileNotNull.Object);
            mockRuleFactory.Setup(f => f.Create<string>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(nameNotEmpty.Object);
            mockRuleFactory.Setup(f => f.Create<int>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(ageMinMax.Object);

            var nBranch = root.Branches.First();
            var aBranch = root.Branches.Skip(1).First();
            var (mockNTransformer, mockNTargetBuilder) = MockBranchBuilders<SampleProfile, string>(
                mockBuilderFactory, mockBuilder,
                (
                    mockTransformerCreator,
                    nBranch.Transformer,
                    nExpression
                ),
                (
                    mockProviderCreator,
                    ((Branch)nBranch.Branch).Provider,
                    (nEmptyValues, nNullValues, nameComparer)
                ),
                (
                    mockArgumentCreator,
                    []
                ),
                "Name"
            );
            var (mockATransformer, mockATargetBuilder) = MockBranchBuilders<SampleProfile, int>(
                mockBuilderFactory, mockBuilder,
                (
                    mockTransformerCreator,
                    aBranch.Transformer,
                    aExpression
                ),
                (
                    mockProviderCreator,
                    ((Branch)aBranch.Branch).Provider,
                    (aEmptyValues, aNullValues, ageComparer)
                ),
                (
                    mockArgumentCreator,
                    ((Branch)root.Branches.Skip(1).First().Branch).Rules.SelectMany(r=>r.Arguments)
                ),
                "Age"
            ); 
            IValidationFunctionLoader loader = new ValidationFunctionLoader<SampleProfile>(
                mockBuilderFactory.Object,
                mockValidationFunctionRepository.Object
            );

            // Run test
            ValidatorBuild build = loader.Load(validationFunction);

            // Verify
            mockBuilderFactory.Verify(
                f => f.CreateBuilder<SampleProfile>(),
                Times.Once);
            //mockBuilderFactory.Verify(
            //    f => f.CreateBuild(),
            //    Times.Once);
            //mockProviderCreator.Verify(
            //    c => c.Load<SampleProfile>(root.DefaultBranch.Provider),
            //    Times.Once);
            //mockProviderCreator.Verify(
            //    c => c.Load<string>(nBranch.Branch.Provider),
            //    Times.Once
            //);
            //mockProviderCreator.Verify(
            //    c => c.Load<int>(aBranch.Branch.Provider),
            //    Times.Once
            //);
            //mockBuilder.Verify(b => b.On(), Times.Once);
            //mockBuilder.Verify(b => b.On(p => p.Name), Times.Once);
            //mockBuilder.Verify(b => b.On("Age", aExpression));
            //mockPTargetBuilder.Verify(
            //    c => c.Apply<SampleProfile>(),
            //    Times.Once);
            //mockNTargetBuilder.Verify(
            //    b => b.Apply<SampleProfile>(),
            //    Times.Once);
            //mockATargetBuilder.Verify(
            //    b => b.Apply<SampleProfile>(),
            //    Times.Once);
        }
        [Fact]
        public void LoadWithDefaultAndTargetBranchAndSubtreeTest()
        {
            ITransformerCreator transformerCreator = new TransformerCreator();
            IProviderCreator providerCreator = new ProviderCreator();

            //Test data
            IComparer<SampleProfile> profilerComparer = SampleProfileComparer.Default;
            IComparer<string> stringComparer = Comparer<string>.Default;
            IComparer<int> intComparer = Comparer<int>.Default;

            var pType = typeof(SampleProfile);
            var sType = typeof(string);
            var iType = typeof(int);

            var pcType = profilerComparer.GetType();
            var scType = stringComparer.GetType();
            var icType = intComparer.GetType();

            var ptType = new TransformationType(pType.AssemblyQualifiedName!);
            var stType = new TransformationType(sType.AssemblyQualifiedName!);
            var itType = new TransformationType(iType.AssemblyQualifiedName!);

            IEnumerable<SampleProfile> pEmptyValues = [];
            IEnumerable<SampleProfile> pNullValues = [null];
            IEnumerable<string> sEmptyValues = [string.Empty];
            IEnumerable<string> sNullValues = [null];
            IEnumerable<int> iEmptyValues = [];
            IEnumerable<int> iNullValues = [];

            var nExpression = (Expression<Func<SampleProfile, string>>)(p => p.Name);
            var aExpression = (Expression<Func<SampleProfile, int>>)(p => (DateTime.Now.Year - p.DateOfBirth.Year));
            var lExpression = (Expression<Func<string, int>>)(s => s.Length);
            var argumentCreator = new ValidationArgumentCreator(transformerCreator);
            Node root = new Node(
                new Branch(
                    ptType,
                    string.Empty,
                    providerCreator.CreateProvider(
                        pEmptyValues, pNullValues, profilerComparer
                    ),
                    [
                        new ValidationRule(
                            ValidationRuleName.NotNull,
                            0,
                            new NotNullValidationRule<SampleProfile>().DefaultErrorMessage,
                            []
                        )
                    ]
                ),
                [
                    new BranchWithTransformer(
                        "Name",
                        transformerCreator.CreateTransformer(nExpression),
                        new Node(
                            new Branch(
                                stType,
                                "Name",
                                providerCreator.CreateProvider(
                                    sEmptyValues,
                                    sNullValues,
                                    stringComparer
                                ),
                                [
                                    new ValidationRule(
                                        ValidationRuleName.NotNull,
                                        0,
                                        new NotNullValidationRule<string>().DefaultErrorMessage,
                                        []
                                    )
                                ]
                            ),
                            [
                                new BranchWithTransformer(
                                    "Length",
                                    transformerCreator.CreateTransformer(lExpression),
                                    new Branch(
                                        itType,
                                        "Length",
                                        providerCreator.CreateProvider(
                                            iEmptyValues,
                                            iNullValues,
                                            intComparer
                                        ),
                                        [
                                            new ValidationRule(
                                                ValidationRuleName.MinMax,
                                                0,
                                                new NotNullValidationRule<int>().DefaultErrorMessage,
                                                [
                                                    argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MinimumValue, 12, typeof(int))),
                                                    argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MaximumValue, 100, typeof(int)))
                                                ]
                                            )
                                        ]
                                    )
                                )
                            ]
                        )
                    ),
                    new BranchWithTransformer(
                        "Age",
                        transformerCreator.CreateTransformer(aExpression),
                        new Branch(
                            itType,
                            "Age",
                            providerCreator.CreateProvider(
                                iEmptyValues,
                                iNullValues,
                                intComparer
                            ),
                            [
                                new ValidationRule(
                                    ValidationRuleName.MinMax,
                                    0,
                                    new NotNullValidationRule<int>().DefaultErrorMessage,
                                    [
                                        argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MinimumValue, 18, typeof(int))),
                                        argumentCreator.CreateArgument(new ValueRuleArgument(ArgumentName.MaximumValue, 65, typeof(int)))
                                    ]
                                )
                            ]
                        )
                    )
                ]
            );
            var validationFunction = new ValidationFunction() { Root = root };

            // Create object under test
            var mockValidationFunctionRepository = new Mock<IValidationFunctionRepository>();
            var (mockBuilderFactory, mockPersistentStateFactory, mockRuleFactory, mockTransformerCreator, mockProviderCreator, mockArgumentCreator) = MockBuilderFactory();
            var (mockContext, mockContextBuilder, mockTree, mockTreeBuilder, mockMessageHandler) = MockValidationTree(mockBuilderFactory);
            var (mockBuilder, mockPTargetBuilder) = MockBuilder<SampleProfile>(
                mockBuilderFactory, (mockProviderCreator, ((Branch)root.DefaultBranch).Provider, (pEmptyValues, pNullValues, profilerComparer)), (mockArgumentCreator, [])
            );
            var mockPersistanceFactory = new Mock<IPersistanceFactory>();
            var mockNodeLoader = new Mock<INodeLoader>();
            var mockBranchLoader = new Mock<IBranchLoader>();
            mockBuilderFactory.Setup(f => f.GetPersistanceFactory()).Returns(mockPersistanceFactory.Object);
            mockPersistanceFactory.SetupGet(f => f.StateFactory).Returns(mockPersistentStateFactory.Object);
            mockPersistanceFactory.Setup(f => f.CreateNodeLoader(mockBuilderFactory.Object, It.IsAny<IBuilder<It.IsAnyType>>()))
                .Returns(mockNodeLoader.Object);
            mockPersistanceFactory.Setup(f => f.CreateBranchLoader<It.IsAnyType, It.IsAnyType>(mockBuilderFactory.Object, It.IsAny<ITargetBuilder<It.IsAnyType>>()))
                .Returns(mockBranchLoader.Object);
            var profileNotNull = new Mock<IValidationRule<SampleProfile>>();
            profileNotNull.SetupGet(r => r.Name).Returns(ValidationRuleName.NotNull);
            var nameNotNull = new Mock<IValidationRule<string>>();
            nameNotNull.SetupGet(r => r.Name).Returns(ValidationRuleName.NotNull);
            var nameLengthMinMax = new Mock<IValidationRule<int>>();
            nameLengthMinMax.SetupGet(r => r.Name).Returns(ValidationRuleName.MinMax);

            mockRuleFactory.Setup(f => f.Create<SampleProfile>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(profileNotNull.Object);
            mockRuleFactory.Setup(f => f.Create<string>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(nameNotNull.Object);
            mockRuleFactory.Setup(f => f.Create<int>(It.IsAny<ValidationRuleName>(), It.IsAny<int>()))
                .Returns(nameLengthMinMax.Object);
            var nTargetBranch = root.Branches.First();
            var nNode = (Node)nTargetBranch.Branch;
            var lTargetBranch = nNode.Branches.First();
            var aTargetBranch = root.Branches.Skip(1).First();
            var (mockNTransformerBuilder, mockNTargetBuilder) = MockBranchBuilders<SampleProfile, string>(
                mockBuilderFactory, mockBuilder,
                (
                    mockTransformerCreator,
                    nTargetBranch.Transformer,
                    nExpression
                ),
                (
                    mockProviderCreator,
                    ((Node)nTargetBranch.Branch).DefaultBranch.Provider,
                    (sEmptyValues, sNullValues, stringComparer)
                ),
                (
                    mockArgumentCreator,
                    []
                ),
                "Name"
            );
            var (mockNBuilder, mockNDTargetBuilder) = MockBuilder<string>(
                    mockBuilderFactory, (mockProviderCreator, nNode.DefaultBranch.Provider, (sEmptyValues, sNullValues, stringComparer)), (mockArgumentCreator, [])
                );
            mockNTransformerBuilder.Setup(b => b.Branch(It.IsAny<Action<IBuilder<string>>>()))
                .Callback((Action<IBuilder<string>> configure) => configure(mockNBuilder.Object)); 

            var (mockLTransformerBuilder, mockLTargetBuilder) = MockBranchBuilders<string, int>(
                mockBuilderFactory, mockNBuilder,
                (
                    mockTransformerCreator,
                    lTargetBranch.Transformer,
                    lExpression
                ),
                (
                    mockProviderCreator,
                    ((Branch)lTargetBranch.Branch).Provider,
                    (iEmptyValues, iNullValues, intComparer)
                ),
                (
                    mockArgumentCreator,
                    ((Branch)((Node)(root.Branches.First().Branch)).Branches.First().Branch).Rules.SelectMany(r => r.Arguments)
                ),
                "Length"
            );
            var (mockATransformerBuilder, mockATargetBuilder) = MockBranchBuilders<SampleProfile, int>(
                mockBuilderFactory, mockBuilder,
                (
                    mockTransformerCreator,
                    aTargetBranch.Transformer,
                    aExpression
                ),
                (
                    mockProviderCreator,
                    ((Branch)aTargetBranch.Branch).Provider,
                    (iEmptyValues, iNullValues, intComparer)
                ),
                (
                    mockArgumentCreator,
                    ((Branch)root.Branches.Skip(1).First().Branch).Rules.SelectMany(r => r.Arguments)
                ),
                "Age"
            );
            IValidationFunctionLoader loader = new ValidationFunctionLoader<SampleProfile>(
                mockBuilderFactory.Object,
                mockValidationFunctionRepository.Object
            );

            // Run test
            ValidatorBuild build = loader.Load(validationFunction);

            // Verify
            mockBuilderFactory.Verify(
                f => f.CreateBuilder<SampleProfile>(),
                Times.Once);
            //mockBuilderFactory.Verify(
            //    f => f.CreateBuild(),
            //    Times.Exactly(1));

            //mockProviderCreator.Verify(
            //    c => c.Load<SampleProfile>(root.DefaultBranch.Provider),
            //    Times.Once);
            //mockProviderCreator.Verify(
            //    c => c.Load<string>(nTargetBranch.Branch.Provider),
            //    Times.Once
            //);
            //mockProviderCreator.Verify(
            //    c => c.Load<int>(lTargetBranch.Branch.Provider),
            //    Times.Exactly(2));

            //mockTransformerCreator.Verify(
            //    c => c.Load<SampleProfile, string>(nTargetBranch.Transformer),
            //    Times.Once);
            //mockTransformerCreator.Verify(
            //    c => c.Load<string,int>(lTargetBranch.Transformer),
            //    Times.Once);
            //mockTransformerCreator.Verify(
            //    c => c.Load<SampleProfile, int>(aTargetBranch.Transformer),
            //    Times.Once);
            //mockBuilder.Verify(b => b.On(), Times.Once);
            //mockBuilder.Verify(b => b.On("Name", nExpression), Times.Once);
            //mockBuilder.Verify(b => b.On("Age", aExpression));
            
            //mockPTargetBuilder.Verify(
            //    c => c.Apply<SampleProfile>(),
            //    Times.Once);
            
            //mockNTransformerBuilder.Verify(t => t.Branch(It.IsAny<Action<IBuilder<string>>>()),
            //    Times.Once);
            
            //mockNBuilder.Verify(b=>b.On(), Times.Once);
            //mockNBuilder.Verify(b => b.On(lExpression), Times.Once);
            
            //mockNDTargetBuilder.Verify(b => b.Apply<string>(), Times.Once);
            
            //mockLTargetBuilder.Verify(b => b.Compliance(It.IsAny<IValidationRule<int>>(),
            //    It.IsAny<IEnumerable<RuleArgument>>()),
            //    Times.Once);
            //mockLTargetBuilder.Verify(b => b.Apply<string>(), Times.Once);

            //mockATargetBuilder.Verify(
            //    b => b.Apply<SampleProfile>(),
            //    Times.Once);
        }
    }
}
