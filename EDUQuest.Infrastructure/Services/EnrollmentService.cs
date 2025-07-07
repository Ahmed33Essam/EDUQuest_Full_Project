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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;

        public EnrollmentService(EDUQuestDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<EnrollmentDto> Enroll(EnrollRequestDto enrollmentDto)
        {
            if (await _context.Enrollments.AnyAsync(e => e.CourseId == enrollmentDto.CourseId && e.StudentId == enrollmentDto.StudentId))
                throw new InvalidOperationException("Student already enrolled");

            var entity = _mapper.Map<Enrollment>(enrollmentDto);
            entity.EnrollmentDate = DateTime.UtcNow;

            _context.Enrollments.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<EnrollmentDto>(entity);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseId(int courseId)
        {
            if(await _context.Courses.Where(x => x.Id == courseId).CountAsync() == 0)
                throw new InvalidOperationException("Course not found");
            var enrollments = await _context.Enrollments.Where(x => x.CourseId == courseId).ToListAsync();
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentId(int studentId)
        {
            if(await _context.Users.Where(x => x.Id == studentId).CountAsync() == 0)
                throw new InvalidOperationException("Student not found");
            
            var enrollments = await _context.Enrollments.Where(x => x.StudentId == studentId).ToListAsync();
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<bool> IsEnrolled(int courseId, int studentId)
        {
            var enrollments = await _context.Enrollments.Where(x => x.CourseId == courseId && x.StudentId == studentId).FirstOrDefaultAsync();

            if (enrollments == null) return false;
            return true;
        }

        public async Task<bool> UnEnroll(int id)
        {
            Enrollment? enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return false;
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
