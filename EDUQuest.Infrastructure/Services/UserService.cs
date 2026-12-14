using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using EDUQuest.Infrastructure.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace EDUQuest.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".gif", ".webp"
        };

        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHostEnvironment _env;

        public UserService(EDUQuestDbContext context, IMapper mapper, IHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<UserDto> Create(UserCreateDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
                throw new InvalidOperationException("User with this email already exists.");

            var role = string.IsNullOrWhiteSpace(dto.Role) ? "Student" : dto.Role;
            if (role is not ("Student" or "Instructor" or "Admin"))
                throw new InvalidOperationException("Role must be Student, Instructor or Admin.");

            var user = _mapper.Map<User>(dto);
            user.Email = dto.Email.ToLower();
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            user.Role = role;

            if (dto.ProfileImage is { Length: > 0 })
            {
                user.ProfileImageName = await SaveProfileImageAsync(dto.ProfileImage);
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> Update(UserUpdateDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.Id);
            if (user == null)
                throw new InvalidOperationException("User with this ID does not exist.");

            var role = user.Role;
            _mapper.Map(dto, user);
            // The role is not changed by a profile edit; only an admin changes roles.
            user.Role = role;

            //if (dto.ProfileImage is { Length: > 0 })
            //{
            //    user.ProfileImageName = await SaveProfileImageAsync(dto.ProfileImage);
            //}

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            // Their courses are not deleted with them, so an instructor with courses cannot go.
            if (await _context.Courses.AnyAsync(c => c.InstructorId == id))
                throw new InvalidOperationException("This user teaches courses. Reassign or delete those courses first.");

            // Their activity goes first, because those rows point back at the user.
            _context.QuizAnswers.RemoveRange(await _context.QuizAnswers.Where(a => a.StudentId == id).ToListAsync());
            _context.QuizResults.RemoveRange(await _context.QuizResults.Where(r => r.StudentId == id).ToListAsync());
            _context.Comments.RemoveRange(await _context.Comments.Where(c => c.UserId == id).ToListAsync());
            _context.Ratings.RemoveRange(await _context.Ratings.Where(r => r.StudentId == id).ToListAsync());
            _context.Enrollments.RemoveRange(await _context.Enrollments.Where(e => e.StudentId == id).ToListAsync());

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserDto>> GetAll()
        {
            var users = await _context.Users.ToListAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.", nameof(email));

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> GetById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<PublicUserDto?> GetPublicById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            return user == null ? null : _mapper.Map<PublicUserDto>(user);
        }

        public async Task<bool> ChangePassword(UserPasswordChangeDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId);
            if (user == null) return false;

            if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash))
                return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(byte[] FileBytes, string ContentType)?> GetProfileImageAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null || string.IsNullOrWhiteSpace(user.ProfileImageName)) return null;

            var path = UploadStorage.ResolveExisting(_env, $"profiles/{user.ProfileImageName}");
            if (path is null) return null;

            var bytes = await File.ReadAllBytesAsync(path);
            return (bytes, UploadStorage.ContentTypeFor(Path.GetExtension(path)));
        }

        private async Task<string> SaveProfileImageAsync(IFormFile image)
        {
            if (!AllowedImageExtensions.Contains(Path.GetExtension(image.FileName)))
                throw new InvalidOperationException("The profile image must be a png, jpg, gif or webp file.");

            var folder = Path.Combine(UploadStorage.Root(_env), "profiles");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName).ToLowerInvariant()}";
            var filePath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return fileName;
        }

        public async Task<bool> PasswordChecker(PasswordCheckerDto dto)
        {
            var user = await _context.Users.FindAsync(dto.userId);
            if (user is null) return false;

            return BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        }
    }
}
