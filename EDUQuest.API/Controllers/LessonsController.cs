using AutoMapper;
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
    [Authorize]
    public class LessonsController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        private readonly CourseAccessService _access;

        public LessonsController(ILessonService lessonService, CourseAccessService access)
        {
            _lessonService = lessonService ?? throw new ArgumentNullException(nameof(lessonService), "Lesson service cannot be null.");
            _access = access;
        }

        /// <summary>Lessons of a course: only for its instructor or a student who paid for it.</summary>
        [HttpGet("{courseId:int}")]
        public async Task<IActionResult> GetAllLessons(int courseId)
        {
            if (!await _access.CanReadCourseAsync(courseId))
            {
                return Forbid();
            }

            var lessons = await _lessonService.GetAllLessons(courseId);
            return Ok(lessons);
        }

        [HttpGet("lesson/{id:int}")]
        public async Task<IActionResult> GetLessonById(int id)
        {
            if (!await _access.CanReadLessonAsync(id))
            {
                return Forbid();
            }

            var lesson = await _lessonService.GetLessonById(id);
            return Ok(lesson);
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateLesson(LessonCreateDto lessonDto)
        {
            if (lessonDto == null)
            {
                return BadRequest("Lesson data cannot be null.");
            }

            if (!await _access.CanManageCourseAsync(lessonDto.CourseId))
            {
                return Forbid();
            }

            LessonDto lesson = await _lessonService.CreateLesson(lessonDto);
            return Ok(lesson);
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPut]
        public async Task<IActionResult> UpdateLesson(LessonUpdateDto lessonDto)
        {
            if (lessonDto == null)
            {
                return BadRequest("Lesson data cannot be null.");
            }

            if (!await _access.CanManageLessonAsync(lessonDto.Id))
            {
                return Forbid();
            }

            bool result = await _lessonService.UpdateLesson(lessonDto);
            if (!result)
            {
                return NotFound($"Lesson with ID {lessonDto.Id} not found.");
            }
            return Ok("Updated");
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            if (!await _access.CanManageLessonAsync(id))
            {
                return Forbid();
            }

            bool result = await _lessonService.DeleteLesson(id);
            if (!result)
            {
                return NotFound($"Lesson with ID {id} not found.");
            }
            return Ok("Deleted");
        }
    }
}
