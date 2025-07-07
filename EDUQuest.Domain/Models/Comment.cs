using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; } = null!;

        public DateTime Date { get; set; } = DateTime.UtcNow;


        //------------>Relationships
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        public int UserId { get; set; }

        [ForeignKey("LessonId")]
        public Lesson Lesson { get; set; } = null!;
        public int LessonId { get; set; }
    }
}
