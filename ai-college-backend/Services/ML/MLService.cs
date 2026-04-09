using System.Net.Http.Json;
using ai_college_backend.Models.ML;
using ai_college_backend.Services.Interfaces;

namespace ai_college_backend.Services.ML
{
    public class MLService : IMLService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<MLService> _logger;

        public MLService(
            HttpClient httpClient,
            IConfiguration config,
            ILogger<MLService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<PredictionResponse?> GetPrediction(PredictionRequest request)
        {
            try
            {
                var mlUrl = _config["ML_SERVICE_URL"];

                if (string.IsNullOrEmpty(mlUrl))
                {
                    _logger.LogError("ML_SERVICE_URL is not configured");
                    return null;
                }

                var response = await _httpClient.PostAsJsonAsync(
                    $"{mlUrl}/predict", request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("ML API failed with status: {StatusCode}", response.StatusCode);
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<PredictionResponse>();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling ML service");
                return null;
            }
        }
    }
}