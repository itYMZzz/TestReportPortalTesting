namespace Framework.Utils
{
    public static class AuthUtil
    {
        public static string BuildAuthenticatedUrl(string baseUrl, string username, string password)
        {
            var uri = new Uri(baseUrl);

            var builder = new UriBuilder(uri)
            {
                UserName = username,
                Password = password
            };

            return builder.Uri.ToString();
        }
    }
}
