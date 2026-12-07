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

namespace Command.Integration.Generators;

public partial class EnvelopeProxyGenerator
{
    private static string BuildTypeConstraintsClause(ImmutableArray<ITypeParameterSymbol> typeParameters, string indent)
    {
        var clauses = new List<string>();
        foreach (var tp in typeParameters)
        {
            var constraints = new List<string>();
            if (tp.HasReferenceTypeConstraint)
                constraints.Add(tp.ReferenceTypeConstraintNullableAnnotation == NullableAnnotation.Annotated ? "class?" : "class");
            if (tp.HasUnmanagedTypeConstraint)
                constraints.Add("unmanaged");
            else if (tp.HasValueTypeConstraint)
                constraints.Add("struct");
            if (tp.HasNotNullConstraint)
                constraints.Add("notnull");
            foreach (var constraintType in tp.ConstraintTypes)
                constraints.Add(constraintType.ToDisplayString());
            if (tp.HasConstructorConstraint)
                constraints.Add("new()");

            if (constraints.Count > 0)
                clauses.Add($"{indent}where {tp.Name} : {string.Join(", ", constraints)}");
        }

        return string.Join("\r\n", clauses);
    }

    private static string FormatParameterTypeOf(IParameterSymbol p)
    {
        var nonNullType = p.Type.WithNullableAnnotation(NullableAnnotation.None);
        string baseTypeOf = $"typeof({nonNullType.ToDisplayString()})";
        return p.RefKind is RefKind.Ref or RefKind.Out or RefKind.In
            ? $"{baseTypeOf}.MakeByRefType()"
            : baseTypeOf;
    }

    private static string FormatParameterModifier(IParameterSymbol p) => p.RefKind switch
    {
        RefKind.Ref => "ref ",
        RefKind.Out => "out ",
        RefKind.In => "in ",
        _ => string.Empty
    };

    private static string FormatArgumentModifier(IParameterSymbol p) => p.RefKind switch
    {
        RefKind.Ref => "ref ",
        RefKind.Out => "out ",
        RefKind.In => "in ",
        _ => string.Empty
    };
}