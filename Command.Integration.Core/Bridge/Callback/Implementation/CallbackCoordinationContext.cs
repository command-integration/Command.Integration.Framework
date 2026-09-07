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
using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Bridge.Callback.Implementation
{
    internal class CallbackCoordinationContext(
        IServiceProvider provider,
        IContext context)
        : ICallbackCoordinationContext
    {
        public void AddCallback(
            string eventId, string eventTarget, string delegateName, Delegate callback)
        {
            var settings = context.GetStoredSettings<string>();
            settings.Add<string,Delegate>(context, $"{eventId}-{eventTarget}", delegateName, callback);
        }

        public void AddCallback(string eventId, string eventTarget, 
            TransitionStage eventType, string delegateName, Action callback)
        {
            var settings = context.GetStoredSettings<string>();
            settings.Add<string, Delegate>(context, $"{eventId}-{eventTarget}", delegateName, callback);
            settings.Add<string,TransitionStage>(context, $"{eventId}-{eventTarget}", delegateName, eventType);
        }

        public ICallbackReceiptor GetCallbackReceiptor()
        {
            return provider.GetRequiredService<ICallbackReceiptor>();
        }

        public IEnumerable<Delegate> GetCallbacks(
            string eventId, string eventTarget, 
            TransitionStage transitionStage, string delegateName)
        {
            var settings = context.GetStoredSettings<string>();
            var allDelegates = settings.GetAllSettings <string, Delegate>(
                context, id=>id.Equals($"{eventId}-{eventTarget}"));

            var allStages = settings.GetAllSettings <string, TransitionStage>(
                context, id=>id.Equals($"{eventId}-{eventTarget}"));

            var joinedDelegate = allDelegates.Join(allStages,okey=>okey.Key,ikey=>ikey.Key,(kvp,_)=>kvp.Value);

            return joinedDelegate;
        }

        public IEnumerable<Delegate> GetCallbacks(string eventId, string eventTarget, string delegateName)
        {
            var settings = context.GetStoredSettings<string>();
            var delegates = settings.GetAllSettings <string, Delegate>(
                context, id=>id.Equals($"{eventId}-{eventTarget}"))
                .Where(kvp => delegateName == kvp.Key)
                .Select(kvp=>kvp.Value);

            return delegates;
        }

        public INameService GetNameService()
        {
            return provider.GetRequiredService<INameService>();
        }

        public void RemoveCallbacks(
            string eventId, 
            string eventTarget,
            string delegateName, 
            Delegate callback)
        {
            var settings = context.GetStoredSettings<string>();
            settings.Remove<string,Delegate>(context, $"{eventId}-{eventTarget}", 
                delegateName,callback);
        }

        public TInterface? GetCallbackTarget<TInterface>() where TInterface : class
        {
            return provider.GetService<TInterface>();
        }
    }
}
