using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.UI.Pages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EDUQuest.UI.Services
{
    public class CourseMaterialService
    {
        private readonly HttpClient _httpClient;

        public CourseMaterialService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CourseMaterialDto> UploadMaterialAsync(CourseMaterialUploadClientDto dto)
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(dto.File.OpenReadStream(50_000_000))
            {
                Headers = { ContentType = new MediaTypeHeaderValue(dto.File.ContentType) }
            }, nameof(dto.File), dto.File.Name);

            content.Add(new StringContent(dto.CourseId.ToString()), nameof(dto.CourseId));
            content.Add(new StringContent(dto.LessonId.ToString()), "LessonId");

            if (!string.IsNullOrWhiteSpace(dto.Description))
                content.Add(new StringContent(dto.Description), nameof(dto.Description));

            var response = await _httpClient.PostAsync("api/materials/upload", content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<CourseMaterialDto>()
                   ?? throw new InvalidOperationException("Failed to deserialize material.");
        }

        public async Task<List<CourseMaterialDto>> GetMaterialsByCourseAsync(int courseId)
        {
            var response = await _httpClient.GetAsync($"api/materials/course/{courseId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CourseMaterialDto>>()
                   ?? new List<CourseMaterialDto>();
        }

        public async Task<(byte[] FileBytes, string ContentType, string FileName)> DownloadMaterialAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/materials/download/{id}");
            response.EnsureSuccessStatusCode();

            var contentDisposition = response.Content.Headers.ContentDisposition;
            var fileName = contentDisposition?.FileNameStar ?? contentDisposition?.FileName ?? "file";
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            var fileBytes = await response.Content.ReadAsByteArrayAsync();

            return (fileBytes, contentType, fileName);
        }

        public async Task<List<CourseMaterialDto>> GetMaterialsByLessonAsync(int lessonId)
        {
            var response = await _httpClient.GetAsync($"api/materials/lesson/mat/{lessonId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CourseMaterialDto>>()
                   ?? new List<CourseMaterialDto>();
        }
    }
}
