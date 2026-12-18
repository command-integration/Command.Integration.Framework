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

using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Command.Integration.Generators.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class DuplicateModuleValidationRuleAnalyzer : DiagnosticAnalyzer
    {
        private const string ValidationRuleInterfaceMetadataName =
               "Command.Integration.Environment.Configuration.IModuleValidationRule`1";
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
            ImmutableArray.Create(DiagnosticDescriptors.DuplicateModuleValidationRule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            context.RegisterCompilationStartAction(compilationContext =>
            {
                INamedTypeSymbol? openValidationRuleSymbol = compilationContext.Compilation
                    .GetTypeByMetadataName(ValidationRuleInterfaceMetadataName);

                if (openValidationRuleSymbol is null)
                {
                    return;
                }

                var discoveredRules = new ConcurrentBag<(INamedTypeSymbol TargetFacade, INamedTypeSymbol RuleClass)>();

                compilationContext.RegisterSymbolAction(symbolContext =>
                {
                    if (symbolContext.Symbol is not INamedTypeSymbol classSymbol ||
                        classSymbol.TypeKind != TypeKind.Class ||
                        classSymbol.IsAbstract)
                    {
                        return;
                    }

                    foreach (INamedTypeSymbol iface in classSymbol.AllInterfaces)
                    {
                        if (iface.IsGenericType &&
                            SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, openValidationRuleSymbol) &&
                            iface.TypeArguments.Length == 1 &&
                            iface.TypeArguments[0] is INamedTypeSymbol targetFacade)
                        {
                            discoveredRules.Add((targetFacade, classSymbol));
                        }
                    }
                }, SymbolKind.NamedType);

                compilationContext.RegisterCompilationEndAction(endContext =>
                {
                    var groupedByFacade = discoveredRules
                        .GroupBy(entry => entry.TargetFacade, SymbolEqualityComparer.Default);

                    foreach (var group in groupedByFacade)
                    {
                        var implementations = group
                            .Select(g => g.RuleClass)
                            .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default)
                            .OrderBy(c => c.ToDisplayString())
                            .ToList();

                        if (implementations.Count <= 1)
                        {
                            continue;
                        }

                        INamedTypeSymbol primary = implementations[0];
                        string facadeName = group.Key!.Name;

                        foreach (INamedTypeSymbol duplicate in implementations.Skip(1))
                        {
                            Location? location = duplicate.Locations.FirstOrDefault(loc => loc.IsInSource);
                            if (location is not null)
                            {
                                endContext.ReportDiagnostic(Diagnostic.Create(
                                    DiagnosticDescriptors.DuplicateModuleValidationRule,
                                    location,
                                    facadeName,
                                    primary.Name,
                                    duplicate.Name));
                            }
                        }
                    }
                });
            });
        }
    }
}
