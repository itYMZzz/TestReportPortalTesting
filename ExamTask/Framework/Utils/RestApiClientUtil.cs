using Framework.Browser;
using Framework.CustomWrappers;
using RestSharp;

namespace Framework.Utils
{
    public static class RestApiClientUtil
    {
        private static RestClient? Client = new RestClient(SettingsManager.ApiHost);

        public static RestResponse Post(
            string endpoint,
            Dictionary<string, string>? queryParams = null,
            Dictionary<string, string>? bodyParams = null,
            object? jsonBody = null)
        {
            CustomLogger.Info($"Отправка POST запроса на {endpoint}");

            return ExecuteRequest(FormRequest(endpoint, Method.Post, queryParams, bodyParams, jsonBody));
        }

        private static RestResponse ExecuteRequest(RestRequest request)
        {
            CustomLogger.Info("Выполняем request");

            return Client.Execute(request);
        }

        private static RestRequest FormRequest(
            string endpoint,
            Method method,
            Dictionary<string, string>? queryParams = null,
            Dictionary<string, string>? bodyParams = null,
            object? jsonBody = null)
        {
            var request = new RestRequest(endpoint, method);

            queryParams?.ToList().ForEach(querryParam => request.AddQueryParameter(querryParam.Key, querryParam.Value));
            bodyParams?.ToList().ForEach(param => request.AddParameter(param.Key, param.Value));

            if (jsonBody is not null)
            {
                request.AddJsonBody(jsonBody);
            }
            CustomLogger.Info("Формируем request");

            return request;
        }

        public static void Dispose()
        {
            CustomLogger.Info("Выключаем Api клиент");

            Client?.Dispose();
            Client = null;
        }
    }
}
