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

using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace Command.Integration.Generators;

public partial class EnvelopeProxyGenerator
{
    private static void EmitStaticCachesAndConstructor(
        StringBuilder sb, string interfaceFullName, string proxyClassName, List<IMethodSymbol> allMethods)
    {
        for (int idx = 0; idx < allMethods.Count; idx++)
        {
            var method = allMethods[idx];
            if (method.IsGenericMethod) continue;

            string fieldName = $"__callExpr_{method.Name}_{idx}";
            string declaringType = method.ContainingType.ToDisplayString();
            string reflectionTypesArray = method.Parameters.Any()
                ? $"new Type[] {{ {string.Join(", ", method.Parameters.Select(FormatParameterTypeOf))} }}"
                : "Type.EmptyTypes";

            sb.AppendLine($"        private static readonly MethodCallExpression {fieldName} = CreateCallExpression(");
            sb.AppendLine($"            typeof({interfaceFullName}),");
            sb.AppendLine($"            typeof({declaringType}).GetMethod(\"{method.Name}\", {reflectionTypesArray})!);");
        }

        if (allMethods.Any(m => m.IsGenericMethod))
        {
            sb.AppendLine();
            sb.AppendLine("        private static class GenericCallExprCache<TArgs>");
            sb.AppendLine("        {");
            sb.AppendLine("            public static MethodCallExpression GetOrCreate(string methodName, Type[] genericTypeArgs, Type[] paramTypes)");
            sb.AppendLine("            {");
            sb.AppendLine($"                var instanceParam = Expression.Parameter(typeof({interfaceFullName}), \"target\");");
            sb.AppendLine("                var argExprs = new Expression[paramTypes.Length];");
            sb.AppendLine("                for (int i = 0; i < paramTypes.Length; i++) argExprs[i] = Expression.Default(paramTypes[i]);");
            sb.AppendLine("                return Expression.Call(instanceParam, methodName, genericTypeArgs, argExprs);");
            sb.AppendLine("            }");
            sb.AppendLine("        }");
        }

        sb.AppendLine();
        sb.AppendLine($"        private readonly {interfaceFullName} _target;");
        sb.AppendLine("        private readonly IInterceptionGateway _gateway;");
        sb.AppendLine();
        sb.AppendLine($"        public {proxyClassName}({interfaceFullName} target, IInterceptionGateway gateway)");
        sb.AppendLine("        {");
        sb.AppendLine("            _target = target ?? throw new ArgumentNullException(nameof(target));");
        sb.AppendLine("            _gateway = gateway ?? throw new ArgumentNullException(nameof(gateway));");
        sb.AppendLine("        }");
    }

    private static void EmitEventsAndProperties(
        StringBuilder sb, List<IEventSymbol> allEvents, List<IPropertySymbol> allProperties)
    {
        foreach (var ev in allEvents)
        {
            sb.AppendLine();
            sb.AppendLine($"        public event {ev.Type.ToDisplayString()} {ev.Name}");
            sb.AppendLine("        {");
            sb.AppendLine($"            add => _target.{ev.Name} += value;");
            sb.AppendLine($"            remove => _target.{ev.Name} -= value;");
            sb.AppendLine("        }");
        }

        foreach (var prop in allProperties)
        {
            sb.AppendLine();
            sb.AppendLine($"        public {prop.Type.ToDisplayString()} {prop.Name}");
            sb.AppendLine("        {");
            if (prop.GetMethod is not null) sb.AppendLine($"            get => _target.{prop.Name};");
            if (prop.SetMethod is not null) sb.AppendLine($"            set => _target.{prop.Name} = value;");
            sb.AppendLine("        }");
        }
    }
}