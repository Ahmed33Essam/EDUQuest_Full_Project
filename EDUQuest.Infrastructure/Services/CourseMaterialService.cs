using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

namespace EDUQuest.Infrastructure.Services
{
    public class CourseMaterialService : ICourseMaterialService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IHostEnvironment _env;
        private readonly IMapper _mapper;

        public CourseMaterialService(EDUQuestDbContext context, IHostEnvironment env, IMapper mapper)
        {
            _context = context;
            _env = env;
            _mapper = mapper;
        }

        public async Task<CourseMaterialDto> UploadMaterialAsync(CourseMaterialUploadApiDto dto)
        {
            var file = dto.File;

            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file upload.");

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}"; // Use FileName not Name
            var relativePath = Path.Combine("uploads", "courses", fileName);
            var wwwroot = Path.Combine(_env.ContentRootPath, "wwwroot");
            var absolutePath = Path.Combine(wwwroot, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(absolutePath)!);

            using (var stream = new FileStream(absolutePath, FileMode.Create))
            {
                await file.CopyToAsync(stream); // This is safe now
            }

            var material = new CourseMaterial
            {
                FileName = file.FileName,
                FilePath = relativePath.Replace("\\", "/"),
                ContentType = file.ContentType,
                CourseId = dto.CourseId,
                LessonId = dto.LessonId
            };

            _context.CourseMaterials.Add(material);
            await _context.SaveChangesAsync();

            return _mapper.Map<CourseMaterialDto>(material);
        }

        public async Task<List<CourseMaterialDto>> GetMaterialsByCourseAsync(int courseId)
        {
            var materials = await _context.CourseMaterials
                .Where(x => x.CourseId == courseId)
                .ToListAsync();

            return _mapper.Map<List<CourseMaterialDto>>(materials);
        }   

        public async Task<(byte[] FileBytes, string ContentType, string FileName)> DownloadMaterialAsync(int id)
        {
            var material = await _context.CourseMaterials.FindAsync(id);
            if (material == null)
                throw new FileNotFoundException("Material not found");

            var filePath = Path.Combine(_env.ContentRootPath, "wwwroot", material.FilePath);
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File does not exist on disk");

            var fileBytes = await File.ReadAllBytesAsync(filePath);
            return (fileBytes, material.ContentType, material.FileName);
        }

        public async Task<List<CourseMaterialDto>> GetMaterialsByLessonAsync(int lessonId)
        {
            var materials = await _context.CourseMaterials
                .Where(x => x.LessonId == lessonId)
                .ToListAsync();

            return _mapper.Map<List<CourseMaterialDto>>(materials);
        }
    }
}
