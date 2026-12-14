using EDUQuest.API.Services;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;
        private readonly CourseAccessService _access;

        public RatingsController(IRatingService ratingService, CourseAccessService access)
        {
            _ratingService = ratingService;
            _access = access;
        }

        // Ratings are shown on the public course page.
        [AllowAnonymous]
        [HttpGet("{courseId:int}")]
        public async Task<IActionResult> GetRatingsByCourseId(int courseId)
        {
            var ratings = await _ratingService.GetRatingsByCourseId(courseId);
            return Ok(ratings);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddRating(RatingCreateDto ratingDto)
        {
            if (ratingDto == null)
                return BadRequest("Rating data is required.");

            var studentId = _access.UserId;
            if (studentId is null)
                return Unauthorized();

            // Only a student who paid for the course can rate it.
            if (!await _access.CanReadCourseAsync(ratingDto.CourseId))
                return Forbid();

            // The rating always belongs to the caller, whatever id the request carries.
            ratingDto.StudentId = studentId.Value;

            var createdRating = await _ratingService.AddRating(ratingDto);
            return Ok(createdRating);
        }
    }
}
