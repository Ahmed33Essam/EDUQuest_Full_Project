using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;
        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet("{courseId}")]
        public async Task<IActionResult> GetRatingsByCourseId(int courseId)
        {
            var ratings = await _ratingService.GetRatingsByCourseId(courseId);
            return Ok(ratings);
        }

        [HttpPost]
        public async Task<IActionResult> AddRating(RatingCreateDto ratingDto)
        {
            try
            {
                if (ratingDto == null)
                    return BadRequest("Rating data is required.");

                var createdRating = await _ratingService.AddRating(ratingDto);
                return Ok(createdRating);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message,
                    stack = ex.StackTrace
                });
            }
        }





    }
}
