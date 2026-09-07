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

using Command.Integration.Core.Context;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder
{
    public interface IBridgeBuilderTransitionContext
    {
        void CreateTransition(IContext context, string transition, MethodCallExpression methodCall);
        void AddSetting<TParameter, TSetting>(
            IContext context, MethodCallExpression methodCall,
            TParameter parameter, TSetting setting); 
        IEnumerable<MethodCallExpression> GetAll(IContext context);
        IEnumerable<MethodCallExpression> GetAll(IContext context, Func<MethodCallExpression, bool> predicate);
        TSetting? GetSetting<TParameter, TSetting>(IContext context,
            MethodCallExpression methodCall, TParameter parameter);
    }
}
