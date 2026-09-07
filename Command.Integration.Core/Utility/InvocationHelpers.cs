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

using Command.Integration.Core.DTO;
using System.Reflection;
using static ErrorManagement.TypeExtensions;
namespace Command.Integration.Core.Utility
{
    public static class InvocationHelpers
    {
        public static string InvocationSignature<TService>(MethodInfo method, CaptureMode captureMode = CaptureMode.Port)
        {
            var serviceType = typeof(TService);
            var signature = string.Join(",", method.GetParameters().Select(p => p.ParameterType.GetFullName()).ToArray());
            var methodArguments = string.Empty;
            if (method.IsGenericMethod)
            {
                var genericArguments = method.GetGenericArguments()
                    .Select(a => a.GetFullName());
                methodArguments = $"<{string.Join(",", genericArguments)}>";
            }
            var captureModeSuffix = (captureMode == CaptureMode.Port)
                ? string.Empty
                : $"|{captureMode}";
            return $"{serviceType.GetFullName()}{captureModeSuffix}-{method.Name}{methodArguments}({signature})";
        }

        public static string InvocationSignature<TService>(
            MemberInfo member,
            MemberAccessType accessType = MemberAccessType.Get,
            CaptureMode captureMode = CaptureMode.Port)
        {
            var serviceType = typeof(TService);
            var type = member.MemberType switch
            {
                MemberTypes.Property => (member as PropertyInfo)!.PropertyType,
                MemberTypes.Event => (member as EventInfo)!.EventHandlerType,
                MemberTypes.Field => (member as FieldInfo)!.FieldType,
                _ => throw new NotSupportedException($"Only {nameof(PropertyInfo)} and {nameof(FieldInfo)} are supported.")
            };
            var captureModeSuffix = (captureMode == CaptureMode.Port)
                ? string.Empty
                : $"|{captureMode}";
            return $"{serviceType.GetFullName()}{captureModeSuffix}-{accessType}{member.Name}({type.GetFullName()})";
        }

        public static string InvocationSignature<TObjectUnderTest>(params Type[] args)
        {
            var signature = string.Join(",", args.Select(a => a.GetFullName()).ToArray());
            var type = typeof(TObjectUnderTest);
            return $"{type.GetFullName()}({signature})";
        }
    }
}