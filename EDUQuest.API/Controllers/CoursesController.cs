using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService courseService;
        private readonly CourseAccessService access;

        public CoursesController(ICourseService courseService, CourseAccessService access)
        {
            this.courseService = courseService;
            this.access = access;
        }

        // The catalogue is public: anybody can browse courses and open a course page.
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await courseService.GetAll();
            return Ok(courses);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await courseService.FindById(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}/image")]
        public async Task<IActionResult> GetCourseImage(int id)
        {
            var image = await courseService.GetCourseImageAsync(id);
            if (image is null)
            {
                return NotFound();
            }
            return File(image.Value.FileBytes, image.Value.ContentType);
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromForm] CourseCreateDto courseCreateDto)
        {
            // An instructor creates courses for themselves; only an admin may create one for somebody else.
            if (!access.IsAdmin)
            {
                courseCreateDto.InstructorId = access.UserId ?? 0;
            }

            var course = await courseService.Create(courseCreateDto);
            return Ok(course);
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromForm] CourseUpdateDto courseUpdateDto)
        {
            if (courseUpdateDto == null)
            {
                return BadRequest("Course data is required.");
            }

            if (!await access.CanManageCourseAsync(courseUpdateDto.Id))
            {
                return Forbid();
            }

            var result = await courseService.Update(courseUpdateDto);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Updated");
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (!await access.CanManageCourseAsync(id))
            {
                return Forbid();
            }

            var result = await courseService.Delete(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Deleted");
        }
    }
}
