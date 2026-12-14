using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Infrastructure.Services
{
    public class LessonService : ILessonService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;
        public LessonService(EDUQuestDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<LessonDto> CreateLesson(LessonCreateDto lessonDto)
        {
            if(lessonDto == null)
            {
                throw new ArgumentNullException(nameof(lessonDto), "Lesson cannot be null.");
            }

            Lesson lesson = _mapper.Map<Lesson>(lessonDto);
            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return _mapper.Map<LessonDto>(lesson);
        }

        public async Task<bool> DeleteLesson(int id)
        {
            Lesson? lesson = await _context.Lessons.FindAsync(id);
            if(lesson == null)
            {
                return false;
            }

            // Files attached to the lesson stay on the course instead of blocking the delete.
            var materials = await _context.CourseMaterials.Where(m => m.LessonId == id).ToListAsync();
            foreach (var material in materials)
            {
                material.LessonId = null;
            }

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<LessonDto>> GetAllLessons(int courseId)
        {
            var lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<LessonDto>>(lessons);
        }

        public async Task<LessonDto> GetLessonById(int id)
        {
            Lesson? lesson = await _context.Lessons.FindAsync(id);
            if(lesson == null)
            {
                throw new KeyNotFoundException($"Lesson with ID {id} not found.");
            }
            return _mapper.Map<LessonDto>(lesson);
        }

        public async Task<bool> UpdateLesson(LessonUpdateDto lessonDto)
        {
            var lesson = await _context.Lessons.FindAsync(lessonDto.Id);
            if (lesson is null)
                return false;

            _mapper.Map(lessonDto, lesson);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
