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

using Command.Integration.Core.Data;
using Command.Integration.Core.NameService;
using System.Reflection;

namespace Command.Integration.Core.Mapper.MappingFactory
{
    public interface IMappingFactoryContext
    {
        void AddMappingFunction(Type sourceType, string argumentTypeName, Func<object, object> mappingFunction);
        IMappingArgumentFactory GetMappingArgumentFactory();
        Func<object, object>? GetMappingFunction(Type sourceType, string argumentTypeName);
        INameService GetNameService();
        IDelegateSelectionHandler GetDelegateSelectionHandler();
        ISourceValueExtractorVisitor GetSourceValueExtractorVisitor();
        void AddMethod(Type type, string delegateName, MethodInfo method);
        MethodInfo? GetMethod(Type type, string delegateName);
        Delegate? GetDelegate(Type type, string delegateName);
        IDelegateInvocationHandler GetDelegateInvocationHandler();
        void AddDelegate(Type type, string delegateName, Delegate @delegate);
        ISourceDelegateExtractor GetSourceDelegateExtractor();
        ISinkDelegateExtractor GetSinkDelegateExtractor();
        void ClearAllSettings();
    }
}
