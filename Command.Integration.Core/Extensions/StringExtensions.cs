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
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Command.Integration.Core.Extensions
{
    public partial class StringIdentifierValidation
    {
        public const string IDENTIFIER_PATTERN = @"^[a-zA-Z_][a-zA-Z0-9_\-]*$";

        [GeneratedRegex(IDENTIFIER_PATTERN)]
        private static partial Regex IdentifierRegex();
        public static bool IsValidIdentifier(string input)
        {
            return IdentifierRegex().IsMatch(input);
        }
    }
    public static partial class StringExtensions
    {

        public static readonly Dictionary<NamingConvention, (string, string)> NAME_CONVENSION_PATTERNS = new()
        {
                { NamingConvention.CamelCase,(@"^@?[a-z][A-Za-z0-9]*$",@"[a-z]+|[A-Z]+(?![a-z])|[A-Z][a-z]*|\d+")},
                { NamingConvention.PascalCase,(@"^@?[A-Z][a-z0-9]*([A-Z][a-z0-9]*)*$",@"[A-Z][a-z0-9]*|[A-Z]+(?![a-z])")},
                { NamingConvention.SnakeCase,(@"^@?[a-z][a-z0-9]*(_[a-z0-9]+)*$",@"[a-z0-9]+")},
                { NamingConvention.MacroCase,(@"^[A-Z][A-Z0-9]*(_[A-Z0-9]+)*$",@"[A-Z0-9]+")}
        };
        public static string Capitalize(this string text)
        {
            // change the first char to upper and leave the remaining alone;
            if(text == string.Empty)
                return string.Empty;
            if(text.Length == 1)
                return text.ToUpper();

            return text[0..1].ToUpper() + text[1..];
        }

        public static string ToLeadingLower(this string text)
        {
            // change the first char to lower and leave the remaining alone;
            if(text == string.Empty)
                return string.Empty;
            if(text.Length == 1)
                return text.ToLower();

            return text[0..0].ToLower() + text[1..];
        }

        public static string ToPascalCase(this string name)
        {
            // test name for being an identifier
            ValidateIdentifier(name);

            (var validator, _) = NAME_CONVENSION_PATTERNS[NamingConvention.PascalCase];

            var regex = new Regex(validator);

            // if identifier is pascal-case return it back
            if (regex.Match(name).Success)
            {
                return name;
            }

            // identify what convention the input name follows
            // if none of the conventions are followed exception would have been
            // raised. Therefore the out parameter is always valid
            IdentifyConvention(name, out string currentConventionBreaker);

            //breaking name into its parts and transform each part to pascal case parts
            string[] identifierParts = [ ..BreakToParts(name,currentConventionBreaker)
                .Select(part=>part.Capitalize())];

            // join parts and return
            return string.Join("", identifierParts);
        }

        public static string ToCamelCase(this string name)
        {
            // test name for being an identifier
            ValidateIdentifier(name);

            (var validator, _) = NAME_CONVENSION_PATTERNS[NamingConvention.CamelCase];

            var regex = new Regex(validator);

            // if identifier is camel-case return it back
            if (regex.Match(name).Success)
            {
                return name;
            }

            // identify what convention the input name follows
            // if none of the conventions are followed exception would have been
            // raised. Therefore the out parameter is always valid
            IdentifyConvention(name, out string currentConventionBreaker);

            //breaking name into its parts and transform each part to pascal case parts
            string[] identifierParts = [..BreakToParts(name, currentConventionBreaker)];
            string header = identifierParts[0].ToLeadingLower();
            string[] tail = (identifierParts.Length == 1) ? [] : [.. identifierParts[1..].Select(p => p.Capitalize())];
            identifierParts = [header, .. tail];

            // join parts and return
            return string.Join("", identifierParts);
        }

        public static string ToSnakeCase(this string name)
        {
            // test name for being an identifier
            ValidateIdentifier(name);

            (var validator, _) = NAME_CONVENSION_PATTERNS[NamingConvention.SnakeCase];

            var regex = new Regex(validator);

            // if identifier is snake-case return it back
            if (regex.Match(name).Success)
            {
                return name;
            }

            // identify what convention the input name follows
            // if none of the conventions are followed exception would have been
            // raised. Therefore the out parameter is always valid
            IdentifyConvention(name, out string currentConventionBreaker);

            //breaking name into its parts and transform each part to pascal case parts
            string[] identifierParts = [ ..BreakToParts(name,currentConventionBreaker)
                .Select(part=>part.ToLower())];

            // join parts and return
            return string.Join("_", identifierParts);
        }

        public static string ToMacroCase(this string name)
        {
            // test name for being an identifier
            ValidateIdentifier(name);

            (var validator, _) = NAME_CONVENSION_PATTERNS[NamingConvention.MacroCase];

            var regex = new Regex(validator);

            // if identifier is macro-case return it back
            if (regex.Match(name).Success)
            {
                return name;
            }

            // identify what convention the input name follows
            // if none of the conventions are followed exception would have been
            // raised. Therefore the out parameter is always valid
            IdentifyConvention(name, out string currentConventionBreaker);

            //breaking name into its parts and transform each part to pascal case parts
            string[] identifierParts = [ ..BreakToParts(name,currentConventionBreaker)
                .Select(part=>part.ToUpper())];

            // join parts and return
            return string.Join("_", identifierParts);
        }

        private static void ValidateIdentifier(string name)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => string.IsNullOrEmpty(name)
            //        || !StringIdentifierValidation.IsValidIdentifier(name)
            //        || name.StartsWith("_"))
            //    .Notify(ERRORS.SHOULD_BE, nameof(name),
            //        "an identifier to represent a configuration setting name.")
            //    .Throw<InvalidOperationException>();
        }

        private static IEnumerable<string> BreakToParts(string name, string breaker)
        {
            Regex regex = new(breaker);
            return regex.Matches(name).Select(match => match.Value);
        }

        private static void IdentifyConvention(string name, out string currentBreaker)
        {
            var validators = NAME_CONVENSION_PATTERNS.Values.Where(v =>
            {
                (var validator, _) = v;
                return new Regex(validator).Match(name).Success;
            });

            if(validators.Any())
            {
                currentBreaker = validators.First().Item2;
            }
            else
            {
                var supportedConventions = Enum.GetNames<NamingConvention>();
                //ErrorManagementExtension.Create()
                //    .When(() => true)
                //    .Notify(ERRORS.DOESNOT_CONTAIN,
                //        $"Supperted naming conventions: ({string.Join(",", supportedConventions)})",
                //        name)
                //    .Throw<ArgumentException>();
                currentBreaker = string.Empty;
            }
        }
    }

    public partial class StringExtensions
    {
        public static string StripMarkers(this string text)
        {
            var tiltedQuoteIndex = text.IndexOf('`');
            return (tiltedQuoteIndex > -1) ? text[..tiltedQuoteIndex] : text;
        }
    }
}
