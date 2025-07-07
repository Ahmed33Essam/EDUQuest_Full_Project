using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace EDUQuest.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly EDUQuestDbContext _ctx;
    private readonly IMapper _mapper;
    private readonly IHostEnvironment _env;

    public CourseService(EDUQuestDbContext ctx, IMapper mapper, IHostEnvironment env)
    {
        _ctx = ctx;
        _mapper = mapper;
        _env = env;
    }

    public async Task<CourseDto> Create(CourseCreateDto dto)
    {
        if (dto is null) throw new ArgumentNullException(nameof(dto));

        var imageName = await SaveImageAsync(dto.Image);
        var course = _mapper.Map<Course>(dto);
        course.ImageName = imageName;

        _ctx.Courses.Add(course);
        await _ctx.SaveChangesAsync();
        await _ctx.Entry(course).Reference(c => c.Instructor).LoadAsync();

        return _mapper.Map<CourseDto>(course);
    }

    public async Task<bool> Update(CourseUpdateDto dto)
    {
        var entity = await _ctx.Courses.FindAsync(dto.Id);
        if (entity is null) return false;

        if (dto.Image is { Length: > 0 })
        {
            var newImageName = await SaveImageAsync(dto.Image);

            if (!string.IsNullOrWhiteSpace(entity.ImageName))
            {
                var oldPath = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "courses", "images", entity.ImageName);
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }

            entity.ImageName = newImageName;
        }

        _mapper.Map(dto, entity);
        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CourseDto>> GetAll()
        => _mapper.Map<IEnumerable<CourseDto>>(await _ctx.Courses.Include(c => c.Instructor).ToListAsync());

    public async Task<CourseDto> GetById(int id)
    {
        var course = await _ctx.Courses.Include(c => c.Instructor).FirstOrDefaultAsync(c => c.Id == id)
                     ?? throw new KeyNotFoundException($"Course {id} not found");
        return _mapper.Map<CourseDto>(course);
    }

    public async Task<bool> Delete(int id)
    {
        var course = await _ctx.Courses.FindAsync(id);
        if (course is null) return false;

        if (!string.IsNullOrWhiteSpace(course.ImageName))
        {
            var path = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "courses", "images", course.ImageName);
            if (File.Exists(path)) File.Delete(path);
        }

        _ctx.Courses.Remove(course);
        await _ctx.SaveChangesAsync();
        return true;
    }

    private async Task<string?> SaveImageAsync(IFormFile? image)
    {
        if (image is null || image.Length == 0) return null;

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
        var folderPath = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "courses", "images");
        Directory.CreateDirectory(folderPath);

        var fullPath = Path.Combine(folderPath, fileName);
        await using var stream = new FileStream(fullPath, FileMode.Create);
        await image.CopyToAsync(stream);

        return fileName;
    }
}
