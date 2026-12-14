using EDUQuest.API.Services;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly CourseAccessService _access;

        public UsersController(IUserService userService, CourseAccessService access)
        {
            _userService = userService;
            _access = access;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _userService.GetAll());
        }

        /// <summary>
        /// A user's own record (or any record for an admin) carries the email and the role.
        /// Anybody else gets the public part only: name and picture.
        /// </summary>
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetById(int userId)
        {
            var user = await _userService.GetById(userId);
            if (user is null)
                return NotFound();

            if (_access.IsAdmin || _access.UserId == userId)
                return Ok(user);

            return Ok(new PublicUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                ProfileImagePath = user.ProfileImagePath
            });
        }

        /// <summary>Name and picture only, for the public course page.</summary>
        [AllowAnonymous]
        [HttpGet("{userId:int}/public")]
        public async Task<IActionResult> GetPublicById(int userId)
        {
            var user = await _userService.GetById(userId);
            if (user is null)
                return NotFound();

            return Ok(new PublicUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                ProfileImagePath = user.ProfileImagePath
            });
        }

        [AllowAnonymous]
        [HttpGet("{userId:int}/profile-image")]
        public async Task<IActionResult> GetProfileImage(int userId)
        {
            var image = await _userService.GetProfileImageAsync(userId);
            if (image is null)
                return NotFound();

            return File(image.Value.FileBytes, image.Value.ContentType);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("by-email/{userEmail}")]
        public async Task<IActionResult> GetByEmail(string userEmail)
        {
            return Ok(await _userService.GetByEmail(userEmail));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateUser([FromForm] UserCreateDto dto)
        {
            return Ok(await _userService.Create(dto));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(UserUpdateDto dto)
        {
            if (!_access.IsAdmin && _access.UserId != dto.Id)
                return Forbid();

            return Ok(await _userService.Update(dto));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            return Ok(await _userService.Delete(id));
        }

        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword(UserPasswordChangeDto dto)
        {
            if (!_access.IsAdmin && _access.UserId != dto.UserId)
                return Forbid();

            return Ok(await _userService.ChangePassword(dto));
        }

        [HttpPost("password/check")]
        public async Task<IActionResult> PasswordChecker(PasswordCheckerDto dto)
        {
            if (!_access.IsAdmin && _access.UserId != dto.userId)
                return Forbid();

            return Ok(await _userService.PasswordChecker(dto));
        }
    }
}
