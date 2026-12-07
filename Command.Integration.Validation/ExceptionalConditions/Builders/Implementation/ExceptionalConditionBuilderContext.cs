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
using Command.Integration.Core.Context;
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class ExceptionalConditionBuilderContext(
        IContext context,
        IBuildHandler buildHandler,
        IOnHandler onHandler,
        IWithParameterHandler withParameterHandler,
        IArgumentHandler argumentHandler,
        IEnvironmentContext environmentContext
    )
        : IExceptionalConditionBuilderContext
    {
        public ICallbackCoordinatorInternal GetCallbackCoordinator()
        {
            return environmentContext.GetModule<ICallbackCoordinatorInternal>();
        }

        public ExceptionalConditionBuilderState GetBuilderState()
        {
            var state = context.Read<Type,ExceptionalConditionBuilderState>(typeof(ExceptionalConditionBuilderState));
            if(state == null)
            {
                throw new InvalidOperationException($"{nameof(ExceptionalConditionBuilderState)} is not available.");
            }
            return state;
        }

        public IBuildHandler GetBuildHandler()
        {
            return buildHandler;
        }

        public IOnHandler GetOnHandler()
        {
            return onHandler;
        }

        public IParameterSelector GetParameterSelector()
        {
            return environmentContext.GetModule<IParameterSelector>();
        }

        public IWithParameterHandler GetWithParameterHandler()
        {
            return withParameterHandler;
        }

        public void SetBuilderState(ExceptionalConditionBuilderState state)
        {
            if(context.HasStorage<ExceptionalConditionBuilderState>())
            {
                context.Write<Type,ExceptionalConditionBuilderState>(state);
            }
            else
            {
                context.Store(_=>typeof(ExceptionalConditionBuilderState), state);
            }    
        }

        public IArgumentHandler GetArgumentHandler()
        {
            return argumentHandler;
        }

        public IArgumentBuilder GetArgumentBuilder()
        {
            return environmentContext.GetModule<IArgumentBuilder>();
        }

        public void Clear()
        {
            context.Reset();
        }
    }
}
