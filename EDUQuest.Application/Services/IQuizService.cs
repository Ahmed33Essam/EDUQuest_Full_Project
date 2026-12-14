using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface IQuizService
    {
        Task<QuizDto> CreateQuiz(QuizCreateDto quizDto);
        Task<QuizDto?> FindQuiz(int quizId);
        Task<QuizQuestionDto> AddQuestion(QuizQuestionCreateDto questionDto);
        Task<IEnumerable<QuizQuestionDto>> GetQuestions(int quizId);
        Task<IEnumerable<QuizDto>> GetQuizzes(int courseId);
        Task<QuizResultDto> SubmitQuiz(QuizSubmissionDto submission, int studentId);
        Task<QuizResultDto?> GetResult(int quizId, int studentId);
    }
}
