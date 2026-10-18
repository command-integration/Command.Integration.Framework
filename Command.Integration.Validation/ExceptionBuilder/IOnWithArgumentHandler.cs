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

using System.Linq.Expressions;

namespace Command.Integration.Validation.ExceptionBuilder
{
    public interface IOnWithArgumentHandler
    {
        void Argument(IExceptionBuilderContext context, Type argumentType, object? argument);
        void Argument(IExceptionBuilderContext context, Type stateType, Type argumentType,
            object state, string stateDelegateName,
            string stateArgumentPath);
        void Argument(IExceptionBuilderContext context, 
            Func<object?[],bool> predicate, string[] parameterNames);
    }
}
