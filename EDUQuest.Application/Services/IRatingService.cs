using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface IRatingService
    {
        Task<RatingDto> AddRating(RatingCreateDto ratingDto);
        Task<IEnumerable<RatingDto>> GetRatingsByCourseId(int courseId);
    }
}
