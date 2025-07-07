using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class Quiz
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        //------------>Relationships
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
        public int CourseId { get; set; }

        //------------>Navigation Properties
        public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
        public ICollection<QuizResult> Results { get; set; } = new List<QuizResult>();
    }
}
