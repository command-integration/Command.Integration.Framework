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


using System.Reflection;

namespace Command.Integration.Framework.Test.ErrorManagement
{
    internal class ValidationTestTarget : IValidationTestTarget
    {
        private readonly Dictionary<MethodInfo, int> _callRecord;
        public ValidationTestTarget()
        {
            _callRecord = [];
            MethodInfo method = typeof(IValidationTestTarget)
                .GetMethod(nameof(IValidationTestTarget.NoArgument))!;
            _callRecord.Add(method, 0);
            method = typeof(IValidationTestTarget)
                .GetMethod(nameof(IValidationTestTarget.ActionWithArguments))!;
            _callRecord.Add(method, 0);
            method = typeof(IValidationTestTarget)
                .GetMethod(nameof(IValidationTestTarget.FuncWithArguments))!;
            _callRecord.Add(method, 0);
        }
        public void ActionWithArguments(int first, DateTime second, string third)
        {
            var method = _callRecord.Keys.First(k=>k.Name==nameof(ActionWithArguments));
            _callRecord[method]++;
        }

        public DateTime FuncWithArguments(int year, int month, int day)
        {
            var method = _callRecord.Keys.First(k => k.Name == nameof(FuncWithArguments));
            _callRecord[method]++;
            return new DateTime(year, month, day);
        }

        public void NoArgument()
        {
            var method = _callRecord.Keys.First(k => k.Name == nameof(NoArgument));
            _callRecord[method]++;
        }

        public int InvocationCount(MethodInfo method)
        {
            return _callRecord[method];
        }
    }
}
