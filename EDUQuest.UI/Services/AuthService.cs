using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using System.Net;
using System.Net.Http.Json;

namespace EDUQuest.UI.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuthResponseDto?> Login(LoginRequestDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", dto);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return null;

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return result;
        }

        public async Task<AuthResponseDto> Register(UserCreateDto dto)
        {
            // The register endpoint takes a form (it can carry a profile image), not JSON.
            using var content = new MultipartFormDataContent
            {
                { new StringContent(dto.FullName ?? string.Empty), "FullName" },
                { new StringContent(dto.Email ?? string.Empty), "Email" },
                { new StringContent(dto.Password ?? string.Empty), "Password" }
            };

            if (dto.ProfileImage is not null && dto.ProfileImage.Length > 0)
            {
                var fileContent = new StreamContent(dto.ProfileImage.OpenReadStream());
                fileContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(dto.ProfileImage.ContentType);
                content.Add(fileContent, "ProfileImage", dto.ProfileImage.FileName);
            }

            var response = await _httpClient.PostAsync("api/auth/register", content);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return result!;
        }
    }

}
