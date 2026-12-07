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
using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionalConditions.Implementation
{
    internal class ExceptionalConditionContext(
            IContext context,
            IEnvironmentContext environmentContext
        ) : IExceptionalConditionContext
    {
        public ExceptionalConditionArgument[] GetArguments()
        {
            var propositionState = context.Current<PropositionState>();
            return propositionState!.Arguments;
        }

        public string? GetConditionId()
        {
            var propositionalState = context.Current<PropositionState>();
            return propositionalState!.ConditionId;
        }

        public string GetMessage(Type openExceptionalCondition)
        {
            PropositionState state = context.Current<PropositionState>();
            return state.MessageTemplate;
        }

        public string GetNegativeMessage(Type openExceptionalCondition)
        {
            PropositionState state = context.Current<PropositionState>();
            return state.MessageTemplate;
        }

        public IExceptionalCondition<TException> GetSpecificExceptionalCondition<TException>(
            Type openImplementationType) where TException : Exception
        {
            return (IExceptionalCondition<TException>)GetSpecificExceptionalCondition(
                openImplementationType, typeof(TException));
        }

        public object GetStateModule(Type stateSourceModule)
        {
            return environmentContext.GetModule(stateSourceModule);
        }

        public void Reset()
        {
            context.Reset();
        }

        public void SetPropositionState(PropositionState state)
        {
            if (context.HasStorage<PropositionState>())
            {
                throw new InvalidOperationException(
                    $"Proposition state could only be stored once.");
            }
            context.Store(_ => typeof(PropositionState), state);
        }

        private object GetSpecificExceptionalCondition(Type openImplementationType, Type exceptionType)
        {
            var closedImplementationType = openImplementationType.MakeGenericType(exceptionType);
            return environmentContext.GetModule(closedImplementationType);
        }
    }
}
