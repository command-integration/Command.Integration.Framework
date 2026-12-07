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
    private static void EmitMethodsAndHelpers(
        StringBuilder sb, string interfaceFullName, List<IMethodSymbol> allMethods)
    {
        for (int idx = 0; idx < allMethods.Count; idx++)
        {
            var method = allMethods[idx];
            string returnType = method.ReturnType.ToDisplayString();
            string methodName = method.Name;
            bool isVoid = method.ReturnsVoid || returnType == "void" || returnType == "System.Void";

            string typeParamsClause = method.IsGenericMethod
                ? $"<{string.Join(", ", method.TypeParameters.Select(tp => tp.Name))}>"
                : string.Empty;
            string methodConstraints = method.IsGenericMethod
                ? BuildTypeConstraintsClause(method.TypeParameters, indent: "            ")
                : string.Empty;

            string methodSignature = string.Join(", ", method.Parameters.Select(p => $"{FormatParameterModifier(p)}{p.Type.ToDisplayString()} {p.Name}"));
            string invokeArgs = string.Join(", ", method.Parameters.Select(p => $"{FormatArgumentModifier(p)}{p.Name}"));
            var outParams = method.Parameters.Where(p => p.RefKind == RefKind.Out).ToList();

            sb.AppendLine();
            sb.AppendLine($"        public {returnType} {methodName}{typeParamsClause}({methodSignature})");
            if (!string.IsNullOrEmpty(methodConstraints)) sb.AppendLine(methodConstraints);
            sb.AppendLine("        {");

            if (method.Parameters.Any())
            {
                var arrayItems = method.Parameters.Select(p => p.RefKind == RefKind.Out ? "null" : p.Name);
                sb.AppendLine($"            var __arguments = new object?[] {{ {string.Join(", ", arrayItems)} }};");
            }
            else
            {
                sb.AppendLine("            var __arguments = Array.Empty<object?>();");
            }

            if (method.IsGenericMethod)
            {
                string genericTypesArray = $"new Type[] {{ {string.Join(", ", method.TypeParameters.Select(tp => $"typeof({tp.Name})"))} }}";
                string paramTypesArray = method.Parameters.Any()
                    ? $"new Type[] {{ {string.Join(", ", method.Parameters.Select(FormatParameterTypeOf))} }}"
                    : "Type.EmptyTypes";
                string cacheKeyType = method.TypeParameters.Length == 1
                    ? method.TypeParameters.First().Name
                    : $"ValueTuple<{string.Join(", ", method.TypeParameters.Select(tp => tp.Name))}>";

                sb.AppendLine($"            var __callExpr = GenericCallExprCache<{cacheKeyType}>.GetOrCreate(\"{methodName}\", {genericTypesArray}, {paramTypesArray});");
                sb.AppendLine("            var __outcome = _gateway.Intercept(__callExpr, __arguments);");
            }
            else
            {
                sb.AppendLine($"            var __outcome = _gateway.Intercept(__callExpr_{method.Name}_{idx}, __arguments);");
            }

            sb.AppendLine("            if (!__outcome.ShouldProceed)");
            sb.AppendLine("            {");
            foreach (var outParam in outParams) sb.AppendLine($"                {outParam.Name} = default!;");
            if (isVoid)
            {
                sb.AppendLine("                __outcome.OnTargetCompleted?.Invoke(null);");
                sb.AppendLine("                return;");
            }
            else
            {
                sb.AppendLine($"                return __outcome.FallbackValue is null ? default! : ({returnType})__outcome.FallbackValue;");
            }
            sb.AppendLine("            }");
            sb.AppendLine();

            if (isVoid)
            {
                sb.AppendLine($"            _target.{methodName}{typeParamsClause}({invokeArgs});");
                sb.AppendLine("            __outcome.OnTargetCompleted?.Invoke(null);");
            }
            else
            {
                sb.AppendLine($"            var __result = _target.{methodName}{typeParamsClause}({invokeArgs});");
                sb.AppendLine("            __outcome.OnTargetCompleted?.Invoke(__result);");
                sb.AppendLine("            return __result;");
            }
            sb.AppendLine("        }");
        }

        sb.AppendLine();
        sb.AppendLine("        private static MethodCallExpression CreateCallExpression(Type targetInterfaceType, MethodInfo methodInfo)");
        sb.AppendLine("        {");
        sb.AppendLine("            var instanceParam = Expression.Parameter(targetInterfaceType, \"target\");");
        sb.AppendLine("            var parameters = methodInfo.GetParameters();");
        sb.AppendLine("            var argExpressions = new Expression[parameters.Length];");
        sb.AppendLine("            for (int i = 0; i < parameters.Length; i++) argExpressions[i] = Expression.Default(parameters[i].ParameterType);");
        sb.AppendLine("            return Expression.Call(instanceParam, methodInfo, argExpressions);");
        sb.AppendLine("        }");
    }
}