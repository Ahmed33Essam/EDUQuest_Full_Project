using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.UI.Pages;
using System.Net.Http.Json;

namespace EDUQuest.UI.Services
{
    public class EnorllmentService : IEnrollmentService
    {
        private readonly HttpClient _httpClient;

        public EnorllmentService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<EnrollmentDto> Enroll(EnrollRequestDto enrollmentDto)
        {
            // The API takes the student from the token, so only the course is sent.
            var response = await _httpClient.PostAsJsonAsync("api/enrollments/enroll", enrollmentDto);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<EnrollmentDto>();
            return result!;
        }

        /// <summary>
        /// Marks the enrollment as paid. No payment provider is connected yet:
        /// this only completes the step the checkout screen represents.
        /// </summary>
        public async Task<EnrollmentDto> MarkPaid(int courseId, int studentId)
        {
            var response = await _httpClient.PostAsync($"api/enrollments/{courseId}/pay", null);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<EnrollmentDto>();
            return result!;
        }

        public async Task<int> GetEnrollmentCountByCourseId(int courseId)
        {
            var response = await _httpClient.GetAsync($"api/Enrollments/course/{courseId}/count");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<int>();
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentId(int studentId)
        {
            var response = await _httpClient.GetAsync($"api/Enrollments/student/{studentId}");
            response.EnsureSuccessStatusCode();

            var enrollments = await response.Content.ReadFromJsonAsync<IEnumerable<EnrollmentDto>>();
            return enrollments ?? Enumerable.Empty<EnrollmentDto>();
        }

        public async Task<bool> IsEnrolled(int courseId, int studentId)
        {
            var response = await _httpClient.GetAsync($"api/enrollments/is-enrolled/{courseId}/{studentId}");
            response.EnsureSuccessStatusCode();

            var isEnrolled = await response.Content.ReadFromJsonAsync<bool>();
            return isEnrolled;
        }

        public async Task<bool> UnEnroll(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/enrollments/unenroll/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
