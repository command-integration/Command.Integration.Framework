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
using System.Linq.Expressions;

// clients interfaces are defind by the client. The bridge requires their types
// to be able to create dynamic implementations for them.
// This requires a builder to create the workflow, to gether with initialilzation
// of the tool.
namespace Command.Integration.Core.Bridge.Builder
{
    public interface IBridgeTerminalStateBuilder
    {
        IBridgeTerminalStateBuilder OnActivation(Action activationHandler);
        IBridgeTerminalStateBuilder OnDeactivation(Action deactivationHandler);
        IBridgeTerminalStateBuilder OnEntry(Action entryHandler);
        IBridgeTerminalStateBuilder OnEntry(Action<MethodCallExpression> action);
        IBridgeTerminalStateBuilder OnEntryFrom(MethodCallExpression transition, Action action);
        IBridgeTerminalStateBuilder OnEntryFrom(MethodCallExpression transition, Action<MethodCallExpression> action);
    }

    public interface IBridgeTerminalStateBuilder<TData>
    {
        IBridgeTerminalStateBuilder<TData> OnActivation(Action activationHandler);
        IBridgeTerminalStateBuilder<TData> OnDeactivation(Action deactivationHandler);
        IBridgeTerminalStateBuilder<TData> OnEntry(Action entryHandler);
        IBridgeTerminalStateBuilder<TData> OnEntry(Action<MethodCallExpression> action);
        IBridgeTerminalStateBuilder<TData> OnEntryFrom(MethodCallExpression transition, Action action);
        IBridgeTerminalStateBuilder<TData> OnEntryFrom(MethodCallExpression transition, Action<MethodCallExpression> action);        
    }

}
