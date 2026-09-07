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
    public class CamelCaseNamingConventionTests
    {

        [Theory]
        [InlineData(["camelCase", "camel", "Case"])]
        [InlineData(["firstName", "first", "Name"])]
        [InlineData(["userId", "user", "Id"])]
        [InlineData(["isStringValid", "is", "String", "Valid"])]
        [InlineData(["parseJsonData", "parse", "Json", "Data"])]
        [InlineData(["totalAmount", "total", "Amount"])]
        [InlineData(["iPhone", "i", "Phone"])]
        [InlineData(["item3Count", "item", "3", "Count"])]
        [InlineData(["user2Name", "user", "2", "Name"])]
        [InlineData(["version4Update", "version", "4", "Update"])]
        [InlineData(["max2D", "max", "2", "D"])]
        [InlineData(["calculateFinalGrossMargin", "calculate", "Final", "Gross", "Margin"])]
        [InlineData(["fetchUserAccountPreferences", "fetch", "User", "Account", "Preferences"])]
        [InlineData(["isAuthenticationTokenExpired", "is", "Authentication", "Token", "Expired"])]
        [InlineData(["convertCelsiusToFahrenheit", "convert", "Celsius", "To", "Fahrenheit"])]
        [InlineData(["maximumAllowedLoginAttempts", "maximum", "Allowed", "Login", "Attempts"])]
        public void TestSuccessfullCamelCasePartsTest(string sample, params string[] parts)
        {
            (var validationPatter, var partsPattern) = StringExtensions.NAME_CONVENSION_PATTERNS[NamingConvention.CamelCase];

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
        [InlineData("UserProfile")]
        [InlineData("InvoiceItem")]
        [InlineData("CustomerSupportTicket")]
        [InlineData("user_id")]
        [InlineData("created_at")]
        [InlineData("is_logged_in")]
        public void TestFailedCamelCaseTest(string sample)
        {
            (var pattern, _) = StringExtensions
                .NAME_CONVENSION_PATTERNS[NamingConvention.CamelCase];
            Regex regex = new(pattern);
            Match match = regex.Match(sample);
            Assert.False(match.Success);
        }
    }
}
