using Framework.CustomWrappers;
using Framework.Interfaces;
using RestSharp;

namespace Framework.APIs.BaseApi
{
    public abstract class BaseApiClient : IApiClient
    {
        public RestClient Client { get; }

        protected BaseApiClient(string baseUrl)
        {
            CustomLogger.Info($"Создаем REST client на {baseUrl}");

            Client = new RestClient(baseUrl);
        }

        public RestResponse Post(
            string endpoint, 
            Dictionary<string, string>? queryParams = null, 
            Dictionary<string, string>? bodyParams = null,
            object? jsonBody = null)
        {
            CustomLogger.Info($"Отправка POST запроса на {endpoint}");

            return ExecuteRequest(FormRequest(endpoint, Method.Post, queryParams, bodyParams, jsonBody));
        }

        private RestResponse ExecuteRequest(RestRequest request)
        {
            CustomLogger.Info($"Выполняем request");

            return Client.Execute(request);
        }

        private RestRequest FormRequest(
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

        public void Dispose()
        {
            CustomLogger.Info("Выключаем Api клиент");

            Client?.Dispose();
        }
    }
}
