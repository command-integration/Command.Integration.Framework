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
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionBuilder.Implementation
{
    internal class OnOrHandler
        : IOnOrHandler
    {
        public void OnOr(IExceptionBuilderContext context)
        {
            ExceptionBuilderState state = context.GetExceptionBuilderState();

            // Notifying the Proposition Builder to create a proposition on the
            // running target
            var delegateSelector = context.GetDelegateSelector();
            delegateSelector.On(state.Target);

            // Notifying the Proposition Builder to create a proposition on the
            // running parameter
            if (state.Parameter is not null)
            {
                var parameterSelector = context.GetParameterSelector();
                parameterSelector.WithParameter(state.Parameter!.Name!);
            }

            state.Operator = BooleanOperatorType.Or;
            context.SetExceptionBuilderState(state);
        }
    }
}
