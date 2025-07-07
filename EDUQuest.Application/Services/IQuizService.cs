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
        Task<QuizQuestionDto> AddQuestion(QuizQuestionCreateDto dto);
        Task<QuizAnswerDto> SubmitAnswer(QuizAnswerCreateDto dto);
        Task<QuizResultDto> CalcResulte(int quizId, int studentId);
        Task<IEnumerable<QuizQuestionDto>> GetQuestions(int quizId);
        Task<IEnumerable<QuizDto>> GetQuizzes(int courseId);
    }
}
