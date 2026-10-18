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

using Command.Integration.Core.Context;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Reflection.Emit;

namespace Command.Integration.Core.Data.Implementation
{
    internal class DataStoreContext(
        IServiceProvider serviceProvider,
         IContext context,
         IEnvironmentContext environment) 
        : IDataStoreContext
    {
        private const string INTERCEPTION_RECORDS = "InterceptionArgumentsRecords";
        private const string METHOD_PARAMETER_RECORD = "MethodParameterRecord";
        private const string MODULE_BUILDER = "Module Builder";

        public IDataChannel GetDataChannel(Type type)
        {
            Type channelType = typeof(IDataChannel<>)
                .MakeGenericType(type);
            return (IDataChannel)environment.GetModule(channelType);
        }

        public bool GetDataType(MethodInfo method, out Type? dataType)
        {
            INameService nameService = GetNameService();
            var dataTypeName = nameService.CreateArgumentPermutationClassName(method);
            (_, dataType) = context.Read<string, KeyValuePair<string, Type>>(
                dataTypeName);
            return dataType != null;
        }

        public IMethodDataTypeGenerator GetDataTypeGenerator()
        {
            return serviceProvider.GetRequiredService<IMethodDataTypeGenerator>();
        }

        public IDataTypeFactoryFinder GetDataTypeFactoryFinder()
        {
            return serviceProvider.GetRequiredService<IDataTypeFactoryFinder>();
        }

        public bool HasMap(MethodInfo method, 
            out MethodToDataFactoryMapping? dataFactoryMapping)
        {
            var nameService = serviceProvider.GetRequiredService<INameService>();
            var dataTypeName = nameService.CreateArgumentPermutationClassName(method);
            var settings = context.GetStoredSettings<Type>();
            dataFactoryMapping = settings
                .GetSetting<string, MethodToDataFactoryMapping>( context, 
                    typeof(MethodToDataFactoryMapping), dataTypeName);
            return dataFactoryMapping is not null;
        }

        public INameService GetNameService()
        {
            return environment.GetModule<INameService>();
        }

        public void Store(string dataTypeName, 
            MethodToDataFactoryMapping typeFactoryMap)
        {
            var settings = context.GetStoredSettings<Type>();
            var setting = settings.GetSetting<string, MethodToDataFactoryMapping>(
                context, typeof(MethodToDataFactoryMapping), dataTypeName);
            if(setting is null)
            {
                settings.Add(context, typeof(MethodToDataFactoryMapping), 
                    dataTypeName, typeFactoryMap);
            }
        }

        public ModuleBuilder GetModuleBuilder()
        {
            var settings = context.GetStoredSettings<Type>();
            var setting = settings.GetSetting<string, ModuleBuilder>(
                context, typeof(ModuleBuilder), MODULE_BUILDER);
            if (setting is not null)
            {
                //There is only one module builder in the store;
                return setting;
            } else
            {
                var assemblyName = new AssemblyName(
                    $"{INTERCEPTION_RECORDS}_{Guid.NewGuid():N}");
                var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(
                    assemblyName, AssemblyBuilderAccess.Run);
                var moduleBuilder = assemblyBuilder.DefineDynamicModule(
                    METHOD_PARAMETER_RECORD);
                settings.Set(
                    context, typeof(ModuleBuilder), MODULE_BUILDER,moduleBuilder);
                return moduleBuilder;
            }
        }

        public void Store(Type dataType)
        {
            var settings = context.GetStoredSettings<Type>();
            if(settings.GetSetting<string,Type>(
                context, GetType(),dataType.Name) is null)
            {
                settings.Add(context, GetType(), dataType.Name, dataType);
            }
        }

        public IEnumerable<Type> GetDataTypes(Func<int, bool> predicate)
        {
            var settings = context.GetStoredSettings<Type>();
            var allTypes = settings.GetAllSettings<string, Type>(context);
            return !allTypes.Any() ? []
                : allTypes.Where(t=>t.Value.GetConstructors().Any(c=>predicate(c.GetParameters().Length)))
                    .Select(kvp => kvp.Value);
        }
    }
}
