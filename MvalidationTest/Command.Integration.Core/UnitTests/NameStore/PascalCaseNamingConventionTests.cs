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
    public class PascalCaseNamingConventionTests
    {

        [Theory]
        [InlineData(["MValidationTest","M", "Validation","Test"])]
        [InlineData(["CamelCase", "Camel", "Case"])]
        [InlineData(["FirstName", "First", "Name"])]
        [InlineData(["UserId", "User", "Id"])]
        [InlineData(["IsStringValid", "Is", "String", "Valid"])]
        [InlineData(["ParseJsonData", "Parse", "Json", "Data"])]
        [InlineData(["TotalAmount", "Total", "Amount"])]
        [InlineData(["IPhone", "I", "Phone"])]
        [InlineData(["Item3Count", "Item3", "Count"])]
        [InlineData(["User2Name", "User2", "Name"])]
        [InlineData(["Version4Update", "Version4", "Update"])]
        [InlineData(["Max2D", "Max2", "D"])]
        [InlineData(["CalculateFinalGrossMargin", "Calculate", "Final", "Gross", "Margin"])]
        [InlineData(["FetchUserAccountPreferences", "Fetch", "User", "Account", "Preferences"])]
        [InlineData(["IsAuthenticationTokenExpired", "Is", "Authentication", "Token", "Expired"])]
        [InlineData(["ConvertCelsiusToFahrenheit", "Convert", "Celsius", "To", "Fahrenheit"])]
        [InlineData(["MaximumAllowedLoginAttempts", "Maximum", "Allowed", "Login", "Attempts"])]
        public void TestSuccessfullPascalCasePartsTest(string sample, params string[] parts)
        {
            (var validationPatter, var partsPattern) = StringExtensions.NAME_CONVENSION_PATTERNS[NamingConvention.PascalCase];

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
        [InlineData("invoiceItem")]
        [InlineData("customerSupportTicket")]
        [InlineData("user_id")]
        [InlineData("created_at")]
        [InlineData("is_logged_in")]
        public void TestFailedPascalCaseTest(string sample)
        {
            (var pattern, _) = StringExtensions
                .NAME_CONVENSION_PATTERNS[NamingConvention.PascalCase];
            Regex regex = new(pattern);
            Match match = regex.Match(sample);
            Assert.False(match.Success);
        }
    }
}
