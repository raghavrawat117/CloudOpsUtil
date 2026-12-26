using System.Text.RegularExpressions;

namespace JsonParserListMakerByQueryConsoleApp
{
    public static class StringExtensions
    {
        public static string ToSingleLine(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Replaces any newline (\r or \n) along with surrounding indentation whitespace with a single space
            return Regex.Replace(input, @"\s*\r?\n\s*", " ").Trim();
        }
    }
}