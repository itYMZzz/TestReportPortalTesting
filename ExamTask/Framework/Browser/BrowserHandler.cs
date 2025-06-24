using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace Framework.Browser
{
    public class BrowserHandler
    {
        public static void GoToUrl(string url)
        {
            AqualityServices.Browser.GoTo(url);

            if (SettingsManager.BrowserName.Equals("firefox"))
            {
                SetWindowMaximize();
            }
        }

        public static void Quit() => AqualityServices.Browser.Quit();

        public static void SetWindowMaximize() => AqualityServices.Browser.Maximize();

        public static void RefreshPage() => AqualityServices.Browser.Refresh();

        public static void GoToPreviousPage() => AqualityServices.Browser.GoBack();

        public static Screenshot GetPageScreenshot () => AqualityServices.Browser.Driver.GetScreenshot();
    }
}
