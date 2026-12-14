using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Infrastructure.Services
{
    public class QuizService : IQuizService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;

        public QuizService(EDUQuestDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<QuizQuestionDto> AddQuestion(QuizQuestionCreateDto dto)
        {
            if (!await _context.Quizzes.AnyAsync(q => q.Id == dto.QuizId))
                throw new InvalidOperationException("Quiz not found.");

            var entity = _mapper.Map<QuizQuestion>(dto);

            _context.QuizQuestions.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<QuizQuestionDto>(entity);
        }

        public async Task<QuizDto> CreateQuiz(QuizCreateDto quizDto)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == quizDto.CourseId))
                throw new InvalidOperationException("Course not found.");

            Quiz quiz = _mapper.Map<Quiz>(quizDto);
            await _context.Quizzes.AddAsync(quiz);
            await _context.SaveChangesAsync();
            return _mapper.Map<QuizDto>(quiz);

        }

        public async Task<QuizDto?> FindQuiz(int quizId)
        {
            var quiz = await _context.Quizzes.FindAsync(quizId);
            return quiz is null ? null : _mapper.Map<QuizDto>(quiz);
        }

        /// <summary>Student view of the questions: the correct answer never leaves the server.</summary>
        public async Task<IEnumerable<QuizQuestionDto>> GetQuestions(int quizId)
        {
            return await _context.QuizQuestions
                .Where(x => x.QuizId == quizId)
                .Select(q => new QuizQuestionDto
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    QuizId = q.QuizId
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<QuizDto>> GetQuizzes(int courseId)
        {
            return await _context.Quizzes
                .Where(x =>x.CourseId == courseId)
                .Select(q => new QuizDto
                {
                    Id = q.Id,
                    CourseId = q.CourseId,
                    Title = q.Title,
                })
                .ToListAsync();
        }

        /// <summary>
        /// Scores the whole attempt once: the answers are stored, the score is calculated and a
        /// single result row is written (or updated when the student retakes the quiz).
        /// </summary>
        public async Task<QuizResultDto> SubmitQuiz(QuizSubmissionDto submission, int studentId)
        {
            var questions = await _context.QuizQuestions
                                          .Where(q => q.QuizId == submission.QuizId)
                                          .ToListAsync();

            if (questions.Count == 0)
                throw new InvalidOperationException("This quiz has no questions yet.");

            var answers = submission.Answers ?? new List<QuizAnswerItemDto>();

            var previous = await _context.QuizAnswers
                .Include(a => a.Question)
                .Where(a => a.StudentId == studentId && a.Question.QuizId == submission.QuizId)
                .ToListAsync();

            _context.QuizAnswers.RemoveRange(previous);

            foreach (var answer in answers.Where(a => questions.Any(q => q.Id == a.QuestionId)))
            {
                _context.QuizAnswers.Add(new QuizAnswer
                {
                    QuestionId = answer.QuestionId,
                    StudentId = studentId,
                    SelectedAnswer = answer.SelectedAnswer?.Trim() ?? string.Empty
                });
            }

            var correct = questions.Count(q => answers.Any(a =>
                a.QuestionId == q.Id &&
                string.Equals(a.SelectedAnswer?.Trim(), q.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase)));

            // Round half away from zero so 2/3 is 67 and 1/6 is 17, never a truncated 66 or 16.
            var score = (int)Math.Round(correct * 100.0 / questions.Count, MidpointRounding.AwayFromZero);

            var result = await _context.QuizResults
                .FirstOrDefaultAsync(r => r.QuizId == submission.QuizId && r.StudentId == studentId);

            if (result is null)
            {
                result = new QuizResult { QuizId = submission.QuizId, StudentId = studentId };
                _context.QuizResults.Add(result);
            }

            result.Score = score;
            result.SubmitDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return _mapper.Map<QuizResultDto>(result);
        }

        /// <summary>Reads the stored result. It never writes one.</summary>
        public async Task<QuizResultDto?> GetResult(int quizId, int studentId)
        {
            var result = await _context.QuizResults
                .FirstOrDefaultAsync(r => r.QuizId == quizId && r.StudentId == studentId);

            return result is null ? null : _mapper.Map<QuizResultDto>(result);
        }
    }
}
