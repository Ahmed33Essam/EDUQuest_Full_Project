using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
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

        public async Task<AuthResponseDto> Login(LoginRequestDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", dto);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return result!;
        }

        public async Task<AuthResponseDto> Register(UserCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", dto);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return result!;
        }
    }

}
