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
using System.Reflection;

namespace Command.Integration.Core.Data.Implementation
{
    internal class DataStoreService(IDataStoreContext context)
        : IDataStoreService
    {
        public void CaptureMethodCall(MethodInfo method, object?[] methodParameterValues)
        {
            var capturedData = CaptureMethodCallData(method, methodParameterValues);
            var dataChannel = GetChannel(method)!;
            dataChannel.ProduceDelegate(
                capturedData,
                $"{InterceptionType.DataFlow}-{method.Name}({
                    string.Join(',',method.GetParameters().Select(p=>p.Name))})");
        }

        public object CaptureMethodCallData(MethodInfo method, object?[] methodParameterValues)
        {
            MethodToDataFactoryMapping? dataFactoryMapping = null;
            if (!context.HasMap(method, out dataFactoryMapping))
            {
                IDataTypeFactoryFinder typeFinder = context.GetDataTypeFactoryFinder();
                if (!typeFinder.FindDataTypeFactory(context, method, out dataFactoryMapping))
                {
                    IMethodDataTypeGenerator generator = context.GetDataTypeGenerator();
                    dataFactoryMapping = generator.GenerateMap(context, method);
                }
            }
            return dataFactoryMapping!.DataFactory(methodParameterValues);
        }

        public void CaptureMethodReturn(MethodInfo method, object? returnData)
        {
            context.GetDataChannel(method.ReturnType)
                .ProduceDelegate!(returnData, method.Name);
        }

        public MethodToDataFactoryMapping ConfigureMethodCall(MethodInfo method)
        {
            MethodToDataFactoryMapping? dataFactoryMapping = null;
            if (!context.HasMap(method, out dataFactoryMapping))
            {
                IDataTypeFactoryFinder typeFinder = context.GetDataTypeFactoryFinder();
                bool found = typeFinder.FindDataTypeFactory(context, method, out dataFactoryMapping);
                if (!found)
                {
                    IMethodDataTypeGenerator generator = context.GetDataTypeGenerator();
                    dataFactoryMapping = generator.GenerateMap(context, method);
                    //ErrorManagementExtension.Create()
                    //    .When(()=>dataFactoryMapping == null)
                    //    .Notify(ERRORS.NOT_EXPECTED, 
                    //        "Dynamic method data generation", "to fail", "method call configuration")
                    //    .Throw<ApplicationException>();
                    return dataFactoryMapping;
                }
            }
            return dataFactoryMapping!;
        }

        public IDataChannel? GetChannel(MethodInfo method)
        {
            MethodToDataFactoryMapping? map = null;
            if(context.HasMap(method, out map))
            {
                return context.GetDataChannel(map!.TargetDataType);
            }
            return null;
        }

        public IDataChannel<TData>? GetChannel<TData>()
        {
            return (IDataChannel<TData>?)context.GetDataChannel(typeof(TData));
        }
    }
}
