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
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;
        private readonly CourseAccessService _access;

        public QuizzesController(IQuizService quizService, CourseAccessService access)
        {
            _quizService = quizService;
            _access = access;
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPost("AddQuiz")]
        public async Task<IActionResult> AddQuiz(QuizCreateDto quizDto)
        {
            if (!await _access.CanManageCourseAsync(quizDto.CourseId))
            {
                return Forbid();
            }

            var result = await _quizService.CreateQuiz(quizDto);
            return Ok(result);
        }

        [Authorize(Policy = "InstructorOrAdmin")]
        [HttpPost("AddQuestion")]
        public async Task<IActionResult> AddQuestion(QuizQuestionCreateDto questionDto)
        {
            if (!await _access.CanManageQuizAsync(questionDto.QuizId))
            {
                return Forbid();
            }

            var result = await _quizService.AddQuestion(questionDto);
            return Ok(result);
        }

        /// <summary>Questions for a student attempt. The correct answer is never sent.</summary>
        [HttpGet("GetQuestions/{quizId:int}")]
        public async Task<IActionResult> GetQuestions(int quizId)
        {
            if (!await _access.CanReadQuizAsync(quizId))
            {
                return Forbid();
            }

            var qs = await _quizService.GetQuestions(quizId);
            return Ok(qs);
        }

        /// <summary>
        /// Sends the whole attempt at once. The quiz is scored here, once, and one result is stored.
        /// </summary>
        [HttpPost("SubmitQuiz")]
        public async Task<IActionResult> SubmitQuiz(QuizSubmissionDto dto)
        {
            if (dto is null || dto.Answers is null)
            {
                return BadRequest("Answers are required.");
            }

            var studentId = _access.UserId;
            if (studentId is null)
            {
                return Unauthorized();
            }

            if (!await _access.CanReadQuizAsync(dto.QuizId))
            {
                return Forbid();
            }

            var result = await _quizService.SubmitQuiz(dto, studentId.Value);
            return Ok(result);
        }

        /// <summary>Reads a stored result. It never scores or stores anything.</summary>
        [HttpGet("{quizId:int}/result/{studentId:int}")]
        public async Task<IActionResult> CalulateResult(int quizId, int studentId)
        {
            if (!_access.IsAdmin && _access.UserId != studentId)
            {
                return Forbid();
            }

            var result = await _quizService.GetResult(quizId, studentId);
            if (result is null)
            {
                return NotFound("This student has no result for this quiz yet.");
            }

            return Ok(result);
        }

        [HttpGet("GetQuizzes/course/{courseId:int}")]
        public async Task<IActionResult> GetQuizzes(int courseId)
        {
            if (!await _access.CanReadCourseAsync(courseId))
            {
                return Forbid();
            }

            var qs = await _quizService.GetQuizzes(courseId);
            return Ok(qs);
        }
    }
}
