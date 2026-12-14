using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Infrastructure.Services
{
    public class RatingService : IRatingService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;

        public RatingService(EDUQuestDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<RatingDto> AddRating(RatingCreateDto ratingDto)
        {
            var course = await _context.Courses.FindAsync(ratingDto.CourseId);
            if (course == null)
                throw new ArgumentException("Invalid CourseId");

            var student = await _context.Users.FindAsync(ratingDto.StudentId);
            if (student == null)
                throw new ArgumentException("Invalid StudentId");

            // One rating per student per course (there is a unique index for it too).
            if (await _context.Ratings.AnyAsync(r => r.CourseId == ratingDto.CourseId && r.StudentId == ratingDto.StudentId))
                throw new InvalidOperationException("You have already rated this course.");

            Rating rate = _mapper.Map<Rating>(ratingDto);
            rate.Date = DateTime.UtcNow;

            await _context.Ratings.AddAsync(rate);
            await _context.SaveChangesAsync();

            return _mapper.Map<RatingDto>(rate);
        }


        public async Task<IEnumerable<RatingDto>> GetRatingsByCourseId(int courseId)
        {
            if(await _context.Courses.FindAsync(courseId) == null)
            {
                throw new ArgumentException("Course not found", nameof(courseId));
            }
            return _mapper.Map<IEnumerable<RatingDto>>(
                await _context.Ratings.Where(r => r.CourseId == courseId).ToListAsync()
            );
        }
    }
}
