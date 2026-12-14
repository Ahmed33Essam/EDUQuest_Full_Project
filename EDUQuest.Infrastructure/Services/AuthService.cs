    using AutoMapper;
using BCrypt.Net;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using EDUQuest.Infrastructure.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EDUQuest.Infrastructure.Services;

public class AuthService : IAuthService
{
    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".webp"
    };

    private readonly EDUQuestDbContext _ctx;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;
    private readonly IHostEnvironment _env;

    public AuthService(EDUQuestDbContext ctx, IMapper mapper, IConfiguration config, IHostEnvironment env)
    {
        _ctx = ctx;
        _mapper = mapper;
        _config = config;
        _env = env;
    }

    public async Task<AuthResponseDto> Register(UserCreateDto dto)
    {
        if (await _ctx.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
            throw new InvalidOperationException("Email already exists");

        var user = _mapper.Map<User>(dto);
        user.Email = dto.Email.ToLower();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        // Signing up always creates a student. Anything else would let anybody
        // register as an Admin or an Instructor.
        user.Role = "Student";

        if (dto.ProfileImage is { Length: > 0 })
        {
            user.ProfileImageName = await SaveProfileImageAsync(dto.ProfileImage);
        }

        _ctx.Users.Add(user);
        await _ctx.SaveChangesAsync();

        var token = GenerateJwt(user);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }




    public async Task<AuthResponseDto?> Login(LoginRequestDto dto)
    {
        var user = await _ctx.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
        if (user is null) return null;

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        var token = GenerateJwt(user);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }

    private string GenerateJwt(User user)
    {
        var secret = _config["Jwt:Secret"]
            ?? throw new InvalidOperationException("JWT secret not configured.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,            user.FullName),
            new Claim(ClaimTypes.Email,           user.Email),
            new Claim(ClaimTypes.Role,            user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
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
}
