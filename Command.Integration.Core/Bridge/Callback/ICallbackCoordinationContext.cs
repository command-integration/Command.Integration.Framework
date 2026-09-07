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

using Command.Integration.Core.DTO;
using Command.Integration.Core.NameService;
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Callback
{
    public interface ICallbackCoordinationContext
    {
        void AddCallback(string eventId, string eventTarget, string delegateName, Delegate callback);
        ICallbackReceiptor GetCallbackReceiptor();
        INameService GetNameService();
        IEnumerable<Delegate> GetCallbacks(
            string eventId, string eventTarget, string delegateName);
        void RemoveCallbacks(string eventId, string eventTarget, string delegateName, 
            Delegate callback);
        TInterface? GetCallbackTarget<TInterface>() where TInterface : class;
        void AddCallback(string eventId, string eventTarget, 
            TransitionStage eventType, string delegateName, Action callback);
        IEnumerable<Delegate> GetCallbacks(string eveintId, string eventTarget,
            TransitionStage transitionStage, string delegateName);
    }
}
