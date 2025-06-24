using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Configurations;

namespace Framework.Browser
{
    public static class SettingsManager
    {
        private static ISettingsFile Settings => AqualityServices.Get<ISettingsFile>();
        public static string BaseUrl => Settings.GetValue<string>("homePageUrl");
        public static string ApiHost => Settings.GetValue<string>("apiClient");
        public static string BrowserName => Settings.GetValue<string>("browserName");
    }
}
