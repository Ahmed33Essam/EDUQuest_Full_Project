using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService courseService;

        public CoursesController(ICourseService courseService)
        {
            this.courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await courseService.GetAll();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await courseService.GetById(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromForm] CourseCreateDto courseCreateDto)
        {
            var course = await courseService.Create(courseCreateDto);
            return Ok(course);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromForm] CourseUpdateDto courseUpdateDto)
        {
            if (courseUpdateDto == null)
            {
                return BadRequest("Course data is required.");
            }
            var result = await courseService.Update(courseUpdateDto);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Updated");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var result = await courseService.Delete(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Deleted");
        }
    }
}
