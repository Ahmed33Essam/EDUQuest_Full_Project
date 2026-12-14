using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using EDUQuest.Infrastructure.Storage;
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
                throw new InvalidOperationException("Invalid file upload.");

            if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId))
                throw new InvalidOperationException("Course not found.");

            var lessonId = dto.LessonId > 0 ? dto.LessonId : (int?)null;
            if (lessonId is not null)
            {
                var lessonCourseId = await _context.Lessons
                    .Where(l => l.Id == lessonId)
                    .Select(l => (int?)l.CourseId)
                    .FirstOrDefaultAsync();

                if (lessonCourseId is null)
                    throw new InvalidOperationException("Lesson not found.");
                if (lessonCourseId != dto.CourseId)
                    throw new InvalidOperationException("That lesson belongs to another course.");
            }

            var extension = Path.GetExtension(file.FileName);
            if (!UploadStorage.IsAllowedExtension(file.FileName))
                throw new InvalidOperationException(
                    $"Files of type '{extension}' are not allowed. Allowed: {string.Join(", ", UploadStorage.AllowedExtensions.OrderBy(e => e))}.");

            if (file.Length > UploadStorage.MaxUploadBytes)
                throw new InvalidOperationException("The file is larger than the 200 MB limit.");

            // Stored outside wwwroot, under <content root>/uploads, and only served by the
            // download action after it checks the caller.
            var fileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";
            var relativePath = $"courses/{fileName}";
            var folder = Path.Combine(UploadStorage.Root(_env), "courses");
            Directory.CreateDirectory(folder);

            var absolutePath = Path.Combine(folder, fileName);
            using (var stream = new FileStream(absolutePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var material = new CourseMaterial
            {
                FileName = file.FileName,
                FilePath = relativePath,
                // The content type comes from the whitelisted extension, not from the upload request.
                ContentType = UploadStorage.ContentTypeFor(extension),
                CourseId = dto.CourseId,
                LessonId = lessonId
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

        public async Task<CourseMaterialDto?> FindByIdAsync(int id)
        {
            var material = await _context.CourseMaterials.FindAsync(id);
            return material is null ? null : _mapper.Map<CourseMaterialDto>(material);
        }

        public async Task<(byte[] FileBytes, string ContentType, string FileName)> DownloadMaterialAsync(int id)
        {
            var material = await _context.CourseMaterials.FindAsync(id);
            if (material == null)
                throw new KeyNotFoundException("Material not found");

            var filePath = UploadStorage.ResolveExisting(_env, material.FilePath);
            if (filePath is null)
                throw new KeyNotFoundException("File does not exist on disk");

            var fileBytes = await File.ReadAllBytesAsync(filePath);
            var contentType = UploadStorage.ContentTypeFor(Path.GetExtension(filePath));

            return (fileBytes, contentType, material.FileName);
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
