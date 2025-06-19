using Aquality.Selenium.Browsers;
using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.CustomWrappers;
using Framework.PageObjects;
using Tests.Bases;

namespace Tests
{
    public class Tests : BaseTest
    {
        [Test]
        public void Test1()
        {
            var homePageObject = new HomePageObject();

            CustomAsserts.That(homePageObject.State.WaitForDisplayed(), "Главная страница отображена");

            var token = RPApiExec.GetToken().Content.ToString();

            //Убрать в менеджер кукисов
            var cookie = new OpenQA.Selenium.Cookie(
                name: "token",               
                value: token,  
                domain: "localhost",             
                path: "/",                        
                expiry: DateTime.Now.AddDays(1)  
            );

            AqualityServices.Browser.Driver.Manage().Cookies.AddCookie(cookie);
            BrowserHandler.RefreshPage();

            //Убрать в ТД номер варианта
            CustomAsserts.That(homePageObject.GetVariantNum().Equals("2"), "Номер в футере соответствует номеру варианта");
        }
    }
}