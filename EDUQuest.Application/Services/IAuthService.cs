using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(UserCreateDto dto);
        Task<AuthResponseDto?> Login(LoginRequestDto dto);
    }
}
