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

using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.Mapper.MappingFactory;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{
    internal class FactoryBridgeProxy<TTargetDelegate, TSinkDelegate>(
        IServiceProvider serviceProvider)
        : IEventSinkSource<TTargetDelegate, TSinkDelegate>
        where TTargetDelegate : Delegate
        where TSinkDelegate : Delegate
    {
        public TSinkDelegate Convert(TTargetDelegate delegateParameter)
        {
            if (typeof(TTargetDelegate).IsAbstract &&
                typeof(TTargetDelegate).GetGenericTypeDefinition() == typeof(Action<>))
            {
                Type tParameter = typeof(TTargetDelegate).GetGenericArguments()[0];

                //construct worflow-callback-receiptor-type
                Type receiptorType = typeof(WorkflowCallbackReceiptor<,>)
                    .MakeGenericType(tParameter, typeof(TSinkDelegate));

                // and resolve the needed WorkflowCallbackReceiptor
                var receiptor = serviceProvider.GetRequiredService(receiptorType);
                receiptor.

            }
        }

        public void Handle(TSinkDelegate @delegate)
        {
            throw new NotImplementedException();
        }
    }


    internal class SourceForwarder<TEvent, TDelegate>(
          IServiceProvider provider
        )
        : IDelegateSource<MachineTransition, MethodCallExpression>
        where TEvent : ICallback<TDelegate>
        where TDelegate : Delegate
    {
        public MethodCallExpression Convert(MachineTransition delegateParameter)
        {
            provider.GetRequiredService<WorkflowCallbackReceiptor<TEvent, TDelegate>>();
            return receiptor.Convert(delegateParameter);
        }

        public void Handle(MethodCallExpression methodCall)
        {
            Handle(methodCall);
        }
    }

}