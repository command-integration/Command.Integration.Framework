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
using Command.Integration.Core.Context;
using Command.Integration.Core.NameService;
using Command.Integration.Environment.DTO;

namespace Command.Integration.Environment.Gateway.Implementation
{
    internal class InterceptionGatewayContext(
        IContext context,
        IInterceptionHandler interceptionHandler,
        IEnvironmentContext environmentContext
    ) : IInterceptionGatewayContext
    {
        public List<Action<object?>> GetAllCompletionActions()
        {
            var sequence = GetInterceptionSequence();
            return [.. sequence.Where(ia => ia.OnTargetCompleted != null)
                .Select(ia => ia.OnTargetCompleted!)];
        }

        public List<Action> GetAllGateActions()
        {
            var sequence = GetInterceptionSequence();
            return [.. sequence.Where(ia => ia.GateAction != null)
                .Select(ia => ia.GateAction!)];
        }

        public IInterceptionAction GetInterceptionAction(Type interceptionActionType)
        {
            return (IInterceptionAction)environmentContext.GetModule(
                interceptionActionType);
        }

        public IInterceptionHandler GetInterceptionHandler()
        {
            return interceptionHandler;
        }

        public IEnumerable<InterceptionActionState> GetInterceptionSequence()
        {
            if (!context.HasStorage<IEnumerable<InterceptionActionState>>())
            {
                throw new InvalidOperationException(
                    "No Execution Sequence has been registered.");
            }
            return context.Read<Type,IEnumerable<InterceptionActionState>>(
                typeof(IInterceptionGateway))!;
        }

        public string? GetProtocol()
        {
            return GetNameService().CreateName(typeof(IInterceptionGateway));
        }

        public void SetExecutionSequence(
            IEnumerable<InterceptionActionState> executionSequence)
        {
            if (context.HasStorage<IEnumerable<InterceptionActionState>>())
            {
                throw new InvalidOperationException(
                    "Execution Sequence can be set only once.");
            }
            context.Store(_ => typeof(IInterceptionGateway), executionSequence);
        }

        public void UpdateExecutionSequence(
            IEnumerable<InterceptionActionState> executionSequence)
        {
            if (!context.HasStorage<IEnumerable<InterceptionActionState>>())
            {
                throw new InvalidOperationException(
                    "No Execution Sequence has been registered.");
            }
            context.Write<Type,IEnumerable<InterceptionActionState>>(executionSequence);
        }

        private INameService GetNameService()
        {
            return environmentContext.GetModule<INameService>();
        }

        INameService IInterceptionGatewayContext.GetNameService()
        {
            return GetNameService();
        }
    }
}
