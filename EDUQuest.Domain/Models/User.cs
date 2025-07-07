using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EDUQuest.Domain.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter Your Name")]
        [MaxLength(30, ErrorMessage = "Name can't exceed 30 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Enter Your Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Enter Your Password")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string PasswordHash { get; set; } = null!;

        public string? ProfileImageName { get; set; }

        [NotMapped]
        public IFormFile? ProfileImage { get; set; }

        [Required]
        [RegularExpression("^(Student|Instructor|Admin)$", ErrorMessage = "Role must be Student, Instructor or Admin")]
        public string Role { get; set; } = "Student";


        //------------>Navigation Properties
        public ICollection<Course> CoursesTaught { get; set; } = new List<Course>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<QuizResult> QuizResults { get; set; } = new List<QuizResult>();
    }
}
