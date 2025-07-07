using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class CourseMaterial
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        //----------->Relationships
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
        public int CourseId { get; set; }

        [ForeignKey("LessonId")]
        public Lesson? Lesson { get; set; }
        public int? LessonId { set; get; }
    }
}
