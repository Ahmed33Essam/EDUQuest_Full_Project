using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;
        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpPost("AddQuiz")]
        public async Task<IActionResult> AddQuiz(QuizCreateDto quizDto)
        {
            var result = await _quizService.CreateQuiz(quizDto);
            return Ok(result);
        }

        [HttpPost("AddQuestion")]
        public async Task<IActionResult> AddQuestion(QuizQuestionCreateDto questionDto)
        {
            var result = await _quizService.AddQuestion(questionDto);
            return Ok(result);
        }

        [HttpGet("GetQuestions/{quizId:int}")]
        public async Task<IActionResult> GetQuestions(int quizId)
        {
            var qs = await _quizService.GetQuestions(quizId);
            return Ok(qs);
        }

        [HttpPost("SubmitQuiz")]
        public async Task<IActionResult> SubmitQuiz(QuizAnswerCreateDto dto)
        {
            var result = await _quizService.SubmitAnswer(dto);
            return Ok(result);
        }

        [HttpGet("{quizId:int}/result/{studentId:int}")]
        public async Task<IActionResult> CalulateResult(int quizId, int studentId)
        {
            var result = await _quizService.CalcResulte(quizId, studentId);
            return Ok(result);
        }

        [HttpGet("GetQuizzes/course/{courseId}")]
        public async Task<IActionResult> GetQuizzes(int courseId)
        {
            var qs = await _quizService.GetQuizzes(courseId);
            return Ok(qs);
        }
    }
}
