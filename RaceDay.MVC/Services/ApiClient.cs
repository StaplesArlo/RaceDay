using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace RaceDay.MVC.Services
{
    public class ApiClient(HttpClient http)
    {
        private readonly HttpClient _http = http;

        //======== GET REQUEST ========//
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _http.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                return default;
            }
            catch
            {
                return default;
            }
        }
        //======== POST REQUEST ========//
        public async Task<HttpResponseMessage> PostAsync<T>(string endpoint, T data)
        {
            return await _http.PostAsJsonAsync(endpoint, data);
        }
        //======== PUT REQUEST ========//
        public async Task<HttpResponseMessage> PutAsync<T>(string endpoint, T data)
        {
            return await _http.PutAsJsonAsync(endpoint, data);
        }
        //======== DELETE REQUEST ========//
        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return await _http.DeleteAsync(endpoint);
        }
        //======== POST FILE ========//
        public async Task<HttpResponseMessage> PostFileAsync(string endpoint, IFormFile file)
        {
            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();

            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            // The API expects the file parameter to be named "file"
            content.Add(fileContent, "file", file.FileName);

            return await _http.PostAsync(endpoint, content);
        }
        //======== HELPER: Deserialize JSON (ignoring casing differences) ========//
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };
    }
}