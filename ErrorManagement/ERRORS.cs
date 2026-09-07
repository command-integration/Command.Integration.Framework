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

namespace ErrorManagement
{
    public static class ERRORS
    {
        public const string IS_REQUIRED = "The parameter '{0}' is required.";
        public const string IS_REQUIRED_AND_UNIQUE = "The parameter '{0}' is required, and should be unique.";
        public const string PARAMETER_SHOULD_BE_OF_TYPE = "The parameter '{0}' should be of '{1}' type.";
        public const string SHOULD_BE_OF_TYPE = "The {0} '{1}' should be of '{2}' type.";
        public const string METHOD_SIGNATURE = "The method {0} should have {1} parameters and return {2}.";
        public const string UNSUPORTED_ARGUMENT_EXPRESSION = "MethodCallExpression for method {0} should only contain one of {1} argument expressions";
        public const string NOT_SUPPORTED = "The value provided in parameter {0} is not supported.";
        public const string UNSUPORTED_MEMBER_ARGUMENT = "The member access expression in parameter {0} supports only {1} expressions.";
        public const string UNREGISTERED_RESOURCE = "No {0} of name: '{1}' is registered.";
        public const string REGISTERED_RESOURCE = "A {0} has already been registered with the name '{1}'.";
        public const string INVALID_OPERATION = "{0} can be {1} only when {2}";
        public const string INVALID_DATA = "The parameter {0} consists of invalid data";
        public const string INVALID_UNDERLYING_DATA = "The  {0} underlying the parameter {1} consists of invalid data";
        public const string INVALID_UNDERLYING_DATA_TYPE = "The {0} underlying the parameter {1} should be of {2} type.";
        public const string MISSING_UNDERLYING_DATA = "The {0} underlying the parameter {1} is missing.";
        public const string SHOULD_BE = "The value of {0} should be {1}";
        public const string SHOULD_NOT_BE = "The value of {0} should not be {1}, when {2}.";
        public const string PROVIDER_BUILD_STAGE_PENDING = "The {0} provider is available only after the build life-cycle stage is successfully completed.";
        public const string EXTENSION_CONFIGURE_STAGE_PENDING = "The {0} provider is available only after the {1} configure life-cycle stage is successfully completed.";
        public const string SERVICE_BUILD_STAGE_PENDING = "The {0} service is available only after the build life-cycle stage is successfully completed.";
        public const string SERVICE_SHOULD_NOT_BE = "The value of {0} should not be null, after the build life-cycle has completed.";
        public const string INDEX_OUTOF_RANGE = "The {0} index is out of range.";
        public const string BROKER_STAGE_PENDING = "{0} is allowed only when the broker enters {1} life-cycle stage.";
        public const string MATCHING_ABORTED = "A required service {0}, with signature '{1}' is not found.";
        public const string NOT_FOUND = "A {0} {1} is not found.";
        public const string EMPTY_COLLECTION = "The collection {0} is empty.";
        public const string NOMORE = "{0} is not available.";
        public const string NOT_INITIALIZED = "{0} is not yet initialized.";
        public const string UNREACHABLE_STATES = "{0} can't  be used as starting state, because {1} are unreachable";
        public const string DOESNOT_CONTAIN = "{0} doesn't contain {1}";
        public const string NOT_EXPECTED = "{0} is not the expected {1} in the {2}.";
        public const string UNSUPORTED_TRIGGER = "The state {0} doesn't support the trigger  {1}.";
    }
}