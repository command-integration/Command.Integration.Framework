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

using Command.Integration.Core.Utility;
using Command.Integration.Validation.DTO;
using Command.Integration.Validation.ExceptionalConditions.Builders;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class BuildHandler
        : IBuildHandler
    {
        public string Build(IExceptionalConditionBuilderContext context, Type openImplementationType)
        {
            ExceptionalConditionBuilderState state = context.GetBuilderState();
            state.OpenImplementationType = openImplementationType;
            string[] argumentSignatures = [..state.Arguments.SelectMany(
                argument => (string[])[
                (argument is ComparisonArgument compArg) 
                    ? compArg.Parameter?.Name!??string.Empty
                    : string.Empty,
                argument.Identifier])];

            // create an identifier to the configuration setting
            string[] settingSignature = [
                //the type on which the target method  is  defined
                state.Method.DeclaringType?.AssemblyQualifiedName??string.Empty,

                // in case multiple conditions of the same type, but different arguments
                // are defined 
                ..argumentSignatures
            ];
            var setting = state.Arguments.Count switch
            {
                1 => state.Arguments[0] with { OpenImplementationType = openImplementationType},
                _ => throw new NotImplementedException()
            };
            context.SetBuilderState(state);
            string settingFigurePrint = NameServiceHelpers.GetFingerPrintHash(settingSignature)[..16];
            string conditionId = $"{state.Method.Name}_{state.Parameter?.Name}_{settingFigurePrint}";

            // add to state for benefit of a configurator
            context.AddExceptionalCondition(conditionId, setting);
            return conditionId!;
        }
    }
}
