using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface IUserService
    {
        public Task<IEnumerable<UserDto>> GetAll();
        public Task<UserDto?> GetById(int id);
        public Task<PublicUserDto?> GetPublicById(int id);
        public Task<UserDto?> GetByEmail(string email);
        public Task<UserDto> Create(UserCreateDto userCreateDto);
        public Task<bool> Update(UserUpdateDto userUpdateDto);
        public Task<bool> Delete(int id);
        public Task<(byte[] FileBytes, string ContentType)?> GetProfileImageAsync(int userId);

        public Task<bool> ChangePassword(UserPasswordChangeDto dto);
        public Task<bool> PasswordChecker(PasswordCheckerDto dto);
    }
}
