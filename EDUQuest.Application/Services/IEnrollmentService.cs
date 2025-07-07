using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> Enroll(EnrollRequestDto enrollmentDto);
        Task<bool> UnEnroll(int id);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentId(int studentId);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseId(int courseId);
        Task<bool> IsEnrolled(int courseId, int studentId);
    }
}
