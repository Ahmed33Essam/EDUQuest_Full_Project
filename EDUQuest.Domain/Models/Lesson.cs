using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter Lesson Title")]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        public string? VideoUrl { get; set; }
        public string? Content { get; set; }


        //------------>Relationships
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
        public int CourseId { get; set; }


        //------------>Navigation Properties
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
