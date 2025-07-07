using EDUQuest.Domain.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Course Title")]
    [MaxLength(100)]
    public string Title { get; set; } = null!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Enter Course Price")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; } = 0.0m;

    
    public string? ImageName { get; set; }

    // العلاقات
    [ForeignKey("InstructorId")]
    public User Instructor { get; set; } = null!;
    public int InstructorId { get; set; }

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
