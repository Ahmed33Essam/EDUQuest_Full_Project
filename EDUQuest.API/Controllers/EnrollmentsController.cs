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
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly CourseAccessService _access;

        public EnrollmentsController(IEnrollmentService enrollmentService, CourseAccessService access)
        {
            _enrollmentService = enrollmentService;
            _access = access;
        }

        /// <summary>
        /// Reserves a seat on a course. This does not give access to the content:
        /// the enrollment starts unpaid and only the payment step unlocks the course.
        /// </summary>
        [HttpPost("enroll")]
        public async Task<IActionResult> Enroll(EnrollRequestDto enrollRequest)
        {
            if (enrollRequest == null)
                return BadRequest("Invalid enrollment request.");

            var studentId = _access.UserId;
            if (studentId is null)
                return Unauthorized();

            // The student always enrolls themselves, whatever id the request carries.
            enrollRequest.StudentId = studentId.Value;

            EnrollmentDto enrollment = await _enrollmentService.Enroll(enrollRequest);

            return Ok(enrollment);
        }

        /// <summary>
        /// Marks the student's enrollment as paid and unlocks the course.
        /// NOT WIRED TO A REAL PAYMENT PROVIDER: no money is charged here yet.
        /// A real integration has to charge and verify before the enrollment is marked paid.
        /// </summary>
        [HttpPost("{courseId:int}/pay")]
        public async Task<IActionResult> Pay(int courseId)
        {
            var studentId = _access.UserId;
            if (studentId is null)
                return Unauthorized();

            var enrollment = await _enrollmentService.MarkPaid(courseId, studentId.Value);
            return Ok(enrollment);
        }

        [HttpDelete("unenroll/{id:int}")]
        public async Task<IActionResult> UnEnroll(int id)
        {
            var enrollments = await _enrollmentService.GetEnrollmentsByStudentId(_access.UserId ?? 0);
            var own = enrollments.FirstOrDefault(e => e.Id == id);

            if (own is null && !_access.IsAdmin)
                return Forbid();

            bool result = await _enrollmentService.UnEnroll(id);
            if (!result)
                return NotFound("Enrollment not found.");
            return Ok("unerolled");
        }

        [HttpGet("student/{studentId:int}")]
        public async Task<IActionResult> GetEnrollmentsByStudentId(int studentId)
        {
            if (!_access.IsAdmin && _access.UserId != studentId)
                return Forbid();

            var enrollments = await _enrollmentService.GetEnrollmentsByStudentId(studentId);
            return Ok(enrollments);
        }

        /// <summary>How many students paid for this course. Public, because the course page shows it.</summary>
        [AllowAnonymous]
        [HttpGet("course/{courseId:int}/count")]
        public async Task<IActionResult> GetEnrollmentsByCourseId(int courseId)
        {
            var count = await _enrollmentService.GetEnrollmentCountByCourseId(courseId);
            return Ok(count);
        }

        [HttpGet("is-enrolled/{courseId:int}/{studentId:int}")]
        public async Task<IActionResult> IsEnrolled(int courseId, int studentId)
        {
            if (!_access.IsAdmin && _access.UserId != studentId)
                return Forbid();

            bool isEnrolled = await _enrollmentService.IsEnrolled(courseId, studentId);
            return Ok(isEnrolled);
        }
    }
}
