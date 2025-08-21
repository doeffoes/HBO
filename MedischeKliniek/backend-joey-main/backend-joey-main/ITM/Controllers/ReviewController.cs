using ITM.Interfaces;
using Lionsgate_setup.src.model.Review;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITM.Controllers
{
    [Route("api/review")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewservice _reviewService;
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(IReviewservice reviewService, ILogger<ReviewController> logger)
        {
            _reviewService = reviewService;
            _logger = logger;
        }

        [Authorize(Policy = "RequirePatientRole")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateReview([FromBody] Review reviewModel)
        {
            _logger.LogInformation("CreateReview endpoint hit");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state: {ModelState}", ModelState);
                return BadRequest("Invalid model state");
            }

            var review = await _reviewService.CreateReview(reviewModel);

            if (!review)
            {
                _logger.LogWarning("Review could not be created");
                return BadRequest("Review could not be created");
            }
            return Ok(review);
        }

        [Authorize(Policy = "RequirePatientRole")]
        [HttpGet("all/{BSN}")]
        public async Task<IActionResult> GetReviews([FromRoute] int BSN)
        {
            try
            {
                if (BSN <= 0)
                {
                    return BadRequest("No BSN has been found or is invalid");
                }

                var reviews = await _reviewService.GetReviews(BSN);

                if (reviews == null || !reviews.Any())
                {
                    return NoContent();
                }

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred getting the reviews");
                return StatusCode(500, new { message = "An error occurred getting the reviews", details = ex.Message });
            }
        }

        [Authorize(Policy = "RequirePatientRole")]
        [HttpGet("medicalprofessional")]
        public async Task<IActionResult> GetMedicalProfessionals()
        {
            var medicalProfessionals = await _reviewService.GetMedicalProfessionals();

            if (medicalProfessionals == null)
            {
                return NotFound("No MedicalProfessionals have been found");
            }

            return Ok(medicalProfessionals);
        }
    }
}