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

        public async Task<string> CheckHealthAsync()
        {
            var response =
                await _httpClient.GetFromJsonAsync<HealthResponse>("health");

            return response?.Status ?? "Unknown";
        }

        private class HealthResponse
        {
            public string Status { get; set; } = string.Empty;
        }
    }
}