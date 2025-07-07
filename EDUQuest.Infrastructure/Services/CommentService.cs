using AutoMapper;
using EDUQuest.Application.DTOs;
using EDUQuest.Application.Services;
using EDUQuest.Domain.Models;
using EDUQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Infrastructure.Services
{
    public class CommentService : ICommentService
    {
        private readonly EDUQuestDbContext _context;
        private readonly IMapper _mapper;

        public CommentService(EDUQuestDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommentDto> AddComment(CommentCreateDto commentDto)
        {
            Comment comment = _mapper.Map<Comment>(commentDto);
            comment.Date = DateTime.Now;
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
            return _mapper.Map<CommentDto>(comment);
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByLessonId(int lessonId)
        {
            if(await _context.Lessons.FindAsync(lessonId) == null)
            {
                throw new ArgumentException("Lesson not found", nameof(lessonId));
            }

            return _mapper.Map<IEnumerable<CommentDto>>(await _context.Comments.Where(x => x.LessonId == lessonId).ToListAsync());

        }
    }
}
