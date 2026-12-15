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

using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Command.Integration.Generators;

[Generator]
public class StateProxyGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<InterfaceDeclarationSyntax> interfaceDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (s, _) => s is InterfaceDeclarationSyntax,
                transform: static (ctx, _) => (InterfaceDeclarationSyntax)ctx.Node)
            .Where(static m => m is not null);

        IncrementalValueProvider<(Compilation Compilation, ImmutableArray<InterfaceDeclarationSyntax> Interfaces)> compilationAndInterfaces =
            context.CompilationProvider.Combine(interfaceDeclarations.Collect());

        context.RegisterSourceOutput(compilationAndInterfaces, static (spc, source) => Execute(source.Compilation, source.Interfaces, spc));
    }

    private static void Execute(Compilation compilation, ImmutableArray<InterfaceDeclarationSyntax> localInterfaces, SourceProductionContext context)
    {
        INamedTypeSymbol? targetInterfaceSymbol = compilation.GetTypeByMetadataName("Command.Integration.Core.Bridge.IState");
        if (targetInterfaceSymbol is null) return;

        // Track processed types to prevent duplicate emission across shared boundaries
        var processedFullNames = new HashSet<string>();

        // PATH 1: Scan the Local Compilation Assembly (Fixes the Shared Project shift)
        var localAssemblySymbol = compilation.Assembly;
        ProcessAssemblyInterfaces(localAssemblySymbol.GlobalNamespace, targetInterfaceSymbol, context, processedFullNames);

        //// PATH 2: Scan all accessible Referenced Assemblies (Maintains external module discovery)
        //var referencedAssemblies = compilation.SourceModule.ReferencedAssemblySymbols;
        //foreach (IAssemblySymbol assemblySymbol in referencedAssemblies)
        //{
        //    // Skip system boundaries to keep the compilation loop tight
        //    if (assemblySymbol.Name.StartsWith("System") ||
        //        assemblySymbol.Name.StartsWith("Microsoft") ||
        //        assemblySymbol.Name.StartsWith("mscorlib") ||
        //        assemblySymbol.Name.StartsWith("NetStandard"))
        //        continue;

        //    ProcessAssemblyInterfaces(assemblySymbol.GlobalNamespace, targetInterfaceSymbol, context, processedFullNames);
        //}
    }

    private static void ProcessAssemblyInterfaces(
        INamespaceSymbol namespaceSymbol,
        INamedTypeSymbol targetInterfaceSymbol,
        SourceProductionContext context,
        HashSet<string> processedFullNames)
    {
        var allInterfaceSymbols = GetAllInterfacesInAssembly(namespaceSymbol);
        foreach (var interfaceSymbol in allInterfaceSymbols)
        {
            string fullName = interfaceSymbol.ToDisplayString();
            if (processedFullNames.Contains(fullName)) continue;

            if (interfaceSymbol.AllInterfaces.Contains(targetInterfaceSymbol) ||
                SymbolEqualityComparer.Default.Equals(interfaceSymbol, targetInterfaceSymbol))
            {
                processedFullNames.Add(fullName);
                string generatedCode = GenerateProxyClass(interfaceSymbol);
                context.AddSource($"{interfaceSymbol.Name}_ExternalGeneratedProxy.g.cs", SourceText.From(generatedCode, Encoding.UTF8));
            }
        }
    }

    // Recursive helper helper tool to map symbols out of namespaces
    private static IEnumerable<INamedTypeSymbol> GetAllInterfacesInAssembly(INamespaceSymbol namespaceSymbol)
    {
        foreach (var member in namespaceSymbol.GetMembers())
        {
            if (member is INamespaceSymbol nestedNamespace)
            {
                foreach (var type in GetAllInterfacesInAssembly(nestedNamespace))
                    yield return type;
            }
            else if (member is INamedTypeSymbol typeSymbol && typeSymbol.TypeKind == TypeKind.Interface)
            {
                yield return typeSymbol;
            }
        }
    }

    private static string GenerateProxyClass(INamedTypeSymbol interfaceSymbol)
    {
        string namespaceName = interfaceSymbol.ContainingNamespace.ToDisplayString();
        string proxyClassName = $"{interfaceSymbol.Name}StaticProxy";

        var sb = new StringBuilder();
        sb.AppendLine("// <auto-generated />");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Reflection;");
        sb.AppendLine("using Command.Integration.Core.Bridge.ClientBridge;");
        sb.AppendLine();
        sb.AppendLine($"namespace {namespaceName}");
        sb.AppendLine("{");
        sb.AppendLine($"    public sealed class {proxyClassName} : {interfaceSymbol.ToDisplayString()}");
        sb.AppendLine("    {");
        sb.AppendLine("        private readonly IClientBridge _bridge;");
        sb.AppendLine();
        sb.AppendLine($"        public {proxyClassName}(IClientBridge bridge)");
        sb.AppendLine("        {");
        sb.AppendLine("            _bridge = bridge ?? throw new ArgumentNullException(nameof(bridge));");
        sb.AppendLine("        }");

        var allMethods = interfaceSymbol.GetMembers().OfType<IMethodSymbol>()
            .Concat(interfaceSymbol.AllInterfaces.SelectMany(i => i.GetMembers().OfType<IMethodSymbol>()));

        foreach (var method in allMethods)
        {
            if (method.MethodKind != MethodKind.Ordinary) continue;

            string returnType = method.ReturnType.ToDisplayString();
            string methodName = method.Name;
            bool isTrueVoid = method.ReturnsVoid 
                || returnType == "void"
                || returnType == "System.Void";

            string declaringInterfaceType = method.ContainingType.ToDisplayString();

            var paramsList = method.Parameters.Select(p => $"{p.Type.ToDisplayString()} {p.Name}").ToList();
            string methodSignature = string.Join(", ", paramsList);
            string reflectionTypesArray = method.Parameters.Any()
                ? $"new Type[] {{ {string.Join(
                    ", ",
                    method.Parameters.Select(p => $"typeof({p.Type
                    .WithNullableAnnotation(NullableAnnotation.None).ToDisplayString()})"))} }}"
                : "Type.EmptyTypes";
            string argsPayload = method.Parameters.Any()
                ? $"new object?[] {{ {string.Join(", ", method.Parameters.Select(p => p.Name))} }}"
                : "Array.Empty<object?>()";

            sb.AppendLine();
            sb.AppendLine($"        public {returnType} {methodName}({methodSignature})");
            sb.AppendLine("        {");
            sb.AppendLine($"            var currentMethod = typeof({declaringInterfaceType})" +
                $".GetMethod(\"{methodName}\", {reflectionTypesArray});");

            // 🔍 Check if the return type inherits from or is an extension of IState
            bool isNonTerminalToken = method.ReturnType.AllInterfaces.Any(i => i.ToDisplayString().EndsWith("IState")) ||
                                      method.ReturnType.ToDisplayString().EndsWith("IState");

            if (isNonTerminalToken)
            {
                // 1. Non-Terminal Fluent Chain Step
                sb.AppendLine($"            var nextProxy = _bridge.CaptureTransition(currentMethod, {argsPayload});");
                sb.AppendLine($"            return ({returnType})nextProxy!;");
            }
            else if (isTrueVoid)
            {
                // 2. Terminal Endpoint (Void Case): Fires with nothing to return
                sb.AppendLine($"            _bridge.CaptureTerminalTransition(currentMethod, {argsPayload});");
            }
            else
            {
                // 3. Terminal Endpoint (Payload Case): Bubbles up the actual return value from the target module
                sb.AppendLine($"            var result = _bridge.CaptureTerminalTransition(currentMethod, {argsPayload});");
                sb.AppendLine($"            return ({returnType})result!;");
            }
            sb.AppendLine("        }");
        }

        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }
}
