using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost("enroll")]
        public async Task<IActionResult> Enroll(EnrollRequestDto enrollRequest)
        {
            if (enrollRequest == null)
                return BadRequest("Invalid enrollment request.");

            EnrollmentDto enrollment = await _enrollmentService.Enroll(enrollRequest);

            return Ok(enrollment);
        }

        [HttpDelete("unenroll/{id}")]
        public async Task<IActionResult> UnEnroll(int id)
        {
            bool result = await _enrollmentService.UnEnroll(id);
            if (!result)
                return NotFound("Enrollment not found.");
            return Ok("unerolled");
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetEnrollmentsByStudentId(int studentId)
        {
            var enrollments = await _enrollmentService.GetEnrollmentsByStudentId(studentId);
            return Ok(enrollments);
        }

        [HttpGet("course/{courseId}/count")]
        public async Task<IActionResult> GetEnrollmentsByCourseId(int courseId)
        {
            var enrollments = await _enrollmentService.GetEnrollmentsByCourseId(courseId);
            return Ok(enrollments);
        }

        [HttpGet("is-enrolled/{courseId}/{studentId}")]
        public async Task<IActionResult> IsEnrolled(int courseId, int studentId)
        {
            bool isEnrolled = await _enrollmentService.IsEnrolled(courseId, studentId);
            return Ok(isEnrolled);
        }
    }
}
