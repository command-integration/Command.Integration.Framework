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
using Command.Integration.Core.Bridge.Callback;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using Command.Integration.Core.NameService;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Validation.ExceptionBuilder
{
    public interface IExceptionBuilderContext
        : IModuleContext
    {
        ExceptionBuilderState GetExceptionBuilderState();
        void SetExceptionBuilderState(ExceptionBuilderState state);
        IOnAndHandler GetOnAndHandler();
        IOnNotHandler GetOnNotHandler();
        IOnOrHandler GetOnOrHandler();
        IOnThrowWhenHandler GetOnThrowWhenHandler();
        IDelegateSelector GetDelegateSelector();
        IParameterSelector GetParameterSelector();
        IArgumentBuilder GetArgumentBuilder();
        IExceptionBuildHandler GetBuildHandler();
        IOnForParameterHandler GetOnForParameterHander();
        IOnWithArgumentHandler GetOnWithArgumentHandler();
        IExceptionalCondition<TException> GetExceptionalCondition<TException>(
            string conditionId) where TException : Exception;
        IOnOnHandler GetOnOnHandler();
        INameService GetNameService();
        IServiceScopeFactory GetScopeFactory();
        ICallbackCoordinator GetCallbackCoordinator();
        string GetName();
        void Clear();
    }
}
