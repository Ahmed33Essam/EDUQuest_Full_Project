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
    public class MaterialsController : ControllerBase
    {
        private readonly ICourseMaterialService _service;
        private readonly CourseAccessService _access;

        public MaterialsController(ICourseMaterialService service, CourseAccessService access)
        {
            _service = service;
            _access = access;
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] CourseMaterialUploadApiDto dto)
        {
            if (!await _access.CanManageCourseAsync(dto.CourseId))
            {
                return Forbid();
            }

            return Ok(await _service.UploadMaterialAsync(dto));
        }

        [HttpGet("course/{courseId:int}")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            if (!await _access.CanReadCourseAsync(courseId))
            {
                return Forbid();
            }

            return Ok(await _service.GetMaterialsByCourseAsync(courseId));
        }

        [HttpGet("lesson/mat/{lessonId:int}")]
        public async Task<IActionResult> GetByLesson(int lessonId)
        {
            if (!await _access.CanReadLessonAsync(lessonId))
            {
                return Forbid();
            }

            return Ok(await _service.GetMaterialsByLessonAsync(lessonId));
        }

        /// <summary>
        /// The only way to get a course file: the caller must be the course instructor,
        /// an admin, or a student with a paid enrollment.
        /// </summary>
        [HttpGet("download/{id:int}")]
        public async Task<IActionResult> Download(int id)
        {
            if (!await _access.CanReadMaterialAsync(id))
            {
                return Forbid();
            }

            var (fileBytes, contentType, fileName) = await _service.DownloadMaterialAsync(id);
            return File(fileBytes, contentType, fileName);
        }
    }
}
