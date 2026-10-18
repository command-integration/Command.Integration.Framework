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

using Command.Integration.Core.DTO;
using Command.Integration.Core.Extensions;
using Command.Integration.Core.NameService;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;

namespace Command.Integration.Core.Data.Implementation
{
    internal class MethodDataTypeGenerator()
        : IMethodDataTypeGenerator//, ICommandDataCreator, IMappableFinder
    {
        public MethodToDataFactoryMapping GenerateMap(IDataStoreContext context, MethodInfo method)
        {
            MethodToDataFactoryMapping? typeFactoryMap = null;
            IDataTypeFactoryFinder finder = context.GetDataTypeFactoryFinder();
            //ErrorManagementExtension.Create()
            //    .When(() => finder.FindDataTypeFactory(
            //        context, method, out typeFactoryMap))
            //    .Notify(ERRORS.REGISTERED_RESOURCE,
            //        "Method mapping to data type", method.Name)
            //    .Throw<InvalidOperationException>();

            // get dataType generated
            var dataType = GenerateType(context, method);

            // we know this type is generated for this method
            // and its permutation map is identity,
            // using lambda expression builder to avoid calling activator
            typeFactoryMap = BuildIdentityMap(method, dataType);

            // caching the map
            context.Store(dataType.Name, typeFactoryMap);

            return typeFactoryMap;
        }

        private Type GenerateType(IDataStoreContext context, MethodInfo method)
        {
            Type? dataType = null;
            INameService nameService = context.GetNameService();
            var dataTypeName = nameService.CreateArgumentPermutationClassName(method);

            // make sure that this doesn't attempt to generate a duplicate
            // data type, nor does it generate a redundant type because, the
            // method has already been mapped to another type
            //ErrorManagementExtension.Create()
            //    .When(() => context.GetDataType(method, out dataType))
            //    .Notify(ERRORS.REGISTERED_RESOURCE,
            //        "Method call capturing data", dataTypeName)
            //    .Throw<InvalidOperationException>();

            // generate a new record with dataTypeName, moduleBuilder
            // context creates one if it doesn't exist
            ModuleBuilder moduleBuilder = context.GetModuleBuilder();

            dataType = EmitMethodParametersRecord(
                method, moduleBuilder, dataTypeName);

            //keep track of types generated
            context.Store(dataType);

            return dataType;
        }

        private static Type EmitMethodParametersRecord(
            MethodInfo method, ModuleBuilder moduleBuilder,
            string typeName)
        {
            var methodParameters = method.GetParameters();

            // Define the public type
            var typeBuilder = moduleBuilder.DefineType(typeName, TypeAttributes.Public | TypeAttributes.Class);

            var fieldsList = new List<FieldBuilder>();
            var propertiesList = new List<PropertyBuilder>();

            foreach (var parameter in methodParameters)
            {
                // building  property for each method parameter

                // define field and property
                var propertyName = parameter.Name!.ToPascalCase();
                var fieldBuilder = typeBuilder.DefineField(
                    $"_{propertyName}", parameter.ParameterType, FieldAttributes.Private);
                var propertyBuilder = typeBuilder.DefineProperty(propertyName,
                        PropertyAttributes.None, parameter.ParameterType, null);
                fieldsList.Add(fieldBuilder);
                propertiesList.Add(propertyBuilder);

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

            // identify the parameter types 
            Type[] ctorArgs = [.. methodParameters.Select(p => p.ParameterType)];

            // define a constructor with method parameters
            var ctorBuilder = typeBuilder.DefineConstructor(MethodAttributes.Public,
                CallingConventions.Standard, ctorArgs);

            for(int i = 0; i < propertiesList.Count; i++)
            {
                ctorBuilder.DefineParameter(i + 1, ParameterAttributes.None, propertiesList[i].Name);
            }

            // generate the constructor body
            var ctorIl = ctorBuilder.GetILGenerator();

            // call to the base class, which in this case is  object
            ctorIl.Emit(OpCodes.Ldarg_0);
            ctorIl.Emit(OpCodes.Call, typeof(object).GetConstructor([])!);

            // assign arguments to fields
            for(int i=0; i<fieldsList.Count; i++)
            {
                int argumentIndex = i + 1;

                // emit this
                ctorIl.Emit(OpCodes.Ldarg_0);

                // push argument
                if(i <= 255)
                {
                    ctorIl.Emit(OpCodes.Ldarg_S, (byte)argumentIndex);
                }
                else
                {
                    ctorIl.Emit(OpCodes.Ldarg, (short)argumentIndex);
                }

                // store to field
                ctorIl.Emit(OpCodes.Stfld, fieldsList[i]);
            }

            ctorIl.Emit(OpCodes.Ret);

            return typeBuilder.CreateType()!;
        }

        private static MethodToDataFactoryMapping BuildIdentityMap(
            MethodInfo method, Type dataType)
        {
            ParameterExpression argumentsParam = Expression.Parameter(typeof(object?[]), "args");
            ParameterExpression dataParameter = Expression.Parameter(typeof(object), "data");

            // convert to dataType
            var typedDataParemeter = Expression.Convert(dataParameter, dataType);

            // we know dataType has exactly one constructor its parameters
            // are identical to method parametrs and thus expected input parameter
            var methodParameters = method.GetParameters();
            var ctor = dataType.GetConstructor([..
                methodParameters.Select(p => p.ParameterType)])!;
            var ctorParams = ctor.GetParameters();
            
            // building expression for ctor arguments
            var ctorArgs = new Expression[ctorParams.Length];

            var presentationArrayInitializers = new Expression[ctorParams.Length];
            
            //iterate through input array
            for(int i = 0; ctorArgs.Length > i; i++)
            {
                BinaryExpression arrayAccess = Expression.ArrayIndex(argumentsParam, Expression.Constant(i));

                //convert to constructor's parameter type
                var ctorArg = Expression.Convert(arrayAccess, ctorParams[i].ParameterType);

                //property names are pascal case of the respected method parameter

                MemberExpression propertyAccess = Expression.Property(typedDataParemeter, ctorParams[i].Name!.ToPascalCase());

                //box property to fit in array initializer
                var boxedPropertyAccess = Expression.Convert(propertyAccess, typeof(object));

                ctorArgs[i] = ctorArg;
                presentationArrayInitializers[i] = boxedPropertyAccess;
            }

            // create a new instance creation expression
            var newDataTypeInstance = Expression.New(ctor,ctorArgs);

            // create a new array for presentation outpur
            var newPresentationArray = Expression.NewArrayInit(typeof(object), presentationArrayInitializers);

            // box to yield an object result
            var body = Expression.Convert(newDataTypeInstance, typeof(object));

            // lambda expression
            var factoryLambda = Expression.Lambda<Func<object?[], object>>(body, argumentsParam);

            // compiled function
            var factory = factoryLambda.Compile();

            var presenterLambda = Expression.Lambda<Func<object, object?[]>>(newPresentationArray, dataParameter);
            var presentation = presenterLambda.Compile();

            return new MethodToDataFactoryMapping(
                factory, 
                presentation,
                [.. methodParameters.Select(p => p.Name!)],
                dataType);
        }
    }
}
