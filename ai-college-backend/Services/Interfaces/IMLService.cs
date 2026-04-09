using ai_college_backend.Models.ML;

namespace ai_college_backend.Services.Interfaces
{
    public interface IMLService
    {
        Task<PredictionResponse?> GetPrediction(PredictionRequest request);
    }
}
