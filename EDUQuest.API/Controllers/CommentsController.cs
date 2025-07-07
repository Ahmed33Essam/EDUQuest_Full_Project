using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EDUQuest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("{lessonId}")]
        public async Task<IActionResult> GetCommentsByLessonId(int lessonId)
        {
            var comments = await _commentService.GetCommentsByLessonId(lessonId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CommentCreateDto commentDto)
        {
            var createdComment = await _commentService.AddComment(commentDto);
            return Ok(createdComment);
        }
    }
}
