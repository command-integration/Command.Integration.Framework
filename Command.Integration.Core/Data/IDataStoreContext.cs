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
using Command.Integration.Core.NameService;
using System.Reflection;
using System.Reflection.Emit;

namespace Command.Integration.Core.Data
{
    public interface IDataStoreContext
        : IModuleContext
    {
        IMethodDataTypeGenerator GetDataTypeGenerator();
        IDataTypeFactoryFinder GetDataTypeFactoryFinder();
        IDataChannel GetDataChannel(Type type);
        INameService GetNameService();
        bool GetDataType(MethodInfo method, out Type? dataType);
        bool HasMap(MethodInfo method, out MethodToDataFactoryMapping? dataFactoryMapping);
        void Store(string dataTypeName, MethodToDataFactoryMapping typeFactoryMap);
        ModuleBuilder GetModuleBuilder();
        void Store(Type dataType);
        IEnumerable<Type> GetDataTypes(Func<int, bool> value);
    }
}
