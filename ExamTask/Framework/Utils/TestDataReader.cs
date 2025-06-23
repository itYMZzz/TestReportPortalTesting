using Framework.CustomWrappers;
using Framework.Models;
using System.Text.Json;

namespace Framework.Utils
{
    public class TestDataReader
    {
        private const string DataFolder = "Data";
        private const string TestDataFile = "TestData.json";
        //private const string UserNameVariable = "YANDEX_LOGIN";
        //private const string UserPasswordVariable = "YANDEX_PASSWORD";
        //private const string UserPersonalTokenVariable = "YANDEX_PRESONAL_TOKEN";

        private static string TestDataPath = PathManager.GetFullPath(TestDataFile, [DataFolder]);
        private static TestDataModel? CurrentTestData;

        public static TestDataModel? LoadTestData()
        {
            try
            {
                if (string.IsNullOrEmpty(TestDataPath))
                {
                    CustomLogger.Error($"Путь к тестовым данным {TestDataPath} не найден");
                    throw new Exception($"Путь к тестовым данным {TestDataPath} не найден");
                }

                if (CurrentTestData == null)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var jsonContent = File.ReadAllText(TestDataPath);
                    CurrentTestData = JsonSerializer.Deserialize<TestDataModel>(jsonContent, options);

                    //if (string.IsNullOrEmpty(CurrentTestData.UserCredentials.Login))
                    //{
                    //    CurrentTestData.UserCredentials.Login = Environment.GetEnvironmentVariable(UserNameVariable);
                    //}
                    //if (string.IsNullOrEmpty(CurrentTestData.UserCredentials.Password))
                    //{
                    //    CurrentTestData.UserCredentials.Password = Environment.GetEnvironmentVariable(UserPasswordVariable);
                    //}
                    //if (string.IsNullOrEmpty(CurrentTestData.UserCredentials.PersonalToken))
                    //{
                    //    CurrentTestData.UserCredentials.PersonalToken = Environment.GetEnvironmentVariable(UserPersonalTokenVariable);
                    //}
                }

                return CurrentTestData;
            }
            catch (Exception ex)
            {
                CustomLogger.Error($"Ошибка : {ex.Message}");
                throw new Exception($"Ошибка : {ex.Message}");
            }
        }
    }
}
