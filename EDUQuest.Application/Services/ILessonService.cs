using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface ILessonService
    {
        Task<IEnumerable<LessonDto>> GetAllLessons(int courseId);
        Task<LessonDto> GetLessonById(int id);
        Task<LessonDto> CreateLesson(LessonCreateDto lessonDto);
        Task<bool> UpdateLesson(LessonUpdateDto lessonDto);
        Task<bool> DeleteLesson(int id);
    }
}
