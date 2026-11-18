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
using Command.Integration.Framework.Testing.Shared.PhoneCallBreakdown.PhoneCallClientBridge;

namespace Command.Integration.Framework.Benchmarks.PhoneCallBenchmarks
{
    [Config(typeof(PhoneCallConfig))]
    public class PhoneCallClientBridgeBenchmark
    {
        private PhoneCallClientBridgeScenario? _scenario;

        [GlobalSetup]
        public void Setup()
        {
            _scenario = new();
            _scenario.Initialize();
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _scenario!.Dispose();
        }

        [Benchmark(Description = "Recording The Client Protocol Input Up to a Terminal State")]
        public void ClientBridgeMeasurement()
        {
            try
            {
                _scenario!.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
    }
}
