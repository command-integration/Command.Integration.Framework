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

using Command.Integration.Core;
using Command.Integration.Framework.Testing.Shared.ExecutionSessionBenchmarks;

namespace Command.Integration.Framework.Test.ExecutionSessionBenchmarks
{
    public class LoadedExecutionSessionBenchmarkTest
        :IDisposable
    {
        private List<Action> _disposables = [];
        [Fact]
        public void EmptySessionTest()
        {
            var scenario = new EmptyExecutionSessionBenchmarkScenario();

            scenario.Initialize();

            scenario.Execute();

            _disposables.Add(()=>scenario.Dispose());
        }

        [Fact]
        public void TerminalSessionTest()
        {
            DebugSettings.ExecuteIf = true;

            var scenario = new TerminalExecutionSessionScenario();

            scenario.Initialize();

            scenario.Execute();

            _disposables.Add(() => scenario.Dispose());
        }


        [Fact]
        public void OneNonTerminalSessionTest()
        {
            var scenario = new OneNonTerminalExecutionSessionScenario();

            scenario.Initialize();

            scenario.Execute();

            _disposables.Add(() => scenario.Dispose());
        }

        [Fact]
        public void SevenNonTerminalSessionTest()
        {
            DebugSettings.ExecuteIf = true;

            var scenario = new MultipleNonTerminalExecutiveSessionScenario();

            scenario.Initialize();

            scenario.Execute();

            _disposables.Add(() => scenario.Dispose());
        }

        public void Dispose()
        {
            if (_disposables.Any())
            {
                foreach(var disposable in _disposables)
                {
                    disposable();
                }
                _disposables.Clear();
            }
        }
    }
}
