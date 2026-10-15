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

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeStateBuilder<TInterface>(
        IBridgeBuilderContext context)
        : IBridgeStateBuilder<TInterface>
        where TInterface : class, IState
    {
        public IBridgeStateBuilder<TInterface> SubStateOf<TMaster>()
            where TMaster : class,IState
        {
            IBridgeBuilderStateHandler handler = context.GetBridgeBuilderStateHandler();
            handler.SubStateOf(context, typeof(TInterface), typeof(TMaster));
            return this;
        }
    }
}
