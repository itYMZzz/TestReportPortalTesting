using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace Framework.Browser
{
    public static class CookiesHandler
    {
        private const string TokenParamName = "token";

        public static Cookie CreateTokenCookie(string token)
        {
            return new Cookie(TokenParamName, token);
        }

        public static void AddCookie(Cookie cookie) => AqualityServices.Browser.Driver.Manage().Cookies.AddCookie(cookie);
    }
}
