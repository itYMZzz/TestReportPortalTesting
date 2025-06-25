using Framework.Constants;
using Framework.Models;
using Framework.Utils;
using System.Globalization;
using System.Text.Json;

namespace Framework.APIs.ReportingPortalApi
{
    public static class RPApiExec
    {
        private const string DateTimeFormatQuerryParamName = "yyyy/MM/dd H:mm:ss";

        public static string GetToken(string variant)
        {
            var queryParams = new Dictionary<string?, string?>
            {
                { RPApiQuerryParamNames.Variant, variant }
            };

            var response = RestApiClientUtil.Post(RPApiEndpoints.GetToken, queryParams);

            return response.Content.ToString();
        }

        public static List<TestModel> GetTestsByProjectId(string projectId)
        {
            var queryParams = new Dictionary<string?, string?>
            {
                { RPApiQuerryParamNames.ProjectId, projectId }
            };

            var response = RestApiClientUtil.Post(RPApiEndpoints.GetTestsJson, queryParams);

            return JsonSerializer.Deserialize<List<TestModel>>(response.Content, JsonOptionsFactory.CreateDefaultOptions());
        }

        public static string PostTestRecordWithLogAndAttachments(TestModel testModel, string logContent, byte[] screenshotBytes, string imageType)
        {
            var testResponse = AddTest(testModel);
            testModel.Id = testResponse;

            AddTestLog(testModel.Id, logContent);
            AddTestAttachment(testModel.Id, screenshotBytes, imageType);

            return testResponse;
        }

        public static string AddTestLog(string testId, string content, bool isException = false)
        {
            var body = new Dictionary<string, string?>
            {
                { RPApiQuerryParamNames.TestId, testId.ToString() },
                { RPApiQuerryParamNames.Content, content },
                { RPApiQuerryParamNames.IsExeption, isException.ToString() }
            };

            return RestApiClientUtil.Post(RPApiEndpoints.AddLog, bodyParams: body).Content;
        }

        public static string AddTestAttachment(string testId, byte[] contentBytes, string contentType)
        {
            var queryParams = new Dictionary<string, string>
            {
                { RPApiQuerryParamNames.TestId, testId.ToString() }
            };

            var jsonBody = new
            {
                content = Convert.ToBase64String(contentBytes),
                contentType
            };

            return RestApiClientUtil.Post(RPApiEndpoints.AddAttachment, queryParams: queryParams, jsonBody: jsonBody).Content;
        }

        public static string AddTest(TestModel testModel)
        {
            var queryParams = new Dictionary<string, string?>
            {
                { RPApiQuerryParamNames.Sid, testModel.Sid },
                { RPApiQuerryParamNames.ProjectName, testModel.ProjectName },
                { RPApiQuerryParamNames.TestName, testModel.Name },
                { RPApiQuerryParamNames.MethodName, testModel.Method },
                { RPApiQuerryParamNames.StartTime, testModel.StartTime.ToString(DateTimeFormatQuerryParamName, CultureInfo.InvariantCulture) },
                { RPApiQuerryParamNames.Env, testModel.Env },
                { RPApiQuerryParamNames.Browser, testModel.Browser }
            };

            var response = RestApiClientUtil.Post(RPApiEndpoints.AddTest, queryParams);

            return response.Content;
        }
    }
}
