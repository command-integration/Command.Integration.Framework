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
using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionalConditions
{
    public interface IExceptionalConditionContext
        : IModuleContext
    {
        IExceptionalCondition<TException> GetSpecificExceptionalCondition<TException>(
            Type openImplementationType)
            where TException : Exception;

        ExceptionalConditionArgument[] GetArguments();
        
        string? GetConditionId();

        //$"{Argument.Parameter.Name} should be equal to " +
        //  $"{Argument.ComparisonValue}.";

        //$"{Argument.Parameter.Name} should be greater than " +
        //    $"{Argument.ComparisonValue}."

        //$"Values of {string.Join(',', Argument.argumentNames.Select(a => $"'{a}'"))} " +
        //    $"are inconsistent.";
        string GetMessage(Type openExceptionalCondition);

        // $"{Argument.Parameter.Name} should not be equal to " +
        //  $"{Argument.ComparisonValue}."

        //$"{Argument.Parameter.Name} should be less than or equal to " +
        //    $"{Argument.ComparisonValue}.";

        //$"Values of {string.Join(',', Argument.argumentNames.Select(a => $"'{a}'"))} " +
        //    $"are consistent.";
        string GetNegativeMessage(Type openExceptionalCondition);
        
        object GetStateModule(Type stateSourceModule);
        
        void SetPropositionState(PropositionState state);
        void Reset();
    }
}
