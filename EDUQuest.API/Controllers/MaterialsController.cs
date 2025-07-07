using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialsController : ControllerBase
    {
        private readonly ICourseMaterialService _service;

        public MaterialsController(ICourseMaterialService service) => _service = service;

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] CourseMaterialUploadApiDto dto)
        => Ok(await _service.UploadMaterialAsync(dto));

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourse(int courseId)
            => Ok(await _service.GetMaterialsByCourseAsync(courseId));

        [HttpGet("lesson/mat/{lessonId}")]
        public async Task<IActionResult> GetByLesson(int lessonId)
            => Ok(await _service.GetMaterialsByLessonAsync(lessonId));

        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var (fileBytes, contentType, fileName) = await _service.DownloadMaterialAsync(id);
            return File(fileBytes, contentType, fileName);
        }
    }
}
