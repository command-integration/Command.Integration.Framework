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

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class OnForParameterHandler
        : IOnForParameterHandler
    {
        public void ForParameter(IExceptionBuilderContext context, string parameterName)
        {
            var state = context.GetExceptionBuilderState();
            var parameter = DelegateParameterSelector.SelectParameter(
                () => state.Target, parameterName)!;
            state.Parameter = parameter;
            context.SetExceptionBuilderState(state);
        }
    }
}
