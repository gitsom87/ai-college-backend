using Microsoft.AspNetCore.Mvc;
using ai_college_backend.Models;
using ai_college_backend.Services;

namespace ai_college_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictController : ControllerBase
    {
        private readonly MLService _mlService;

        public PredictController(MLService mlService)
        {
            _mlService = mlService;
        }

        [HttpPost]
        public async Task<IActionResult> Predict(PredictionRequest request)
        {
            var result = await _mlService.GetPrediction(request);

            if (result == null)
                return StatusCode(500, "ML service error");

            return Ok(result);
        }
    }
}