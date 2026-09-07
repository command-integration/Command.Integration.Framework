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

// clients interfaces are defind by the client. The bridge requires their types
// to be able to create dynamic implementations for them.
// This requires a builder to create the workflow, to gether with initialilzation
// of the tool.
using System.Linq.Expressions;

namespace Command.Integration.Core.Bridge.Builder
{
    public interface IBridgeTriggerBuilder
    {
        // applies a guard on the current transition
        // the current transition is accessed from the context
        IBridgeTriggerBuilder If(MethodCallExpression methodCall, 
            Func<object[], bool> condition);
        
        IBridgeTriggerBuilder If(MethodCallExpression methodCall, 
            Func<bool> condition);
        
        IBridgeTriggerBuilder OnTransition(MethodCallExpression methodCall);
        
        IBridgeTriggerBuilder OnTransitionWP(MethodCallExpression methodCall);
        
        IBridgeTriggerBuilder OnTransitionIf(MethodCallExpression methodCall,
            Func<object[], bool> condition);
        IBridgeTriggerBuilder OnTransitionWPIf(MethodCallExpression methodCall,
            Func<object[], bool> condition);
    }
}
