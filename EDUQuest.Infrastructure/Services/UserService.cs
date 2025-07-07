using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EDUQuest.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;

        public UserService(EDUQuestDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<UserDto> Create(UserCreateDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
                throw new InvalidOperationException("User with this email already exists.");

            var user = _mapper.Map<User>(dto);
            user.Email = dto.Email.ToLower();
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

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

            _mapper.Map(dto, user);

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

        private async Task<string> SaveProfileImageAsync(IFormFile image)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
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
