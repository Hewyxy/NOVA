using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace NOVA.Desktop.Services
{
    public class NovaApiClient
    {
        private readonly HttpClient _httpClient;

        public NovaApiClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://127.0.0.1:8000/")
            };
        }
        private class ChatRequest
        {
            public string Message { get; set; } = string.Empty;
        }

        private class ChatResponse
        {
            public string Response { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public async Task<string> CheckHealthAsync()
        {
            var response =
                await _httpClient.GetFromJsonAsync<HealthResponse>("health");

            return response?.Status ?? "Unknown";
        }
        public async Task<string> SendMessageAsync(string message)
        {
            var request = new ChatRequest
            {
                Message = message
            };

            var response = await _httpClient.PostAsJsonAsync("chat", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ChatResponse>();

            return result?.Response ?? "No response received";
        }
        private class HealthResponse
        {
            public string Status { get; set; } = string.Empty;
        }
    }
}