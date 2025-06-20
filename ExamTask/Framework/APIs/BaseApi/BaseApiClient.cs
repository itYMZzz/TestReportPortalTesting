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
            
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;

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

            if (queryParams != null)
            {
                foreach (var param in queryParams)
                {
                    request.AddQueryParameter(param.Key, param.Value);
                }
            }

            if(bodyParams != null)
            {
                foreach (var param in bodyParams)
                {
                    request.AddParameter(param.Key, param.Value);
                }
            }

            if (jsonBody != null)
            {
                request.AddJsonBody(jsonBody);
            }

            return request;
        }

        public void Dispose()
        {
            CustomLogger.Info("Выключаем Api клиент");

            Client?.Dispose();
        }
    }
}
