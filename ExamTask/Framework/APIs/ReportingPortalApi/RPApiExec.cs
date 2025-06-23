using Aquality.Selenium.Browsers;
using Framework.Constants;
using Framework.Models;
using NUnit.Framework.Internal;
using RestSharp;
using System.Globalization;
using System.Reflection;
using static ICSharpCode.SharpZipLib.Zip.FastZip;

namespace Framework.APIs.ReportingPortalApi
{
    public class RPApiExec
    {
        public static RestResponse GetToken(RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { "variant", "2" }
            };

            var response = client.Post(RPApiEndpoints.GetTokenEndpoint, queryParams);

            return response;
        }

        public static RestResponse GetTestsJsonByProjectId(int projectId, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { "projectId", projectId.ToString() }
            };

            var response = client.Post(RPApiEndpoints.GetTestsJsonEndpoint, queryParams);

            return response;
        }

        public static RestResponse PostTestRecordWithLogAndAttachments(TestModel testModel, string logContent, byte[] screenshotBytes, RPApiClient? client = null)
        {
            var testResponse = AddTest(testModel, client);
            testModel.Id = int.Parse(testResponse.Content!);

            AddTestLog(testModel.Id, logContent, isException: false, client);
            Console.WriteLine(AddTestAttachment(testModel.Id, screenshotBytes, "image/png", client).Content);

            return testResponse;
        }

        public static RestResponse AddTestLog(int testId, string content, bool isException, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var body = new Dictionary<string, string?>
            {
                { "testId", testId.ToString() },
                { "content", content },
                { "isException", isException.ToString() }
            };

            return client.Post("/test/put/log", bodyParams: body);
        }

        public static RestResponse AddTestAttachment(int testId, byte[] contentBytes, string contentType, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string, string>
            {
                { "testId", testId.ToString() }
            };

            var jsonBody = new
            {
                content = Convert.ToBase64String(contentBytes),
                contentType
            };

            return client.Post("/test/put/attachment", queryParams: queryParams, jsonBody: jsonBody);
        }

        public static RestResponse AddTest(TestModel testModel, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { "SID", testModel.Sid },
                { "projectName", testModel.ProjectName },
                { "testName", testModel.Name },
                { "methodName", testModel.Method },
                { "startTime", testModel.StartTime.ToString("yyyy/MM/dd H:mm:ss", CultureInfo.InvariantCulture) },
                { "env", testModel.Env },
                { "browser", testModel.Browser }
            };

            var response = client.Post("/test/put", queryParams);

            return response;
        }
    }
}
