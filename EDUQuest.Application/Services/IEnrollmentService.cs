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
        Task<EnrollmentDto> MarkPaid(int courseId, int studentId);
        Task<int> GetEnrollmentCountByCourseId(int courseId);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentId(int studentId);
        Task<bool> IsEnrolled(int courseId, int studentId);
        Task<bool> UnEnroll(int id);
    }
}
