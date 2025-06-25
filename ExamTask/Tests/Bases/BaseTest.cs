using Framework.Browser;
using Framework.Utils;

namespace Tests.Bases
{
    public class BaseTest
    {
        protected string Sid;
        protected DateTime StartTime;
        protected string AuthUrl;

        [SetUp]
        public void Setup()
        {
            StartTime = DateTime.Now;
            Sid = DateTime.Now.Ticks.ToString();

            AuthUrl = AuthUtil.BuildAuthenticatedUrl(
                SettingsManager.BaseUrl,
                TestDataReader.GetTestData().UserCredentials.Login,
                TestDataReader.GetTestData().UserCredentials.Password);
        }

        [TearDown]
        public void Teardown()
        {
            RestApiClientUtil.Dispose();
            BrowserHandler.Quit();
        }
    }
}
