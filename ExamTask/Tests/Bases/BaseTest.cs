using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.Utils;

namespace Tests.Bases
{
    public class BaseTest
    {
        protected RPApiClient ApiClient;
        protected string Sid;
        protected string StartTime;

        [SetUp]
        public void Setup()
        {
            //Переделать путь и очистку вынести отдельно в логгер как настрйоку
            //var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log", "log.log");
            //if (File.Exists(logPath))
            //{
            //    File.Delete(logPath);
            //}
            //Убрать username и password в переменные окружения, реализовать сборку ссылки отдельным методом
            string username = Environment.GetEnvironmentVariable("RP_LOGIN");
            string password = Environment.GetEnvironmentVariable("RP_PASSWORD");
            string url = "http://localhost:8081/web/";

            Uri uri = new Uri(url);
            string authUrl = $"http://{username}:{password}@{uri.Host}:{uri.Port}{uri.PathAndQuery}";

            BrowserHandler.GoToUrl(authUrl);

            ApiClient = new();
            StartTime = DateTime.Now.ToString();
            Sid = DateTime.Now.Ticks.ToString();

        }

        [TearDown]
        public void Teardown()
        {
            ApiClient.Dispose();
            BrowserHandler.Quit();
        }
    }
}
