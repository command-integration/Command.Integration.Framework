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

using Command.Integration.Core.Bridge;
using System.Reflection;

namespace Command.Integration.Core.Exceptions
{
    public interface ICondition
        : IState
    {
        ICondition WithArgument(Func<object?[],bool> predicate,
            string[] parameterNames);
        ICondition WithArgument(
            Type argumentType, 
            object? argument);
        ICondition WithArgument(
            Type stateType, Type argumentType,
            object state, string stateDelegateName,
            string stateArgumentPath);
        ICondition Not();
        IExpression ThrowWhen(Type openImplementationType, Type exceptionType);
        IExpression ThrowWhen(Type openImplementationType);
    }

}
