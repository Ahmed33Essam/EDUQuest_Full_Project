using System.Net.Http.Json;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;

namespace EDUQuest.UI.Services
{
    public class LessonService : ILessonService
    {
        private readonly HttpClient _httpClient;

        public LessonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<LessonDto> CreateLesson(LessonCreateDto lessonDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/lessons", lessonDto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<LessonDto>()
                   ?? throw new InvalidOperationException("Failed to deserialize lesson.");
        }

        public async Task<bool> DeleteLesson(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/lessons/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<LessonDto>> GetAllLessons(int courseId)
        {
            var response = await _httpClient.GetAsync($"api/lessons/{courseId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IEnumerable<LessonDto>>()
                   ?? Enumerable.Empty<LessonDto>();
        }

        public async Task<LessonDto> GetLessonById(int id)
        {
            var response = await _httpClient.GetAsync($"api/lessons/lesson/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<LessonDto>()
                   ?? throw new KeyNotFoundException("Lesson not found.");
        }

        public async Task<bool> UpdateLesson(LessonUpdateDto lessonDto)
        {
            var response = await _httpClient.PutAsJsonAsync("api/lessons", lessonDto);
            return response.IsSuccessStatusCode;
        }
    }
}
