using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.Utils;

namespace Tests.Bases
{
    public class BaseTest
    {
        protected RPApiClient ApiClient;
        protected string Sid;
        protected DateTime StartTime;

        [SetUp]
        public void Setup()
        {
            StartTime = DateTime.Now;
            Sid = DateTime.Now.Ticks.ToString();
            ApiClient = new();

            var authUrl = AuthUtil.BuildAuthenticatedUrl(
                SettingsManager.BaseUrl,
                TestDataReader.LoadTestData().UserCredentials.Login,
                TestDataReader.LoadTestData().UserCredentials.Password);

            BrowserHandler.GoToUrl(authUrl);
        }

        [TearDown]
        public void Teardown()
        {
            ApiClient.Dispose();
            BrowserHandler.Quit();
        }
    }
}
