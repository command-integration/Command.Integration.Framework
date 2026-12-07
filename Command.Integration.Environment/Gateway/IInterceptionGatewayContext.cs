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

using Command.Integration.Core;
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.DTO;

namespace Command.Integration.Environment.Gateway
{
    public interface IInterceptionGatewayContext
        : IModuleContext
    {
        List<Action> GetAllGateActions();
        List<Action<object?>> GetAllCompletionActions();
        IInterceptionAction GetInterceptionAction(Type interceptionActionType);
        IInterceptionHandler GetInterceptionHandler();
        IEnumerable<InterceptionActionState> GetInterceptionSequence();
        INameService GetNameService();
        string? GetProtocol();
        void SetExecutionSequence(IEnumerable<InterceptionActionState> executionSequence);
        void UpdateExecutionSequence(
            IEnumerable<InterceptionActionState> executionSequence);
    }
}
