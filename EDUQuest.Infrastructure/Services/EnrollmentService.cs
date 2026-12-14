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
            if (!await _context.Courses.AnyAsync(c => c.Id == enrollmentDto.CourseId))
                throw new InvalidOperationException("Course not found.");

            var existing = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.CourseId == enrollmentDto.CourseId && e.StudentId == enrollmentDto.StudentId);

            // Coming back to the checkout of a course that is already paid for is not an error.
            if (existing is not null)
            {
                if (existing.IsPaid)
                    throw new InvalidOperationException("Student already enrolled");
                return _mapper.Map<EnrollmentDto>(existing);
            }

            var entity = new Enrollment
            {
                CourseId = enrollmentDto.CourseId,
                StudentId = enrollmentDto.StudentId,
                EnrollmentDate = DateTime.UtcNow,
                // Access to the course content is granted only after the payment step.
                IsPaid = false,
                PaidAt = null
            };

            _context.Enrollments.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<EnrollmentDto>(entity);
        }

        public async Task<EnrollmentDto> MarkPaid(int courseId, int studentId)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.CourseId == courseId && e.StudentId == studentId)
                ?? throw new InvalidOperationException("Enroll in the course before paying.");

            if (enrollment.IsPaid)
                return _mapper.Map<EnrollmentDto>(enrollment);

            // NOTE: no payment provider is wired up. This endpoint marks the enrollment as paid
            // so the rest of the flow can be tested end to end. A real charge has to happen here
            // (provider call + verified result) before IsPaid is set.
            enrollment.IsPaid = true;
            enrollment.PaidAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<EnrollmentDto>(enrollment);
        }

        public async Task<int> GetEnrollmentCountByCourseId(int courseId)
        {
            if (!await _context.Courses.AnyAsync(x => x.Id == courseId))
                throw new InvalidOperationException("Course not found");

            return await _context.Enrollments.CountAsync(x => x.CourseId == courseId && x.IsPaid);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentId(int studentId)
        {
            if (!await _context.Users.AnyAsync(x => x.Id == studentId))
                throw new InvalidOperationException("Student not found");

            var enrollments = await _context.Enrollments.Where(x => x.StudentId == studentId).ToListAsync();
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        /// <summary>True only for an enrollment that is paid for, i.e. that gives access to the course.</summary>
        public async Task<bool> IsEnrolled(int courseId, int studentId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.CourseId == courseId && e.StudentId == studentId && e.IsPaid);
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
