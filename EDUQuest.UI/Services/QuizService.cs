using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using System.Net.Http.Json;

namespace EDUQuest.UI.Services
{
    public class QuizService : IQuizService
    {
        private HttpClient _httpClient;
        public QuizService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<QuizQuestionDto> AddQuestion(QuizQuestionCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/quizzes/addquestion", dto);
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<QuizQuestionDto>();

            return res ?? new QuizQuestionDto();
        }

        public async Task<QuizDto> CreateQuiz(QuizCreateDto quizDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/quizzes/addquiz", quizDto);
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<QuizDto>();

            return res!;
        }

        public Task<QuizDto?> FindQuiz(int quizId)
        {
            // Only the API looks a quiz up by id.
            throw new NotSupportedException("Quiz lookups by id happen on the server.");
        }

        public async Task<IEnumerable<QuizQuestionDto>> GetQuestions(int quizId)
        {
            var response = await _httpClient.GetAsync($"api/quizzes/GetQuestions/{quizId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IEnumerable<QuizQuestionDto>>()
                   ?? Enumerable.Empty<QuizQuestionDto>();
        }

        public async Task<IEnumerable<QuizDto>> GetQuizzes(int courseId)
        {
            var response = await _httpClient.GetAsync($"api/quizzes/GetQuizzes/course/{courseId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IEnumerable<QuizDto>>()
                   ?? Enumerable.Empty<QuizDto>();
        }

        /// <summary>Sends every answer in one request; the API scores the attempt once.</summary>
        public async Task<QuizResultDto> SubmitQuiz(QuizSubmissionDto submission, int studentId)
        {
            var response = await _httpClient.PostAsJsonAsync("api/quizzes/submitquiz", submission);
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<QuizResultDto>();

            return res!;
        }

        public async Task<QuizResultDto?> GetResult(int quizId, int studentId)
        {
            var response = await _httpClient.GetAsync($"api/quizzes/{quizId}/result/{studentId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<QuizResultDto>();
        }
    }
}
