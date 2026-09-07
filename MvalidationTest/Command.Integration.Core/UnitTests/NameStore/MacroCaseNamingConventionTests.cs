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
    public class MacroCaseNamingConventionTests
    {

        [Theory]
        [InlineData(["CAMEL_CASE", "CAMEL", "CASE"])]
        [InlineData(["FIRST_NAME", "FIRST", "NAME"])]
        [InlineData(["USER_ID", "USER", "ID"])]
        [InlineData(["IS_STRING_VALID", "IS", "STRING", "VALID"])]
        [InlineData(["PARSE_JSON_DATA", "PARSE", "JSON", "DATA"])]
        [InlineData(["TOTAL_AMOUNT", "TOTAL", "AMOUNT"])]
        [InlineData(["I_PHONE", "I", "PHONE"])]
        [InlineData(["ITEM3_COUNT", "ITEM3", "COUNT"])]
        [InlineData(["USER_2_NAME", "USER", "2", "NAME"])]
        [InlineData(["VERSION4_UPDATE", "VERSION4", "UPDATE"])]
        [InlineData(["MAX_2D", "MAX", "2D"])]
        [InlineData(["CALCULATE_FINAL_GROSS_MARGIN", "CALCULATE", "FINAL", "GROSS", "MARGIN"])]
        [InlineData(["FETCH_USER_ACCOUNT_PREFERENCES", "FETCH", "USER", "ACCOUNT", "PREFERENCES"])]
        [InlineData(["IS_AUTHENTICATION_TOKEN_EXPIRED", "IS", "AUTHENTICATION", "TOKEN", "EXPIRED"])]
        [InlineData(["CONVERT_CELSIUS_TO_FAHRENHEIT", "CONVERT", "CELSIUS", "TO", "FAHRENHEIT"])]
        [InlineData(["MAXIMUM_ALLOWED_LOGIN_ATTEMPTS", "MAXIMUM", "ALLOWED", "LOGIN", "ATTEMPTS"])]
        public void TestSuccessfullPascalCasePartsTest(string sample, params string[] parts)
        {
            (var validationPatter, var partsPattern) = StringExtensions
                .NAME_CONVENSION_PATTERNS[NamingConvention.MacroCase];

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
        public void TestFailedPascalCaseTest(string sample)
        {
            (var pattern, _) = StringExtensions
                .NAME_CONVENSION_PATTERNS[NamingConvention.MacroCase];
            Regex regex = new(pattern);
            Match match = regex.Match(sample);
            Assert.False(match.Success);
        }
    }
}
