using System.Security.Claims;
using EDUQuest.Application.Services;

namespace EDUQuest.API.Services;

/// <summary>
/// Answers the "may this caller touch this course?" question in one place:
/// an admin can do anything, the instructor who owns the course can manage it,
/// and a student needs a paid enrollment to read its content.
/// </summary>
public class CourseAccessService
{
    private readonly ICourseService _courses;
    private readonly IEnrollmentService _enrollments;
    private readonly ILessonService _lessons;
    private readonly IQuizService _quizzes;
    private readonly ICourseMaterialService _materials;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CourseAccessService(
        ICourseService courses,
        IEnrollmentService enrollments,
        ILessonService lessons,
        IQuizService quizzes,
        ICourseMaterialService materials,
        IHttpContextAccessor httpContextAccessor)
    {
        _courses = courses;
        _enrollments = enrollments;
        _lessons = lessons;
        _quizzes = quizzes;
        _materials = materials;
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public bool IsAdmin => User?.IsInRole("Admin") == true;

    public int? UserId
    {
        get
        {
            var raw = User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? User?.FindFirstValue("sub");
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    public async Task<bool> CanManageCourseAsync(int courseId)
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;

        var course = await _courses.FindById(courseId);
        return course is not null && UserId is not null && course.InstructorId == UserId.Value;
    }

    public async Task<bool> CanReadCourseAsync(int courseId)
    {
        if (await CanManageCourseAsync(courseId)) return true;
        if (UserId is null) return false;

        return await _enrollments.IsEnrolled(courseId, UserId.Value);
    }

    public async Task<bool> CanReadLessonAsync(int lessonId)
    {
        var lesson = await _lessons.GetLessonById(lessonId);
        return await CanReadCourseAsync(lesson.CourseId);
    }

    public async Task<bool> CanManageLessonAsync(int lessonId)
    {
        var lesson = await _lessons.GetLessonById(lessonId);
        return await CanManageCourseAsync(lesson.CourseId);
    }

    public async Task<bool> CanReadQuizAsync(int quizId)
    {
        var quiz = await _quizzes.FindQuiz(quizId)
                   ?? throw new KeyNotFoundException($"Quiz {quizId} not found");
        return await CanReadCourseAsync(quiz.CourseId);
    }

    public async Task<bool> CanManageQuizAsync(int quizId)
    {
        var quiz = await _quizzes.FindQuiz(quizId)
                   ?? throw new KeyNotFoundException($"Quiz {quizId} not found");
        return await CanManageCourseAsync(quiz.CourseId);
    }

    public async Task<bool> CanReadMaterialAsync(int materialId)
    {
        var material = await _materials.FindByIdAsync(materialId)
                       ?? throw new KeyNotFoundException("Material not found");
        return await CanReadCourseAsync(material.CourseId);
    }
}
