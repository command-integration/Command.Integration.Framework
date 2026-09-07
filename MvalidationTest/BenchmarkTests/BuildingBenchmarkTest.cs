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

using MValidation.Builder;
using MValidation.Builder.Implementation;
using MValidation.Context.Implementation;
using MValidation.Tree.Implementation;
using MValidation.Benchmarks;
using MValidation.Utility;
using MValidation.Configuration.DTO;
using MValidation.Caching.Memory;
using MValidation.Persistence.Implementation;
using MValidation.Persistence;

namespace MvalidationTest.BenchmarkTests
{
    public class BuildingBenchmarkTest : LoggingTest
    {
        private IBuilderFactory BuilderFactory { get; set; }
        private IBuilder<BenchmarkInput>[] Builders { get; set; } = [];
        private void CreateBuilderFactory()
        {
            var contextStateFactory = new ContextStateFactory();
            var contextFactory = new ContextFactory(contextStateFactory);
            var validationTargetFactory = new ValidationTargetFactory(contextFactory);
            var validationTreeFactory = new ValidationTreeFactory(validationTargetFactory);
            var ruleFactory = new ValidationRuleFactory(contextFactory, validationTreeFactory);
            IPersistentStateFactory persistentStateFactory = new PersistentStateFactory(contextFactory);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            BuilderFactory = new BuilderFactory(contextFactory, validationTreeFactory,ruleFactory, persistanceFactory);
        }

        private void CreateBuilders(int count)
        {
            Builders = Enumerable
                .Range(0, count)
                .Select(_ => new CompleteValidator(BuilderFactory)).ToArray();
        }
        
        public void GlobalSetup()
        {
            CreateBuilderFactory();
            CreateBuilders(10);
        }
        
        [Fact]
        public void BuildValidatorWithDirectlyCompiledExpressions()
        {
            GlobalSetup();
            LambdaExpressionCompilationHelper.CompilationMode = LambdaExpressionCompilationMode.Direct;
            for (int i = 0; i < Builders.Length; i++)
            {
                Builders[i].Build();
            }
        }

        [Fact]
        public void BuildValidatorWithCachedExpressions()
        {
            GlobalSetup();
            LambdaExpressionCompilationHelper.CompilationMode = LambdaExpressionCompilationMode.Direct;
            for (int i = 0; i < Builders.Length; i++)
            {
                Builders[i].Build();
            }
        }

        [Fact]
        public async Task AsyncBuildValidatorWithDirectlyCompiledExpressions()
        {
            GlobalSetup();
            LambdaExpressionCompilationHelper.CompilationMode = LambdaExpressionCompilationMode.Direct;
            using (var source = new CancellationTokenSource())
            {
                var buildTasks = Builders
                    .Select(b=> b.BuildAsync(source.Token))
                    .ToArray();
                await Task.WhenAll(buildTasks);
            }
        }

        [Fact]
        public async Task AsyncBuildValidatorWithCachedExpressions()
        {
            GlobalSetup();
            LambdaExpressionCompilationHelper.CompilationMode = LambdaExpressionCompilationMode.Cached;
            using (var source = new CancellationTokenSource())
            {
                var buildTasks = Builders
                    .Select(b => b.BuildAsync(source.Token))
                    .ToArray();
                await Task.WhenAll(buildTasks);
            }
        }
    }
}
