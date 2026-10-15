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

using MValidation.Builder.DTO;
using MValidation.Builder;
using MValidation.Context.Implementation;
using Input = MValidation.Benchmarks.BenchmarkInput;
using DocumentContributor = MValidation.Benchmarks.Contributor;
using Status = MValidation.Benchmarks.DocumentStatus;
using MValidation.Benchmarks;
using MValidation.Builder.Implementation;
using MValidation.Tree.Implementation;
using MValidation.Tree;
using MValidation.Context;
using MValidation.Logging.Implementation;
using BenchmarkDotNet.Attributes;
using Serilog;
using MValidation.Caching.Memory;
using MValidation.Persistence.Implementation;
using MValidation.Persistence;
namespace MvalidationTest.BenchmarkTests
{
    public class ValidationBenchmarkTest
    {
        readonly object synchronizationLock = new object();
        IBuilderFactory BuilderFactory { get; set; }
        IContextFactory ContextFactory { get; set; }
        ValidatorBuild BuildForValidateAsync { get; set; }
        ValidatorBuild BuildForValidate { get; set; }
        ValidatorBuild BuildForValidateOnSubtreeAsync { get; set; }
        ValidatorBuild BuildForValidateOnTargetAsync { get; set; }
        Input Input { get; set; }

        private void CreateFactories()
        {
            var contextStateFactory = new ContextStateFactory();
            ContextFactory = new ContextFactory(contextStateFactory);
            var targetFactory = new ValidationTargetFactory(ContextFactory);
            var treeFactory = new ValidationTreeFactory(targetFactory);
            var ruleFactory = new ValidationRuleFactory(ContextFactory, treeFactory);
            IPersistentStateFactory persistentStateFactory = new PersistentStateFactory(ContextFactory);
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, new MemoryCacheFactory());
            BuilderFactory = new BuilderFactory(ContextFactory, treeFactory, ruleFactory,persistanceFactory);
        }

        private ValidatorBuild CreateBuilder()
        {
            lock (synchronizationLock)
            {
                Log.Debug("Creating a new build");
                var validator = new CompleteValidator(BuilderFactory);
                return validator.Build();
            }
        }

        public void Setup()
        {
            var loggerSetup = LoggerSetup
                .Create(@"D:\TestData\log\mvalidation.txt");
            Input = new Input()
            {
                Content = "Some content too short to be valid",
                Contributors =
            [
                new DocumentContributor(){ Name = "Contributor1", Contributions = 15, ApprovalRate = 0.75},
                new DocumentContributor(){ Name = "Contributor2", Contributions = 2, ApprovalRate = 0.5}
            ],
                Description = "Description Description Description Description Description Description Description Description Description Description",
                Name = "About Validation Performance Benchmark",
                RevisionDate = DateTime.Now.AddHours(1),
                Status = Status.Submitted,
                Summary = "A summary for test"
            };
            CreateFactories();
            BuildForValidate = CreateBuilder();
        }

        public void SetupValidateAsync()
        {
            BuildForValidateAsync = CreateBuilder();
        }
        public void SetupValidateOnSubtreeAsync()
        {
            BuildForValidateOnSubtreeAsync = CreateBuilder();
        }


        public void SetupValidateOnTargetAsync()
        {
            BuildForValidateOnTargetAsync = CreateBuilder();
        }

        [Fact]
        public void Validate()
        {
            Setup();
            var build = BuildForValidate; 
            var visitor = new ValidationVisitor(build.Context, build.ErrorMessageHandler,Log.Logger);
            build.Context.SetPath(string.Empty);
            visitor.Validate(build.ValidationTree.Root, Input);
        }

        [Fact]
        public async Task ValidateAsync()
        {
            Setup();
            using (CancellationTokenSource source = new CancellationTokenSource())
            {
                var testTasks = Enumerable.Range(0, 2).Select(_ =>
                {
                    return Task.Run(async () =>
                    {
                        SetupValidateAsync();
                        var build = BuildForValidateAsync;
                        var visitor = new ValidationVisitor(build.Context, build.ErrorMessageHandler, Log.Logger);
                        build.Context.SetPath(string.Empty);
                        await visitor.ValidateAsync(build.ValidationTree.Root, Input, source.Token);
                    });
                }).ToArray();
                await Task.WhenAll(testTasks);
            }
        }

        [Fact]
        public async Task ValidateOnSubtreeAsync()
        {
            Setup();
            using (CancellationTokenSource source = new CancellationTokenSource())
            {
                var testTasks = Enumerable.Range(0, 2).Select(_ =>
                {
                    return Task.Run(async () =>
                    {
                        SetupValidateOnSubtreeAsync();
                        var build = BuildForValidateOnSubtreeAsync;
                        var visitor = new SubtreeValidationVisitor(ContextFactory, build.Context, build.ErrorMessageHandler, Log.Logger);
                        build.Context.SetPath(string.Empty);
                        await visitor.ValidateAsync(build.ValidationTree.Root, Input, source.Token);
                    });
                }); 
                await Task.WhenAll(testTasks);
            }
        }

        [Fact]
        public async void ValidateOnTargetAsync()
        {
            Setup();
            using (CancellationTokenSource source = new CancellationTokenSource())
            {
                for (int i = 0; i < 2; i++)
                {
                    SetupValidateOnTargetAsync();
                    var build = BuildForValidateOnTargetAsync;
                    var visitor = new EdgeValidationVisitor(ContextFactory, build.Context, build.ErrorMessageHandler, Log.Logger);
                    build.Context.SetPath(string.Empty);
                    await visitor.ValidateAsync(build.ValidationTree.Root, Input, source.Token);
                }
            }
        }
    }
}
