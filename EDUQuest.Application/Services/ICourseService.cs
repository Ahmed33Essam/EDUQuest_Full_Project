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
        Task<IEnumerable<CourseDto>> GetAll();
        Task<CourseDto> GetById(int id);
        Task<CourseDto> Create(CourseCreateDto courseDto);
        Task<bool> Update(CourseUpdateDto courseDto);
        Task<bool> Delete(int id);
    }
}
