using Framework.APIs.BaseApi;
using Framework.Browser;

namespace Framework.APIs.ReportingPortalApi
{
    public class RPApiClient : BaseApiClient
    {
        public RPApiClient() : base(SettingsManager.ApiHost) { }
    }
}
