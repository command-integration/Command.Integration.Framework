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

using Command.Integration.Core;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Utility;
using Command.Integration.Validation.DTO;

namespace Command.Integration.Validation.ExceptionalConditions.Builders.Implementation
{
    internal class BuildHandler
        : IBuildHandler
    {
        public string Build(IExceptionalConditionBuilderContext context, 
            Type openImplementationType, Type exceptionType)
        {
            ExceptionalConditionBuilderState state = context.GetBuilderState();
            state.OpenImplementationType = openImplementationType;
            string[] argumentSignatures = [..state.Arguments.SelectMany(
                argument => (string[])[
                    argument.GetType().AssemblyQualifiedName?? argument.GetType().Name,
                    argument.ToString(),
                    argument.ArgumentId
                ])];

            // create an identifier to the configuration setting
            string[] settingSignature = [
                //the type on which the target method  is  defined
                state.Method.DeclaringType?.AssemblyQualifiedName??string.Empty,

                // in case multiple conditions of the same type, but different arguments
                // are defined 
                ..argumentSignatures
            ];
            string settingFigurePrint = NameServiceHelpers.GetFingerPrintHash(settingSignature)[..16];
            string conditionId = $"{state.Method.Name}_{state.Parameter?.Name}_{settingFigurePrint}";
            var setting = new ExceptionalConditionArgumentCollection(
                conditionId,
                exceptionType,
                openImplementationType,
                state.Arguments);

            // Raise configuration event
            var callbackCoordinator = context.GetCallbackCoordinator();
            var configurationEvent = new ConfigurationDomain.OnExceptionalConditionCreated();
            callbackCoordinator.Dispatch(
                configurationEvent.EventMethod(),
                [conditionId, setting]);

            // Clear state to get it ready to build the next exceptionalCondition
            context.Clear();

            return conditionId!;

        }

        public void PreCompiledProposition(
            IExceptionalConditionBuilderContext context, string conditionId)
        {
            // Since client decided to use pre-compiled proposition,
            // dismiss the current build sequence
            context.Clear();
        }
    }
}
