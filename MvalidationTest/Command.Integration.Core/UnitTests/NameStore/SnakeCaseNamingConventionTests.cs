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
using Command.Integration.Core.Extensions;
using System.Text.RegularExpressions;

namespace MvalidationTest.Command.Integration.Core.UnitTests.Store
{
    public class SnakeCaseNamingConventionTests
    {

        [Theory]
        [InlineData(["camel_case", "camel", "case"])]
        [InlineData(["first_name", "first", "name"])]
        [InlineData(["user_id", "user", "id"])]
        [InlineData(["is_string_valid", "is", "string", "valid"])]
        [InlineData(["parse_json_data", "parse", "json", "data"])]
        [InlineData(["total_amount", "total", "amount"])]
        [InlineData(["i_phone", "i", "phone"])]
        [InlineData(["item3_count", "item3", "count"])]
        [InlineData(["user_2_name", "user", "2", "name"])]
        [InlineData(["version4_update", "version4", "update"])]
        [InlineData(["max_2d", "max", "2d"])]
        [InlineData(["calculate_final_gross_margin", "calculate", "final", "gross", "margin"])]
        [InlineData(["fetch_user_account_preferences", "fetch", "user", "account", "preferences"])]
        [InlineData(["is_authentication_token_expired", "is", "authentication", "token", "expired"])]
        [InlineData(["convert_celsius_to_fahrenheit", "convert", "celsius", "to", "fahrenheit"])]
        [InlineData(["maximum_allowed_login_attempts", "maximum", "allowed", "login", "attempts"])]
        public void TestSuccessfullPascalCasePartsTest(string sample, params string[] parts)
        {
            (var validationPatter, var partsPattern) = StringExtensions
                .NAME_CONVENSION_PATTERNS[NamingConvention.SnakeCase];

            //validating that this is a camelCase
            Regex regex = new Regex(partsPattern);
            Match match = regex.Match(sample);
            Assert.True(match.Success);

            //breaking into parts
            MatchCollection matches = regex.Matches(sample);
            string[] result = [.. matches.Select(m => m.Value)];
            Assert.Equal(parts, result);
        }


        [Theory]
        [InlineData("userProfile")]
        [InlineData("InvoiceItem")]
        [InlineData("customerSupportTicket")]
        [InlineData("userId")]
        [InlineData("CreatedAt")]
        [InlineData("isLoggedIn")]
        public void TestFailedSnakeCaseTest(string sample)
        {
            (var pattern, _) = StringExtensions
                .NAME_CONVENSION_PATTERNS[NamingConvention.SnakeCase];
            Regex regex = new(pattern);
            Match match = regex.Match(sample);
            Assert.False(match.Success);
        }

        [Theory]
        [InlineData("CamelCase","camel_case")]
        [InlineData("FirstName", "first_name")]
        [InlineData("UserId", "user_id")]
        [InlineData("IsStringValid", "is_string_valid")]
        [InlineData("ParseJsonData", "parse_json_data")]
        [InlineData("TotalAmount", "total_amount")]
        [InlineData("IPhone", "i_phone")]
        [InlineData("Item3Count", "item3_count")]
        [InlineData("User2Name", "user2_name")]
        [InlineData("Version4Update", "version4_update")]
        [InlineData("Max2D", "max2_d")]
        [InlineData("CalculateFinalGrossMargin", "calculate_final_gross_margin")]
        [InlineData("FetchUserAccountPreferences", "fetch_user_account_preferences")]
        [InlineData("IsAuthenticationTokenExpired", "is_authentication_token_expired")]
        [InlineData("ConvertCelsiusToFahrenheit", "convert_celsius_to_fahrenheit")]
        [InlineData("MaximumAllowedLoginAttempts", "maximum_allowed_login_attempts")]

        public void TestFromPascalToSnakeCaseConversion(string pascalCase, string snakeCase)
        {
            var result = pascalCase.ToSnakeCase();
            Assert.Equal(snakeCase, result);
        }

        [Theory]
        [InlineData("camelCase","camel_case")]
        [InlineData("firstName", "first_name")]
        [InlineData("userId", "user_id")]
        [InlineData("isStringValid", "is_string_valid")]
        [InlineData("parseJsonData", "parse_json_data")]
        [InlineData("totalAmount", "total_amount")]
        [InlineData("iPhone", "i_phone")]
        [InlineData("item3Count", "item_3_count")]
        [InlineData("user2Name", "user_2_name")]
        [InlineData("version4Update", "version_4_update")]
        [InlineData("max2D", "max_2_d")]
        [InlineData("calculateFinalGrossMargin", "calculate_final_gross_margin")]
        [InlineData("fetchUserAccountPreferences", "fetch_user_account_preferences")]
        [InlineData("isAuthenticationTokenExpired", "is_authentication_token_expired")]
        [InlineData("convertCelsiusToFahrenheit", "convert_celsius_to_fahrenheit")]
        [InlineData("maximumAllowedLoginAttempts", "maximum_allowed_login_attempts")]

        public void TestFromCamelToSnakeCaseConversion(string pascalCase, string snakeCase)
        {
            var result = pascalCase.ToSnakeCase();
            Assert.Equal(snakeCase, result);
        }

        [Theory]
        [InlineData("CAMEL_CASE", "camel_case")]
        [InlineData("FIRST_NAME", "first_name")]
        [InlineData("USER_ID", "user_id")]
        [InlineData("IS_STRING_VALID", "is_string_valid")]
        [InlineData("PARSE_JSON_DATA", "parse_json_data")]
        [InlineData("TOTAL_AMOUNT", "total_amount")]
        [InlineData("I_PHONE", "i_phone")]
        [InlineData("ITEM3_COUNT", "item3_count")]
        [InlineData("USER_2_NAME", "user_2_name")]
        [InlineData("VERSION4_UPDATE", "version4_update")]
        [InlineData("MAX_2D", "max_2d")]
        [InlineData("CALCULATE_FINAL_GROSS_MARGIN", "calculate_final_gross_margin")]
        [InlineData("FETCH_USER_ACCOUNT_PREFERENCES", "fetch_user_account_preferences")]
        [InlineData("IS_AUTHENTICATION_TOKEN_EXPIRED", "is_authentication_token_expired")]
        [InlineData("CONVERT_CELSIUS_TO_FAHRENHEIT", "convert_celsius_to_fahrenheit")]
        [InlineData("MAXIMUM_ALLOWED_LOGIN_ATTEMPTS", "maximum_allowed_login_attempts")]

        public void TestFromMarcoToSnakeCaseConversion(string pascalCase, string snakeCase)
        {
            var result = pascalCase.ToSnakeCase();
            Assert.Equal(snakeCase, result);
        }
    }
}
