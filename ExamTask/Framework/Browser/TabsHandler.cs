using Aquality.Selenium.Browsers;

namespace Framework.Browser
{
    public class TabsHandler
    {
        public static void SwitchToLastTab() => AqualityServices.Browser.Tabs().SwitchToLast();

        public static void CloseTab() => AqualityServices.Browser.Tabs().Close();
    }
}
