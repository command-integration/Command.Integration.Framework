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

using Stateless;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Transformers.EventBase
{
    public abstract class ComponentEventBase<TTargetDelegate>(string name)
        where TTargetDelegate : Delegate
    {
        public string Name => name;

        public abstract string Data { get; set; }

        public abstract void Configure(
            IEventComposite<TTargetDelegate> composite,
            StateMachine<string, string> machine,
            IServiceBridgeContext context);

        public void Handle(IServiceBridgeContext context,
            MethodCallExpression methodCall,
            object?[] payload)
        {
            Console.WriteLine($"{nameof(ComponentEventBase<TTargetDelegate>).ToUpper()} - " +
                $"MethodCall: {methodCall.Object!.Type.Name}.{methodCall.Method.Name} => {methodCall.Method.ReturnType.Name}{Environment.NewLine}" +
                $"ComponentId: {Name}{Environment.NewLine} Payload [{string.Join(",", payload)}]");
            var dispatcher = context.GetCallbackCoordinatorInternal();
            dispatcher.Dispatch(methodCall,Name,payload);
        }
    }
}
