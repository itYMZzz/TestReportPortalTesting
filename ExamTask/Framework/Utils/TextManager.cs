using System.Text.RegularExpressions;

namespace Framework.Utils
{
    public static class TextManager
    {
        public static string ExtractVersionNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var match = Regex.Match(input, @"(?i)version:\s*(\d+(\.\d+)*)");

            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
