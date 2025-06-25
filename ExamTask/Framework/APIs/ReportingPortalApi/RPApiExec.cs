using Framework.Constants;
using Framework.Models;
using Framework.Utils;
using System.Globalization;
using System.Text.Json;

namespace Framework.APIs.ReportingPortalApi
{
    public static class RPApiExec
    {
        public static string GetToken(string variant, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { RPApiQuerryParamNames.Variant, variant }
            };

            var response = client.Post(RPApiEndpoints.GetToken, queryParams);

            return response.Content.ToString();
        }

        public static List<TestModel> GetTestsByProjectId(string projectId, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { RPApiQuerryParamNames.ProjectId, projectId }
            };

            var response = client.Post(RPApiEndpoints.GetTestsJson, queryParams);

            return JsonSerializer.Deserialize<List<TestModel>>(response.Content, JsonOptionsFactory.CreateDefaultOptions());
        }

        public static string PostTestRecordWithLogAndAttachments(TestModel testModel, string logContent, byte[] screenshotBytes, string imageType, RPApiClient? client = null)
        {
            var testResponse = AddTest(testModel, client);
            testModel.Id = testResponse;

            AddTestLog(testModel.Id, logContent, isException: false, client);
            AddTestAttachment(testModel.Id, screenshotBytes, imageType, client);

            return testResponse;
        }

        public static string AddTestLog(string testId, string content, bool isException = false, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var body = new Dictionary<string, string?>
            {
                { RPApiQuerryParamNames.TestId, testId.ToString() },
                { RPApiQuerryParamNames.Content, content },
                { RPApiQuerryParamNames.IsExeption, isException.ToString() }
            };

            return client.Post(RPApiEndpoints.AddLog, bodyParams: body).Content;
        }

        public static string AddTestAttachment(string testId, byte[] contentBytes, string contentType, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string, string>
            {
                { RPApiQuerryParamNames.TestId, testId.ToString() }
            };

            var jsonBody = new
            {
                content = Convert.ToBase64String(contentBytes),
                contentType
            };

            return client.Post(RPApiEndpoints.AddAttachment, queryParams: queryParams, jsonBody: jsonBody).Content;
        }

        public static string AddTest(TestModel testModel, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string, string?>
            {
                { RPApiQuerryParamNames.Sid, testModel.Sid },
                { RPApiQuerryParamNames.ProjectName, testModel.ProjectName },
                { RPApiQuerryParamNames.TestName, testModel.Name },
                { RPApiQuerryParamNames.MethodName, testModel.Method },
                { RPApiQuerryParamNames.StartTime, testModel.StartTime.ToString(RPApiConstants.DateTimeFormatQuerryParamName, CultureInfo.InvariantCulture) },
                { RPApiQuerryParamNames.Env, testModel.Env },
                { RPApiQuerryParamNames.Browser, testModel.Browser }
            };

            var response = client.Post(RPApiEndpoints.AddTest, queryParams);

            return response.Content;
        }
    }
}
