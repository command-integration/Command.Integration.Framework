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

using System.Diagnostics;

namespace Command.Integration.Core
{
    public static class DebugSettings
    {
        public static bool ExecuteIf = false;

        public static void Show(Func<string> title, Func<string> conteent)
        {
            var t = title();
            var space = string.Empty;
            if(t.Length < 87) {
                space = new string('-', (87 - t.Length) / 2);
            }
            Console.WriteLine($"{space} {t} {space}");
            Console.WriteLine(conteent());
        }
        public static void Show(Func<string> content)
        {
            var stackTrace = new StackTrace();
            var caller = stackTrace.GetFrame(1);
            var callingMethod = caller!.GetMethod();
            Show(() => $"{callingMethod.DeclaringType?.Name.ToUpper()??"Dynamic"}: {callingMethod!.Name}(" +
            $"{string.Join(',', callingMethod.GetParameters().Select(p => $"{p.Name}"))})",
                content
            );
        }
    }
}
