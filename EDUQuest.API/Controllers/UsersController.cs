using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _userService.GetAll());
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetById(int userId)
        {
            return Ok(await _userService.GetById(userId));
        }


        [HttpGet("by-email/{userEmail}")]
        [Authorize]
        public async Task<IActionResult> GetByEmail(string userEmail)
        {
            return Ok(await _userService.GetByEmail(userEmail));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateUser(UserCreateDto dto)
        {
            return Ok(await _userService.Create(dto));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(UserUpdateDto dto)
        {
            return Ok(await _userService.Update(dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            return Ok(await _userService.Delete(id));
        }


        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword(UserPasswordChangeDto dto)
        {
            return Ok(await _userService.ChangePassword(dto));
        }

        [HttpPost("password/check")]
        public async Task<IActionResult> PasswordChecker(PasswordCheckerDto dto)
        {
            return Ok(await _userService.PasswordChecker(dto));
        }
    }
}
