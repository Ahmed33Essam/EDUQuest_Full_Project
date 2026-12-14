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
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly CourseAccessService _access;

        public CommentsController(ICommentService commentService, CourseAccessService access)
        {
            _commentService = commentService;
            _access = access;
        }

        [HttpGet("{lessonId:int}")]
        public async Task<IActionResult> GetCommentsByLessonId(int lessonId)
        {
            if (!await _access.CanReadLessonAsync(lessonId))
            {
                return Forbid();
            }

            var comments = await _commentService.GetCommentsByLessonId(lessonId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CommentCreateDto commentDto)
        {
            if (commentDto == null)
                return BadRequest("Comment data is required.");

            var userId = _access.UserId;
            if (userId is null)
                return Unauthorized();

            if (!await _access.CanReadLessonAsync(commentDto.LessonId))
                return Forbid();

            // A comment is always written as the caller.
            var createdComment = await _commentService.AddComment(commentDto with { UserId = userId.Value });
            return Ok(createdComment);
        }
    }
}
