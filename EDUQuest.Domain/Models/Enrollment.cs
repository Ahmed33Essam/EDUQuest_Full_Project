using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        //------------>Relationships
        [ForeignKey("StudentId")]
        public User Student { get; set; } = null!;
        public int StudentId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
        public int CourseId { get; set; }

    }
}
