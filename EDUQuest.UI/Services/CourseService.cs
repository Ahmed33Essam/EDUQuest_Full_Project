using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using System.Net.Http;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace EDUQuest.UI.Services
{
    public class CourseService
    {
        private readonly HttpClient _httpClient;

        public CourseService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CourseDto> Create(CourseCreateClientDto course)
        {
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(course.Title), "Title");
            content.Add(new StringContent(course.Description), "Description");
            content.Add(new StringContent(course.Price.ToString()), "Price");
            content.Add(new StringContent(course.InstructorId.ToString()), "InstructorId");

            if (course.Image is not null)
            {
                var stream = course.Image.OpenReadStream(maxAllowedSize: 50_000_000); // 50 MB
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(course.Image.ContentType);

                content.Add(fileContent, "Image", course.Image.Name);
            }

            var response = await _httpClient.PostAsync("api/courses", content);

            if (!response.IsSuccessStatusCode)
            {
                var msg = await response.Content.ReadAsStringAsync();
                throw new Exception($"Create failed: {msg}");
            }

            return await response.Content.ReadFromJsonAsync<CourseDto>() ?? throw new Exception("Invalid response from server");
        }



        public async Task<bool> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/courses/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<CourseDto>> GetAll()
        {
            var response = await _httpClient.GetAsync("api/courses");
            response.EnsureSuccessStatusCode();

            var courses = await response.Content.ReadFromJsonAsync<IEnumerable<CourseDto>>();
            return courses ?? Enumerable.Empty<CourseDto>();
        }

        public async Task<CourseDto> GetById(int id)
        {
            var response = await _httpClient.GetAsync($"api/courses/{id}");
            if (!response.IsSuccessStatusCode)
                return null!;

            var course = await response.Content.ReadFromJsonAsync<CourseDto>();
            return course!;
        }

        public async Task<bool> Update(CourseUpdateClientDto courseDto)
        {
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(courseDto.Id.ToString()), nameof(courseDto.Id));
            content.Add(new StringContent(courseDto.Title), nameof(courseDto.Title));
            content.Add(new StringContent(courseDto.Description ?? ""), nameof(courseDto.Description));

            if (courseDto.Image != null)
            {
                var streamContent = new StreamContent(courseDto.Image.OpenReadStream(50_000_000));  
                content.Add(streamContent, nameof(courseDto.Image), courseDto.Image.Name);
            }

            var response = await _httpClient.PutAsync("api/courses", content);
            return response.IsSuccessStatusCode;
        }

    }

}
