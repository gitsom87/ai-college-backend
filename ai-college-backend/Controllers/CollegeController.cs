using Microsoft.AspNetCore.Mvc;
using ai_college_backend.Services.Interfaces;
using ai_college_backend.Models.College;

namespace ai_college_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CollegeController : ControllerBase
    {
        private readonly IRankService _rankService;
        private readonly ILogger<CollegeController> _logger;

        public CollegeController(IRankService rankService, ILogger<CollegeController> logger)
        {
            _rankService = rankService;
            _logger = logger;
        }

        /// <summary>
        /// Get Year-wise, Quota-wise, Category-wise Min & Max Rank
        /// </summary>
        /// <param name="college">College Code (e.g., 901632)</param>
        /// <returns>List of rank summary</returns>
        [HttpGet("ranks")]
        public async Task<IActionResult> GetRanks([FromQuery] string college)
        {
            if (string.IsNullOrWhiteSpace(college))
                return BadRequest("College is required");

            try
            {
                var data = await _rankService.GetCollegeRanks(college);

                if (data == null || data.Count == 0)
                {
                    _logger.LogWarning("No data found for College: {College}", college);
                    return NotFound("No data found");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching ranks for College: {College}", college);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}