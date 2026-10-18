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
using Command.Integration.Core.Exceptions;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions;

namespace Command.Integration.Validation.ExceptionalConditions.Builders
{
    public interface IExceptionalConditionBuilderContext
    {
        void AddExceptionalCondition(string conditionId, ExceptionalConditionArgument setting);
        ExceptionalConditionBuilderState GetBuilderState();
        IBuildHandler GetBuildHandler();
        ExceptionalConditionArgument GetConfigurationSetting(string conditionId);
        IOnHandler GetOnHandler();
        IParameterSelector GetParameterSelector();
        IWithParameterHandler GetWithParameterHandler();
        void SetBuilderState(ExceptionalConditionBuilderState state);
        IExceptionalConditionFactory<TException> GetExceptionalConditionFactory<TException>()
            where TException : Exception;
        IArgumentBuilder GetArgumentBuilder();
        IArgumentHandler GetArgumentHandler();
        IExceptionalConditionBuildHandler GetExceptionalConditionBuildHandler();
        IExceptionalCondition<TException>? GetExceptionalCondition<TException>(
            string conditionId)
            where TException :Exception;
        void AddExceptionalCondition<TException>(
            string conditionId,
            IExceptionalCondition<TException> exceptionalCondition)
            where TException : Exception;
    }
}
