using EDUQuest.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Application.Services
{
    public interface ICommentService
    {
        Task<CommentDto> AddComment(CommentCreateDto commentDto);
        Task<IEnumerable<CommentDto>> GetCommentsByLessonId(int lessonId);
    }
}
