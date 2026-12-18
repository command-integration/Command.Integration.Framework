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
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Command.Integration.Generators.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class TargetlessStatePurityAnalyzer : DiagnosticAnalyzer
    {
        private const string StateInterfaceMetadataName =
            "Command.Integration.Core.Bridge.IState";
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
            ImmutableArray.Create(DiagnosticDescriptors.ConcreteImplementationOfIState);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            context.RegisterCompilationStartAction(compilationContext =>
            {
                INamedTypeSymbol? stateInterfaceSymbol = compilationContext.Compilation
                    .GetTypeByMetadataName(StateInterfaceMetadataName);

                if (stateInterfaceSymbol is null)
                {
                    return;
                }

                compilationContext.RegisterSymbolAction(symbolContext =>
                {
                    if (symbolContext.Symbol is not INamedTypeSymbol classSymbol ||
                        classSymbol.TypeKind != TypeKind.Class ||
                        classSymbol.IsAbstract)
                    {
                        return;
                    }

                    // Exclude Roslyn-generated *StaticProxy classes
                    if (classSymbol.Name.EndsWith("StaticProxy"))
                    {
                        return;
                    }

                    INamedTypeSymbol? violatedStateInterface = classSymbol.AllInterfaces
                        .FirstOrDefault(iface =>
                            !SymbolEqualityComparer.Default.Equals(iface, stateInterfaceSymbol) &&
                            iface.AllInterfaces.Any(parent =>
                                SymbolEqualityComparer.Default.Equals(parent, stateInterfaceSymbol)));

                    if (violatedStateInterface is null &&
                        classSymbol.AllInterfaces.Any(i => SymbolEqualityComparer.Default.Equals(i, stateInterfaceSymbol)))
                    {
                        violatedStateInterface = stateInterfaceSymbol;
                    }

                    if (violatedStateInterface is not null)
                    {
                        Location? location = classSymbol.Locations.FirstOrDefault(loc => loc.IsInSource);
                        if (location is not null)
                        {
                            symbolContext.ReportDiagnostic(Diagnostic.Create(
                                DiagnosticDescriptors.ConcreteImplementationOfIState,
                                location,
                                classSymbol.Name,
                                violatedStateInterface.Name));
                        }
                    }
                }, SymbolKind.NamedType);
            });
        }
    }
}
