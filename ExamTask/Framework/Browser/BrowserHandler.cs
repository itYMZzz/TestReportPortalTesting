using Aquality.Selenium.Browsers;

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

        public static void Quit()
        {
            AqualityServices.Browser.Quit();
        }

        public static void SetWindowMaximize()
        {
            AqualityServices.Browser.Maximize();
        }

        public static void RefreshPage()
        {
            AqualityServices.Browser.Refresh();
        }

        public static void GoToPreviousPage()
        {
            AqualityServices.Browser.GoBack();
        }

        public static void PressKey(string key)
        {
            var driver = AqualityServices.Browser.Driver;
            var activeElement = driver.SwitchTo().ActiveElement();
            
            activeElement.SendKeys(key);
        }
    }
}
