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


using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Command.Integration.Generators;

[Generator]
public partial class EnvelopeProxyGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<ClassDeclarationSyntax> classDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (s, _) => s is ClassDeclarationSyntax c && c.BaseList is not null,
                transform: static (ctx, _) => (ClassDeclarationSyntax)ctx.Node)
            .Where(static m => m is not null);

        IncrementalValueProvider<(Compilation Compilation, ImmutableArray<ClassDeclarationSyntax> Classes)> compilationAndClasses =
            context.CompilationProvider.Combine(classDeclarations.Collect());

        context.RegisterSourceOutput(compilationAndClasses, static (spc, source) => Execute(source.Compilation, source.Classes, spc));
    }

    private static void Execute(Compilation compilation, ImmutableArray<ClassDeclarationSyntax> localClasses, SourceProductionContext context)
    {
        INamedTypeSymbol? moduleSymbol = compilation.GetTypeByMetadataName("Command.Integration.Core.IModule");
        INamedTypeSymbol? handlerSymbol = compilation.GetTypeByMetadataName("Command.Integration.Core.IOperationHandler");

        if (moduleSymbol is null && handlerSymbol is null) return;

        var discoveredServiceInterfaces = new Dictionary<string, INamedTypeSymbol>();

        foreach (var classSyntax in localClasses)
        {
            SemanticModel semanticModel = compilation.GetSemanticModel(classSyntax.SyntaxTree);
            if (semanticModel.GetDeclaredSymbol(classSyntax) is not INamedTypeSymbol classSymbol) continue;
            if (classSymbol.IsAbstract || classSymbol.TypeKind != TypeKind.Class) continue;

            bool isModuleOrHandler = classSymbol.AllInterfaces.Any(i =>
                (moduleSymbol is not null && SymbolEqualityComparer.Default.Equals(i, moduleSymbol)) ||
                (handlerSymbol is not null && SymbolEqualityComparer.Default.Equals(i, handlerSymbol)));

            if (!isModuleOrHandler) continue;

            foreach (var rawIface in classSymbol.AllInterfaces)
            {
                INamedTypeSymbol iface = rawIface.IsGenericType ? rawIface.OriginalDefinition : rawIface;
                string ifaceNamespace = iface.ContainingNamespace.ToDisplayString();
                string ifaceFullName = iface.ToDisplayString();

                if (ifaceNamespace == "Command.Integration.Core" ||
                    ifaceFullName.StartsWith("System") ||
                    ifaceFullName.StartsWith("Microsoft"))
                {
                    continue;
                }

                if (!discoveredServiceInterfaces.ContainsKey(ifaceFullName))
                {
                    discoveredServiceInterfaces[ifaceFullName] = iface;
                }
            }
        }

        foreach (var kvp in discoveredServiceInterfaces)
        {
            INamedTypeSymbol interfaceSymbol = kvp.Value;
            string generatedCode = GenerateEnvelopeProxyClass(interfaceSymbol);
            string safeFileName = $"{interfaceSymbol.ContainingNamespace.ToDisplayString()}_{interfaceSymbol.Name}_Arity{interfaceSymbol.TypeParameters.Length}"
                .Replace(".", "_");
            context.AddSource($"{safeFileName}_EnvelopeProxy.g.cs", SourceText.From(generatedCode, Encoding.UTF8));
        }
    }
}