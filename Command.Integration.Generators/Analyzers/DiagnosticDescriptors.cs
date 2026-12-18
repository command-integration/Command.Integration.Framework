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

using Microsoft.CodeAnalysis;

namespace Command.Integration.Generators.Analyzers
{
    internal class DiagnosticDescriptors
    {
        private const string Category = "Command.Integration.Architecture";

        public static readonly DiagnosticDescriptor DuplicateModuleValidationRule = new(
            id: "CIF001",
            title: "Duplicate module validation rule configuration",
            messageFormat: "Multiple IModuleValidationRule<{0}> implementations found ('{1}' and '{2}'). Only one validation rule configuration class per facade is permitted.",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true,
            description: "Each IModule facade interface may have at most one concrete IModuleValidationRule<TModule> configuration class to guarantee deterministic rule discovery.");

        public static readonly DiagnosticDescriptor ConcreteImplementationOfIState = new(
            id: "CIF002",
            title: "Concrete class cannot implement IState",
            messageFormat: "Class '{0}' implements '{1}' (which derives from IState). IState interfaces are pure targetless protocol contracts synthesized at compile time and must not be implemented by concrete classes.",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true,
            description: "IState interfaces represent pure protocol states handled by Roslyn-generated targetless StaticProxy types and must never be implemented directly by concrete classes.");
    }
}
