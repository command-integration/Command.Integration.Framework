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

using BenchmarkDotNet.Attributes;
using Command.Integration.Framework.Testing.Shared.PhoneCallMediation;
using Command.Integration.Framework.Testing.Shared.TestFixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Framework.Benchmarks
{
    [MemoryDiagnoser]
    public class PhoneCallPerformanceBenchmarks
    {
        private SharedWorkflowFixture _benchmarkFixture;
        private ServiceProvider _benchmarkProvider;
        private PhoneCallMediationScenario _scenario;

        [GlobalSetup]
        public void Setup()
        {
            _benchmarkFixture = new SharedWorkflowFixture();
            _benchmarkProvider = _benchmarkFixture.Services.BuildServiceProvider();
            _scenario = new PhoneCallMediationScenario();
            _scenario.Initialize(_benchmarkProvider);
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _benchmarkProvider.Dispose();
            _benchmarkFixture.Dispose();
        }

        [Benchmark]
        public void MeasurePhoneCallMediation()
        {
            _scenario.Execute();
        }
    }
}
