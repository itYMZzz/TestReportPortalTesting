using Framework.APIs.ReportingPortalApi;
using Framework.Browser;

namespace Tests.Bases
{
    public class BaseTest
    {
        protected RPApiClient ApiClient;

        [SetUp]
        public void Setup()
        {
            //Убрать username и password в переменные окружения, реализовать сборку ссылки отдельным методом
            string username = Environment.GetEnvironmentVariable("RP_LOGIN");
            string password = Environment.GetEnvironmentVariable("RP_PASSWORD");
            string url = "http://localhost:8081/web/";

            Uri uri = new Uri(url);
            string authUrl = $"http://{username}:{password}@{uri.Host}:{uri.Port}{uri.PathAndQuery}";

            BrowserHandler.GoToUrl(authUrl);

            ApiClient = new();
        }

        [TearDown]
        public void Teardown()
        {
            ApiClient.Dispose();
            //BrowserHandler.Quit();
        }
    }
}
