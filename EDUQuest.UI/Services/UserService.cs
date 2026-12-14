using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EDUQuest.UI.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UserDto?> GetById(int id)
        {
            var response = await _httpClient.GetAsync($"api/users/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<UserDto>();
        }

        /// <summary>Name and picture of any user, for the public course page.</summary>
        public async Task<PublicUserDto?> GetPublicById(int id)
        {
            var response = await _httpClient.GetAsync($"api/users/{id}/public");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<PublicUserDto>();
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            var response = await _httpClient.GetAsync($"api/users/by-email/{Uri.EscapeDataString(email)}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<UserDto>();
        }

        public async Task<IEnumerable<UserDto>> GetAll()
        {
            var response = await _httpClient.GetAsync("api/users");
            response.EnsureSuccessStatusCode();
            var users = await response.Content.ReadFromJsonAsync<IEnumerable<UserDto>>();
            return users ?? Enumerable.Empty<UserDto>();
        }



        public async Task<bool> Update(UserUpdateDto model)
        {
            var response = await _httpClient.PutAsJsonAsync("api/users", model);
            response.EnsureSuccessStatusCode();
            return true;
        }


        public async Task<bool> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/users/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ChangePassword(UserPasswordChangeDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users/changePassword", dto);
            return response.IsSuccessStatusCode;
        }

        public Task<UserDto> Create(UserCreateDto userCreateDto)
        {
            //the same with register endpoint
            throw new NotImplementedException();
        }

        public async Task<bool> PasswordChecker(PasswordCheckerDto dto)
        {
           var response = await _httpClient.PostAsJsonAsync("api/users/password/check", dto);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadFromJsonAsync<bool>();
            return content;
        }

        public Task<(byte[] FileBytes, string ContentType)?> GetProfileImageAsync(int userId)
        {
            // The browser loads the picture straight from the API (<img src=".../profile-image">).
            throw new NotSupportedException("The browser loads profile images directly.");
        }
    }
}
