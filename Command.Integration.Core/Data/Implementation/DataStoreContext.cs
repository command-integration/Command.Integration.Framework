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
    internal class DataStoreContext(IServiceProvider serviceProvider) 
        : IDataStoreContext
    {
        private const string INTERCEPTION_RECORDS = "InterceptionArgumentsRecords";
        private const string METHOD_PARAMETER_RECORD = "MethodParameterRecord";
        private readonly IContext _context = serviceProvider.GetRequiredService<IContext>();
        public IDataChannel GetDataChannel(Type type)
        {
            Type channelType = typeof(IDataChannel<>)
                .MakeGenericType(type);
            return (IDataChannel)serviceProvider.GetRequiredService(channelType);
        }

        public bool GetDataType(MethodInfo method, out Type? dataType)
        {
            INameService nameService = GetNameService();
            var dataTypeName = nameService.CreateName(method);
            (_, dataType) = _context.Read<string, KeyValuePair<string, Type>>(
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

        public bool HasMap(MethodInfo method, out MethodToDataFactoryMapping? dataFactoryMapping)
        {
            var nameService = serviceProvider.GetRequiredService<INameService>();
            var dataTypeName = nameService.CreateName(method);
            (_, dataFactoryMapping) = _context.Read<string,
                KeyValuePair<string, MethodToDataFactoryMapping>>(dataTypeName);
            return dataFactoryMapping != null;
        }

        public INameService GetNameService()
        {
            return serviceProvider.GetRequiredService<INameService>();
        }

        public void Store(string dataTypeName, MethodToDataFactoryMapping typeFactoryMap)
        {
            if(_context.HasStorage<KeyValuePair<string, MethodToDataFactoryMapping>>())
            {
                _context.Add(KeyValuePair.Create(dataTypeName, typeFactoryMap));
            }
            else
            {
                _context.Store(
                    kvp => kvp.Key,
                    KeyValuePair.Create(dataTypeName, typeFactoryMap));
            }
        }

        public ModuleBuilder GetModuleBuilder()
        {
            if (_context.HasStorage<KeyValuePair<string, ModuleBuilder>>())
            {
                //There is only one module builder in the store;
                return _context.GetAll<string,
                    KeyValuePair<string, ModuleBuilder>>().First().Value;
            } else
            {
                var assemblyName = new AssemblyName($"{INTERCEPTION_RECORDS}_{Guid.NewGuid():N}");
                var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
                var moduleBuilder = assemblyBuilder.DefineDynamicModule(METHOD_PARAMETER_RECORD);
                _context.Store(
                    kvp => kvp.Key,
                    KeyValuePair.Create(moduleBuilder.Name, moduleBuilder));
                return moduleBuilder;
            }
        }

        public void Store(Type dataType)
        {
            if (_context.HasStorage<KeyValuePair<string, Type>>())
            {
                _context.Add(KeyValuePair.Create(dataType.Name, dataType));
            } else
            {
                _context.Store(kvp => kvp.Key,
                    KeyValuePair.Create(dataType.Name, dataType));
            }
        }

        public IEnumerable<Type> GetDataTypes(Func<int, bool> predicate)
        {
            var namesAndTypes = _context.GetAll<string, KeyValuePair<string, Type>>(
                data =>
                {
                    var paramLength = data.Value.GetConstructors()
                    .Max(c => c.GetParameters().Length);
                    return predicate(paramLength);
                });
            return namesAndTypes.Select(kvp => kvp.Value);
        }
    }
}
