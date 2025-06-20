using Framework.Constants;
using RestSharp;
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

        public static RestResponse GetTestsJson(int projectId, RPApiClient? client = null)
        {
            client ??= new RPApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { "projectId", projectId.ToString() }
            };

            var response = client.Post(RPApiEndpoints.GetTestsJsonEndpoint, queryParams);

            return response;
        }
    }
}
