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

            context.RegisterSymbolAction(symbolContext =>
            {
                if(symbolContext.Symbol is not INamedTypeSymbol classSymbol ||
                    classSymbol.TypeKind != TypeKind.Class ||
                    classSymbol.IsAbstract)
                {
                    return;
                }

                INamedTypeSymbol? openValidationRuleSymbol = symbolContext.Compilation
                    .GetTypeByMetadataName(ValidationRuleInterfaceMetadataName);

                if (openValidationRuleSymbol is null)
                {
                    return;
                }

                // Find all IModule facades targeted by this class
                var targetFacades = classSymbol.AllInterfaces
                    .Where(iface => iface.IsGenericType &&
                                    SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, openValidationRuleSymbol) &&
                                    iface.TypeArguments.Length == 1 &&
                                    iface.TypeArguments[0] is INamedTypeSymbol)
                    .Select(iface => (INamedTypeSymbol)iface.TypeArguments[0])
                    .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default)
                    .ToList();
                
                if (targetFacades.Count == 0)
                {
                    return;
                }

                // Collect all concrete IModuleValidationRule<T> classes in the current assembly
                var allRuleClasses = new List<(INamedTypeSymbol TargetFacade, INamedTypeSymbol RuleClass)>();
                CollectRuleClasses(symbolContext.Compilation.Assembly.GlobalNamespace, openValidationRuleSymbol, allRuleClasses);

                foreach (INamedTypeSymbol targetFacade in targetFacades)
                {
                    var matchingClasses = allRuleClasses
                        .Where(entry => SymbolEqualityComparer.Default.Equals(entry.TargetFacade, targetFacade))
                        .Select(entry => entry.RuleClass)
                        .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default)
                        .OrderBy(c => c.ToDisplayString())
                        .ToList();

                    if (matchingClasses.Count > 1 &&
                        !SymbolEqualityComparer.Default.Equals(matchingClasses[0], classSymbol))
                    {
                        Location? location = classSymbol.Locations.FirstOrDefault(loc => loc.IsInSource);
                        if (location is not null)
                        {
                            symbolContext.ReportDiagnostic(Diagnostic.Create(
                                DiagnosticDescriptors.DuplicateModuleValidationRule,
                                location,
                                targetFacade.Name,
                                matchingClasses[0].Name,
                                classSymbol.Name));
                        }
                    }
                }
            }, SymbolKind.NamedType);
        }

        private static void CollectRuleClasses(
            INamespaceSymbol ns,
            INamedTypeSymbol openValidationRuleSymbol,
            List<(INamedTypeSymbol TargetFacade, INamedTypeSymbol RuleClass)> results)
        {
            foreach (INamedTypeSymbol type in ns.GetTypeMembers())
            {
                if (type.TypeKind == TypeKind.Class && !type.IsAbstract)
                {
                    foreach (INamedTypeSymbol iface in type.AllInterfaces)
                    {
                        if (iface.IsGenericType &&
                            SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, openValidationRuleSymbol) &&
                            iface.TypeArguments.Length == 1 &&
                            iface.TypeArguments[0] is INamedTypeSymbol targetFacade)
                        {
                            results.Add((targetFacade, type));
                        }
                    }
                }
            }

            foreach (INamespaceSymbol childNs in ns.GetNamespaceMembers())
            {
                CollectRuleClasses(childNs, openValidationRuleSymbol, results);
            }
        }

    }
}
