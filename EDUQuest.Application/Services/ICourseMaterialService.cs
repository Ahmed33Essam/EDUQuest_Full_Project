using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface ICourseMaterialService
    {
        Task<CourseMaterialDto> UploadMaterialAsync(CourseMaterialUploadApiDto dto);
        Task<List<CourseMaterialDto>> GetMaterialsByCourseAsync(int courseId);
        Task<List<CourseMaterialDto>> GetMaterialsByLessonAsync(int lessonId);
        Task<CourseMaterialDto?> FindByIdAsync(int id);
        Task<(byte[] FileBytes, string ContentType, string FileName)> DownloadMaterialAsync(int id);
    }
}
