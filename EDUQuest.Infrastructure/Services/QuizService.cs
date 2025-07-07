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
            var entity = _mapper.Map<QuizQuestion>(dto);

            _context.QuizQuestions.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<QuizQuestionDto>(entity);
        }

        public async Task<QuizResultDto> CalcResulte(int quizId, int studentId)
        {
            var questions = await _context.QuizQuestions
                                          .Where(q => q.QuizId == quizId)
                                          .ToListAsync();

            var answers = await _context.QuizAnswers
                .Include(a => a.Question)
                .Where(a => a.Question.QuizId == quizId && a.StudentId == studentId)
                .ToListAsync();


            int score = 0;
            foreach (var q in questions)
            {
                var ans = answers.LastOrDefault(x => x.QuestionId == q.Id);
                if (ans != null && ans.SelectedAnswer.Equals(q.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                    score += (100 / questions.Count);
            }

            var result = new QuizResult
            {
                StudentId = studentId,
                QuizId = quizId,
                Score = score,
                SubmitDate = DateTime.UtcNow
            };

            await _context.QuizResults.AddAsync(result);
            await _context.SaveChangesAsync();

            return _mapper.Map<QuizResultDto>(result);
        }

        public async Task<QuizDto> CreateQuiz(QuizCreateDto quizDto)
        {
            Quiz quiz = _mapper.Map<Quiz>(quizDto);
            await _context.Quizzes.AddAsync(quiz);
            await _context.SaveChangesAsync();
            return _mapper.Map<QuizDto>(quiz);

        }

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
                    CorrectAnswer = q.CorrectAnswer,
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

        public async Task<QuizAnswerDto> SubmitAnswer(QuizAnswerCreateDto dto)
        {
            QuizAnswer answer = _mapper.Map<QuizAnswer>(dto);
            _context.QuizAnswers.Add(answer);
            await _context.SaveChangesAsync();
            return _mapper.Map<QuizAnswerDto>(answer);
        }
    }
}
