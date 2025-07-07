using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using System.Net.Http.Json;

namespace EDUQuest.UI.Services
{
    public class RatingService : IRatingService
    {
        private readonly HttpClient _httpClient;

        public RatingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
         
        public async Task<RatingDto> AddRating(RatingCreateDto ratingDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/ratings", ratingDto);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<RatingDto>();
            return result!;
        }

        public async Task<IEnumerable<RatingDto>> GetRatingsByCourseId(int courseId)
        {
            var response = await _httpClient.GetAsync($"api/Ratings/{courseId}");
            response.EnsureSuccessStatusCode();

            var ratings = await response.Content.ReadFromJsonAsync<IEnumerable<RatingDto>>();
            return ratings ?? Enumerable.Empty<RatingDto>();
        }
    }
}
