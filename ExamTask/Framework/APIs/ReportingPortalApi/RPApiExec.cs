using Framework.Constants;
using Framework.Models;
using RestSharp;
using System.Globalization;

namespace Framework.APIs.ReportingPortalApi
{
    public static class RPApiExec
    {
        public static RestResponse GetToken(string variant, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { RPApiQuerryParamNames.Variant, variant }
            };

            var response = client.Post(RPApiEndpoints.GetToken, queryParams);

            return response;
        }

        public static RestResponse GetTestsJsonByProjectId(string projectId, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { RPApiQuerryParamNames.ProjectId, projectId }
            };

            var response = client.Post(RPApiEndpoints.GetTestsJson, queryParams);

            return response;
        }

        public static RestResponse PostTestRecordWithLogAndAttachments(TestModel testModel, string logContent, byte[] screenshotBytes, RPApiClient? client = null)
        {
            var testResponse = AddTest(testModel, client);
            testModel.Id = testResponse.Content!;

            AddTestLog(testModel.Id, logContent, isException: false, client);
            AddTestAttachment(testModel.Id, screenshotBytes, RPApiConstants.ImageContentTypeParamName, client);

            return testResponse;
        }

        public static RestResponse AddTestLog(string testId, string content, bool isException = false, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var body = new Dictionary<string, string?>
            {
                { RPApiQuerryParamNames.TestId, testId.ToString() },
                { RPApiQuerryParamNames.Content, content },
                { RPApiQuerryParamNames.IsExeption, isException.ToString() }
            };

            return client.Post(RPApiEndpoints.AddLog, bodyParams: body);
        }

        public static RestResponse AddTestAttachment(string testId, byte[] contentBytes, string contentType, RPApiClient? client = null)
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

            return client.Post(RPApiEndpoints.AddAttachment, queryParams: queryParams, jsonBody: jsonBody);
        }

        public static RestResponse AddTest(TestModel testModel, RPApiClient? client = null)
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

            return response;
        }
    }
}
