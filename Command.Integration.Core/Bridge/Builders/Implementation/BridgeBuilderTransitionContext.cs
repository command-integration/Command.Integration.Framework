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

namespace Command.Integration.Core.Bridge.Builder.Implementation
{
    internal class BridgeBuilderTransitionContext
        : IBridgeBuilderTransitionContext
    {
        public void AddSetting<TParameter,TSetting>(
            IContext context, MethodCallExpression methodCall,
            TParameter parameter, TSetting setting)
        {
            var settings = context.GetStoredSettings<MethodCallExpression>();
            settings.CreateSetting(context,methodCall, parameter, setting);
        }

        public void CreateTransition(IContext context, 
            string transition, MethodCallExpression methodCall)
        {
            if (context.HasStorage<KeyValuePair<string,MethodCallExpression>>())
            {
                context.Add(KeyValuePair.Create(transition,methodCall));
            }
            else 
            {
                context.Store(kvp=>kvp.Key, KeyValuePair.Create(transition,methodCall)); 
            }
        }

        public IEnumerable<MethodCallExpression> GetAll(IContext context)
        {
            return context.GetAll<string,KeyValuePair<string, MethodCallExpression>>()
                .Select(kvp=>kvp.Value);
        }

        public IEnumerable<MethodCallExpression> GetAll(IContext context, Func<MethodCallExpression, bool> predicate)
        {
            return context.GetAll<MethodCallExpression, KeyValuePair<MethodCallExpression, bool>>(
                kvp => predicate(kvp.Key))
                .Select(kvp => kvp.Key);
        }

        public TSetting? GetSetting<TParameter, TSetting>(IContext context, 
            MethodCallExpression methodCall, TParameter parameter)
        {
            var settings = context.GetStoredSettings<MethodCallExpression>();
            return settings.GetSetting<TParameter, TSetting>(
                context, methodCall, parameter);
        }

    }
}
