using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        public LessonsController(ILessonService lessonService, IMapper mapper)
        {
            _lessonService = lessonService ?? throw new ArgumentNullException(nameof(lessonService), "Lesson service cannot be null.");
        }

        [HttpGet("{courseId}")]
        public async Task<IActionResult> GetAllLessons(int courseId)
        {
            var lessons = await _lessonService.GetAllLessons(courseId);
            return Ok(lessons);
        }

        [HttpGet("lesson/{id}")]
        public async Task<IActionResult> GetLessonById(int id)
        {
            var lesson = await _lessonService.GetLessonById(id);
            if (lesson == null)
            {
                return NotFound($"Lesson with ID {id} not found.");
            }
            return Ok(lesson);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLesson(LessonCreateDto lessonDto)
        {
            if (lessonDto == null)
            {
                return BadRequest("Lesson data cannot be null.");
            }
            LessonDto lesson = await _lessonService.CreateLesson(lessonDto);
            return Ok(lesson);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateLesson(LessonUpdateDto lessonDto)
        {
            if (lessonDto == null)
            {
                return BadRequest("Lesson data cannot be null.");
            }
            bool result = await _lessonService.UpdateLesson(lessonDto);
            if (!result)
            {
                return NotFound($"Lesson with ID {lessonDto.Id} not found.");
            }
            return Ok("Updated");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            bool result = await _lessonService.DeleteLesson(id);
            if (!result)
            {
                return NotFound($"Lesson with ID {id} not found.");
            }
            return Ok("Deleted");
        }
    }
}
