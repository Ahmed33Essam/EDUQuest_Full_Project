using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EDUQuest.Application.DTOs;
public class UserDto
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Enter Your Name")]
    [MaxLength(30, ErrorMessage = "Name can't exceed 30 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter Your Email")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]  
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? ProfileImagePath { get; set; }
}
public class PublicUserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImagePath { get; set; }
}

public class UserCreateDto
{
    [Required(ErrorMessage = "Enter Your Name")]
    [MaxLength(30, ErrorMessage = "Name can't exceed 30 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter Your Email")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter Your Password")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;
    [Required]
    [RegularExpression("^(Student|Instructor|Admin)$", ErrorMessage = "Role must be Student, Instructor or Admin")]
    public string Role { get; set; } = "Student";
    public IFormFile? ProfileImage { get; set; }
}

public class UserUpdateDto
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Enter Your Name")]
    [MaxLength(30, ErrorMessage = "Name can't exceed 30 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter Your Email")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Student";
    //public IFormFile? ProfileImage { get; set; } = null;
}


public class UserPasswordChangeDto
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Old password is required")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string NewPassword { get; set; } = string.Empty;
}

public class PasswordCheckerDto
{
    public int userId { get; set; }
    public string Password { get; set; } = string.Empty;
}

public class LoginRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record AuthResponseDto(string Token, UserDto User);

public record CourseDto(
    int Id,
    string Title,
    string? Description,
    decimal Price,
    int InstructorId,
    string InstructorName,
    string? ImageName 
);

public class CourseCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
    public decimal Price { get; set; }

    public int InstructorId { get; set; }

    [Required(ErrorMessage = "Image is required")]
    public IFormFile? Image { get; set; }
}

public class CourseUpdateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
    public decimal Price { get; set; }

    public int InstructorId { get; set; }

    // Optional on update: sending no image keeps the current one.
    public IFormFile? Image { get; set; }
}

public class CourseCreateClientDto
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
    public decimal Price { get; set; }

    public int InstructorId { get; set; }

    [Required(ErrorMessage = "Image is required")]
    public IBrowserFile? Image { get; set; }
}

public class CourseUpdateClientDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
    public decimal Price { get; set; }

    public int InstructorId { get; set; }

    // Optional on update: sending no image keeps the current one.
    public IBrowserFile? Image { get; set; }
}


public record LessonDto(int Id, string Title, string? VideoUrl, string? Content, int CourseId);
public class LessonCreateDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public string? Content { get; set; }
}
public class LessonUpdateDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public string? Content { get; set; }
}

public record EnrollmentDto(int Id, int CourseId, int StudentId, DateTime EnrollmentDate, bool IsPaid, DateTime? PaidAt);
public class EnrollRequestDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
}

public class RatingDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Stars { get; set; }
    public string? Comment { get; set; }
    DateTime Date { get; set; }
}
public class RatingCreateDto
{
    public int Stars { get; set; }
    public string? Comment { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
}


public record CommentDto(int Id, string Content, DateTime Date, int UserId, int LessonId);
public record CommentCreateDto(string Content, int UserId, int LessonId);

public class QuizDto
{
    public int Id { get; set; }
    [Required]
    public string Title { get; set; }
    public int CourseId { get; set; }
}
public class QuizCreateDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public int CourseId { get; set; }
}

public class QuizQuestionDto
{
    public int Id { get; set; }
    [Required]
    public string QuestionText { get; set; } = null!;
    [Required]
    public string OptionA { get; set; } = null!;
    [Required]
    public string OptionB { get; set; } = null!;
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public int QuizId { get; set; }
}
public class QuizQuestionCreateDto
{
    [Required]
    public string QuestionText { get; set; } = null!;
    [Required]
    public string OptionA { get; set; } = null!;
    [Required]
    public string OptionB { get; set; } = null!;
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string CorrectAnswer { get; set; } = null!;
    public int QuizId { get; set; }
}

public record QuizAnswerDto(int Id, int StudentId, int QuestionId, string SelectedAnswer);
public record QuizAnswerCreateDto(int StudentId, int QuestionId, string SelectedAnswer);

// One submission carries every answer of the attempt, so the quiz is scored once.
public record QuizAnswerItemDto(int QuestionId, string SelectedAnswer);
public record QuizSubmissionDto(int QuizId, List<QuizAnswerItemDto> Answers);

public record QuizResultDto(int Id, int StudentId, int QuizId, int Score, DateTime SubmitDate);

public class CourseMaterialUploadApiDto
{
    public IFormFile File { get; set; } = default!;
    public int CourseId { get; set; }   
    public int LessonId { get; set; }
    public string? Description { get; set; }
}
public class CourseMaterialUploadClientDto
{
    public IBrowserFile File { get; set; } = default!;
    public int CourseId { get; set; }
    public int LessonId { get; set; }
    public string? Description { get; set; }
}

public class CourseMaterialDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    public int CourseId { get; set; }
    public int LessonId { get; set; }
}
