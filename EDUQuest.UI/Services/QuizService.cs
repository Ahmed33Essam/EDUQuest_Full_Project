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

        public async Task<QuizResultDto> CalcResulte(int quizId, int studentId)
        {
            var response = await _httpClient.GetAsync($"api/quizzes/{quizId}/result/{studentId}");
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<QuizResultDto>();

            return res;
        }

        public async Task<QuizDto> CreateQuiz(QuizCreateDto quizDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/quizzes/addquiz", quizDto);
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<QuizDto>();

            return res;
        }

        public async Task<IEnumerable<QuizQuestionDto>> GetQuestions(int quizId)
        {
            var response = await _httpClient.GetAsync($"api/quizzes/GetQuestions/{quizId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IEnumerable<QuizQuestionDto>>();
        }

        public async Task<IEnumerable<QuizDto>> GetQuizzes(int courseId)
        {
            var response = await _httpClient.GetAsync($"api/quizzes/GetQuizzes/course/{courseId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IEnumerable<QuizDto>>();
        }

        public async Task<QuizAnswerDto> SubmitAnswer(QuizAnswerCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/quizzes/submitquiz", dto);
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<QuizAnswerDto>();

            return res;
        }
    }
}
