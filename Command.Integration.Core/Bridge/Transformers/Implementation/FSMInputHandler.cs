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
using Command.Integration.Core.DTO;
using ErrorManagement;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Transformers.Implementation
{
    internal class FSMInputHandler
        : IFSMInputHandler
    {
        public bool CreateTrigger(IServiceBridgeContext context, 
            FSMInput? fsmInput, out string trigger)
        {
            // check the provided channel is valid
            ErrorManagementExtension.Create()
                .When(() => fsmInput == null)
                .Notify(ERRORS.EMPTY_COLLECTION, "of FSMInput")
                .Throw<InvalidOperationException>();

            // obtain method call expression from the metadata
            var transitionInvereMap = context.GetResource<
                Func<string, MethodCallExpression>>();
            var methodCall = transitionInvereMap!(fsmInput!.Transition);

            // convert the payload to its interception original format
            var store = context.GetDataStoreService();
            var mapping = store.ConfigureMethodCall(methodCall.Method);
            var inputPayload = fsmInput.Payload;
            object?[] payload = (inputPayload == null)
                ? [] : mapping.DataPresenter(fsmInput!.Payload!);

            // store the current transition payload
            context.SetResource(payload);
            trigger = fsmInput.Transition;
            return true;
        }
    }
}
