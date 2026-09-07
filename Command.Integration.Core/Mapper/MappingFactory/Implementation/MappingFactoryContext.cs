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
using Command.Integration.Core.Data;
using Command.Integration.Core.NameService;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Command.Integration.Core.Mapper.MappingFactory.Implementation
{
    internal class MappingFactoryContext(IServiceProvider provider)
        : IMappingFactoryContext
    {
        private readonly IContext _context = provider.GetRequiredService<IContext>();

        public void AddMappingFunction(Type type, string sourceTypeName, 
            Func<object, object> mappingFunction)
        {
            var settings = _context.GetStoredSettings<Type>();
            settings.CreateSetting(_context, type, sourceTypeName, mappingFunction);
        }

        public IMappingArgumentFactory GetMappingArgumentFactory()
        {
            return provider.GetRequiredService<IMappingArgumentFactory>();
        }

        public Func<object, object>? GetMappingFunction(Type type, string argumentName)
        {
            var settings = _context.GetStoredSettings<Type>();
            return settings.GetSetting<string, Func<object, object>>(
                _context, type, argumentName);
        }

        public INameService GetNameService()
        {
            return provider.GetRequiredService<INameService>();
        }

        public IDelegateSelectionHandler GetDelegateSelectionHandler()
        {
            return provider.GetRequiredService<IDelegateSelectionHandler>();
        }

        public ISourceValueExtractorVisitor GetSourceValueExtractorVisitor()
        {
            return provider.GetRequiredService<ISourceValueExtractorVisitor>();
        }

        public void AddMethod(Type type, string delegateName, MethodInfo method)
        {
            var settings = _context.GetStoredSettings<Type>();
            settings.CreateSetting(_context,type, delegateName, method);
        }

        public MethodInfo? GetMethod(Type type, string delegateName)
        {
            var settings = _context.GetStoredSettings<Type>();
            return settings.GetSetting<string,MethodInfo>(_context,type,delegateName);
        }

        public Delegate? GetDelegate(Type type, string delegateName)
        {
            var settings = _context.GetStoredSettings<Type>();
            return settings.GetSetting<string, Delegate>(_context, type, delegateName);
        }

        public IDelegateInvocationHandler GetDelegateInvocationHandler()
        {
            return provider.GetRequiredService<IDelegateInvocationHandler>();
        }

        public void AddDelegate(Type type, string delegateName, Delegate @delegate)
        {
            var settings = _context.GetStoredSettings<Type>();
            settings.CreateSetting(_context, type, delegateName, @delegate);
        }

        public ISourceDelegateExtractor GetSourceDelegateExtractor()
        {
            return provider.GetRequiredService<ISourceDelegateExtractor>();
        }

        public ISinkDelegateExtractor GetSinkDelegateExtractor()
        {
            return provider.GetRequiredService<ISinkDelegateExtractor>();
        }

        public void ClearAllSettings()
        {
            // any method
            var settings = _context.GetStoredSettings<Type>();
            settings.Remove<string,MethodInfo>(_context);

            // any delegate
            settings.Remove<string, Delegate>(_context);

            // any mapping function
            settings.Remove<string, Func<object, object>>(_context);
        }
    }
}
