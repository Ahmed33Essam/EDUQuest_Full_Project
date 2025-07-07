    using AutoMapper;
using BCrypt.Net;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EDUQuest.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly EDUQuestDbContext _ctx;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;

    private static readonly HashSet<string> AllowedRoles = new()
    {
        "Student",
        "Instructor",
        "Admin"
    };

    public AuthService(EDUQuestDbContext ctx, IMapper mapper, IConfiguration config)
    {
        _ctx = ctx;
        _mapper = mapper;
        _config = config;
    }

    public async Task<AuthResponseDto> Register(UserCreateDto dto)
    {
        if (await _ctx.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
            throw new InvalidOperationException("Email already exists");

        var role = string.IsNullOrWhiteSpace(dto.Role) ? "Student" : dto.Role;
        if (!AllowedRoles.Contains(role))
            throw new InvalidOperationException("Invalid role");

        var user = _mapper.Map<User>(dto);
        user.Email = dto.Email.ToLower();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        user.Role = role;

        if (dto.ProfileImage is { Length: > 0 })
        {
            user.ProfileImageName = await SaveProfileImageAsync(dto.ProfileImage);
        }

        _ctx.Users.Add(user);
        await _ctx.SaveChangesAsync();

        var token = GenerateJwt(user);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }




    public async Task<AuthResponseDto> Login(LoginRequestDto dto)
    {
        var user = await _ctx.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower())
                   ?? throw new InvalidOperationException("Invalid credentials");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new InvalidOperationException("Invalid credentials");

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
        var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return fileName;
    }
}
