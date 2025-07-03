using System.Text;
using System.Text.Json;

namespace Timoto.Services
{
    public class HuggingFaceService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiUrl;

        public HuggingFaceService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _apiUrl = "https://LamanZaman--Timoto.hf.space/run/predict";


        }

        public async Task<string> AskAsync(string message)
        {
            var client = _httpClientFactory.CreateClient();

            var requestBody = new
            {
                message = message
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(_apiUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return $"HuggingFace API error: {responseContent}";

            using var doc = JsonDocument.Parse(responseContent);
            var reply = doc.RootElement.GetProperty("reply").GetString();

            return reply ?? "No response.";
        }
    }
}
