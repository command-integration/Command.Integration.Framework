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


using Command.Integration.Workflow.DTO;

namespace Command.Integration.Core.Bridge
{
    public interface IEventSinkSource<TTargetDelegate>
        : IDomainElement
        where TTargetDelegate : Delegate
    {
        //Translation of target delegate parameters to source delegate parameters
        //pack the result with meta-data let it be passed to Handler
        EventExecutionContext Convert(object[] targetParameters);

        // invoking the dispatcher with source delegate parameters
        void Handle(object[] rowServerArgs);
    }
}
