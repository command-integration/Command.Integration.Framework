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

using System.Reflection;
using System.Reflection.Emit;

namespace Command.Integration.Core.Extensions
{

    public static class MethodParametersRecord
    {

        private static Dictionary<Type[], Type> _signatures =
            new(new ArrayElementsComparer());

        private static ModuleBuilder? _moduleBuilder;
        public static Type GetParametersRecord(
            this MethodInfo method)
        {
            var methodParameters = method.GetParameters();

            // compute method signature so that we reuse the same assembly
            // for methods of identical signature
            Type[] methodSignature =
                [.. methodParameters.Select(p => p.ParameterType)];

            // see if we already have a type with the same set of parameters
            if (_signatures.ContainsKey(methodSignature))
                return _signatures[methodSignature];

            // using the same assembly to define method-parameters-records
            if (_moduleBuilder == null)
            {
                var assemblyName = new AssemblyName($"MethodParameters_{Guid.NewGuid():N}");
                var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
                _moduleBuilder = assemblyBuilder.DefineDynamicModule("MethodParameter");
            }

            string typeName = string.Join("_",
                [.. methodParameters.Select(p => p.Name!.Capitalize())]);

            // Define the public type
            var typeBuilder = _moduleBuilder.DefineType(typeName, TypeAttributes.Public | TypeAttributes.Class);

            var fieldsList = new List<FieldBuilder>();
            var propertiesList = new List<PropertyBuilder>();

            foreach (var parameter in methodParameters)
            {
                // building  property for each method parameter

                // define field and property
                var propertyName = parameter.Name!.Capitalize();
                var fieldBuilder = typeBuilder.DefineField(
                    $"_{propertyName}", parameter.ParameterType, FieldAttributes.Private);
                var propertyBuilder = typeBuilder.DefineProperty(propertyName,
                        PropertyAttributes.None, parameter.ParameterType, null);

                //  define the get method
                var propertyGetterBuilder = typeBuilder.DefineMethod(
                    $"get_{propertyName}",
                    MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                    parameter.ParameterType,
                    []);

                // descring what to emit
                var propertyGetterIl = propertyGetterBuilder.GetILGenerator();
                propertyGetterIl.Emit(OpCodes.Ldarg_0);
                propertyGetterIl.Emit(OpCodes.Ldfld, fieldBuilder);
                propertyGetterIl.Emit(OpCodes.Ret);
                propertyBuilder.SetGetMethod(propertyGetterBuilder);

                // define the set method
                var isExternalInitType = typeof(System.Runtime.CompilerServices.IsExternalInit);
                var propertySetterBuilder = typeBuilder.DefineMethod(
                    $"get_{propertyName}",
                    MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                    null,
                    [parameter.ParameterType]);
                propertySetterBuilder.SetParameters([parameter.ParameterType]);
                var setterToken = propertySetterBuilder.MetadataToken;

                // describe what to emiit
                var propertySetterIl = propertySetterBuilder.GetILGenerator();
                propertySetterIl.Emit(OpCodes.Ldarg_0);
                propertySetterIl.Emit(OpCodes.Ldarg_1);
                propertySetterIl.Emit(OpCodes.Stfld, fieldBuilder);
                propertySetterIl.Emit(OpCodes.Ret);
                propertyBuilder.SetSetMethod(propertySetterBuilder);
            }

            // define a parameterless constructor
            var ctorBuilder = typeBuilder.DefineConstructor(MethodAttributes.Public,
                CallingConventions.Standard, []);

            var ctorIl = ctorBuilder.GetILGenerator();
            ctorIl.Emit(OpCodes.Ldarg_0);
            ctorIl.Emit(OpCodes.Call, typeof(object).GetConstructor([])!);
            ctorIl.Emit(OpCodes.Ret);

            var type = typeBuilder.CreateType()!;

            // store the new ParametersRecord into the MethodInfo metadata
            _signatures[methodSignature] = type;

            return type;
        }

    }
}
