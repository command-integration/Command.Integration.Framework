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

using Command.Integration.Core.Bridge;
using System.Reflection;

namespace Command.Integration.Core.Exceptions
{
    public interface IOperator
        : IState
    {
        ICondition ForParameter(string parameterName);

        IExpression ThrowWhen(Type exceptionType, string conditionId);

        IExpression ThrowWhen(string conditionId);
        
        IExpression ThrowWhen(Type exceptionType, string parameterName, string conditionId);

        IExpression ThrowWhen(string parameterName, string conditionId);

        ICondition Not();
    }
}
