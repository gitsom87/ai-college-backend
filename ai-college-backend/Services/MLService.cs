using System.Net.Http.Json;
using ai_college_backend.Models;

namespace ai_college_backend.Services
{
    public class MLService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public MLService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<PredictionResponse?> GetPrediction(PredictionRequest request)
        {
            var mlUrl = _config["ML_SERVICE_URL"];

            var response = await _httpClient.PostAsJsonAsync(
                $"{mlUrl}/predict", request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<PredictionResponse>();
        }
    }
}