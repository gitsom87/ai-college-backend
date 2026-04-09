using Microsoft.AspNetCore.Mvc;
using ai_college_backend.Services.Interfaces;
using ai_college_backend.Models.ML;

namespace ai_college_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictController : ControllerBase
    {
        private readonly IMLService _mlService;
        private readonly ILogger<PredictController> _logger;

        public PredictController(IMLService mlService, ILogger<PredictController> logger)
        {
            _mlService = mlService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Predict([FromBody] PredictionRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request");

            try
            {
                var result = await _mlService.GetPrediction(request);

                if (result == null)
                {
                    _logger.LogError("ML service returned null response");
                    return StatusCode(500, "ML service error");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Predict API");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}