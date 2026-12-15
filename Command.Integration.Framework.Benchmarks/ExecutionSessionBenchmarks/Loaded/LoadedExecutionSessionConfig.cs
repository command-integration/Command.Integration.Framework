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

using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Order;

namespace Command.Integration.Framework.Benchmarks.ExecutionSessionBenchmarks.Loaded
{
    public class LoadedExecutionSessionConfig
        : ManualConfig
    {
        public LoadedExecutionSessionConfig()
        {
            AddLogger(ConsoleLogger.Default);
            AddColumnProvider(DefaultColumnProviders.Instance);

            // Force BenchmarkDotNet to merge all classes into a single unified summary report
            Options |= ConfigOptions.JoinSummary;
            HideColumns("Namespace", "Type");

            // Ensure memory diagnostics apply globally
            AddDiagnoser(MemoryDiagnoser.Default);

            // Sort everything cleanly by execution time across all modules
            Orderer = new DefaultOrderer(SummaryOrderPolicy.FastestToSlowest);
        }
    }
}
