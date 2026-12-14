using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface ICourseService
    {
        Task<CourseDto> Create(CourseCreateDto dto);
        Task<bool> Update(CourseUpdateDto dto);
        Task<IEnumerable<CourseDto>> GetAll();
        Task<CourseDto> GetById(int id);
        Task<CourseDto?> FindById(int id);
        Task<(byte[] FileBytes, string ContentType)?> GetCourseImageAsync(int courseId);
        Task<bool> Delete(int id);
    }
}
