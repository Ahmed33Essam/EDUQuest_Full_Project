using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class Rating
    {
        public int Id { get; set; }

        [Range(1, 5, ErrorMessage = "Must be between 1 : 5")]
        public int Stars { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;


        //------------>Relationships
        [ForeignKey("StudentId")]
        public User Student { get; set; } = null!;
        public int StudentId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
        public int CourseId { get; set; }
    }
}
