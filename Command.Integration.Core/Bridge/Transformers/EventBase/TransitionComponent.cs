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

using Command.Integration.Core.Bridge.Transformers.DTO;

namespace Command.Integration.Core.Bridge.Transformers.EventBase
{
    public abstract class TransitionComponent<TTargetDelegate>
        : ComponentEventBase<TTargetDelegate>
    where TTargetDelegate : Delegate
    {
        private readonly string _name;
        public TransitionComponent(
            string state,
            string transition,
            string name) : base(name)
        {
            State = state;
            Transition = transition;
            _name = name;
        }

        public override string Data
        {
            get { return $"{State}.{Transition}"; }
            set
            {
                var dotIndex = value.IndexOf('.');
                State = value.Substring(0, dotIndex);
                Transition = value.Substring(dotIndex + 1);
            }
        }

        public string State { get; private set; }

        public string Transition { get; private set; }
    }
}
