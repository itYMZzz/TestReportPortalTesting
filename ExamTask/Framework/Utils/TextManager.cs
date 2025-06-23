using System.Text.RegularExpressions;

namespace Framework.Utils
{
    public static class TextManager
    {
        private static Random Random = new Random();

        private const string Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

        public static string RandomString(int length = 10)
        {
            return new string(Enumerable.Range(0, length).Select(_ => RandomChar(Chars)).ToArray());
        }

        public static char RandomChar(string chars)
        {
            return chars[Random.Next(chars.Length)];
        }

        public static string ExtractVersionNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var match = Regex.Match(input, @"(?i)version:\s*(\d+(\.\d+)*)");

            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
