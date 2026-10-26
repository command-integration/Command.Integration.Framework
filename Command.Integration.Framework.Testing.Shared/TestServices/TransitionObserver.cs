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
using System.Linq.Expressions;
using System.Reflection;

namespace Command.Integration.Framework.Testing.Shared.TestServices
{
    public class TransitionObserver(ICommandClock clock)
    {
        public static string FormatTransition(MethodCallExpression methodCall)
        {
            var source = methodCall.Object!.Type;
            var destination = methodCall.Method.ReturnType;
            var trigger = methodCall.Method;
            return FormatTransition(source, trigger, destination);
        }
        public static string FormatTransition(Type source, MethodInfo trigger, Type destination)
        {
            return $"{source.Name}.{trigger.Name}({string.Join(',', trigger.GetParameters().Select(p=>p.Name))}) => {destination.Name}";
        }
        private List<string> _transitionLog = [];
        public void Log(MethodCallExpression transition)
        {
            _transitionLog.Add(FormatTransition(
                transition.Object!.Type,
                transition.Method,
                transition.Method.ReturnType));
        }

        public void OnSetVolume(int volume)
        {
            _transitionLog.Add($"Volume: {volume}");
        }

        public void OnMute()
        {
            _transitionLog.Add($"Speaker: Muted");
        }

        public void OnUnmute()
        {
            _transitionLog.Add($"Speaker: Unmuted");
        }

        public void OnDialed(string callee)
        {
            _transitionLog.Add($"Callee: {callee}");
        }

        public void StartCallTimer()
        {
            _transitionLog.Add($"Call Started: {clock.GetTime()}");
        }

        public void StopCallTimer()
        {
            _transitionLog.Add($"Call Ended: {clock.GetTime()}");
        }
        public List<string> TransitionLog => _transitionLog;

        public void Build()
        {
        }
    }
}
