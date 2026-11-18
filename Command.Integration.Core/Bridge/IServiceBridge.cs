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

using Command.Integration.Core.Data;
using Command.Integration.Core.DTO;

namespace Command.Integration.Core.Bridge
{
    // A bridge is a component that serves as an interface for a client
    // to a third party tool. The main reason why a client requires a bridge
    // is the client is subject to a different application architecture
    // constraints than the tool provides
    // These constraints could be data-model, interface-contract and use case
    // process
    // A standard organization of a subsystem could serve as a guideline
    // the client and the third party tool (referred to as a tool, for brevity.
    // The tool supports a set of interfaces, behind which is expected to
    // stand a façade responsible for the use cases the tool provides. At the
    // other end, the tool requires other components (tools) on which it depends.
    //
    // Generally the client defines external services required to support its
    // own use cases. each external service is defined in terms of a set of use cases
    // together with data-models, and interfaces. Usually the client creates interfaces
    // to expected tools and conducts implementation against this contract 
    // 
    // The simplest use case for a bridge is mapping dto between the expected
    // and actual tool. Where the two has no process difference (the sequence, and
    // timing of method calls are the same. In such cases the task of the bridge
    // is to map the incoming dto with the outgoing DTOs and dispatching the call
    // to a method in the  expected contract to (possibly multiple) methods from
    // tool's interface
    // 
    // More advanced use cases for a bridge involve reconciling the difference in
    // the process model. This problem could be modeled by regarding the bridge
    // as a context free grammar language system which takes its input symbols from
    // the client and produces valid expressions of the tools language.
    // this may also involve caching payload for differed use.
    public interface IServiceBridge
        : IModule
    {
        string CurrentProtocol { get;}

        FSMOutput Process(IDataChannel<FSMInput> channel);
    } 
}
