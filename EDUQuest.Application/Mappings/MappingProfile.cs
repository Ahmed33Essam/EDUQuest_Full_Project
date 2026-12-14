using AutoMapper;
using AutoMapper.Configuration.Conventions;
using EDUQuest.Application.DTOs;
using EDUQuest.Domain.Models;

namespace EDUQuest.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.ProfileImagePath,
                opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.ProfileImageName)
                    ? null
                    : $"api/users/{src.Id}/profile-image"));

        CreateMap<User, PublicUserDto>()
            .ForMember(dest => dest.ProfileImagePath,
                opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.ProfileImageName)
                    ? null
                    : $"api/users/{src.Id}/profile-image"));

        CreateMap<UserCreateDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.ProfileImageName, opt => opt.Ignore());
        CreateMap<UserUpdateDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.ProfileImageName, opt => opt.Ignore());


        // Course
        CreateMap<Course, CourseDto>()
            .ForCtorParam("InstructorName", opt => opt.MapFrom(src => src.Instructor.FullName))
            .ForCtorParam("ImageName", opt => opt.MapFrom(src => src.ImageName));

        CreateMap<CourseCreateDto, Course>()
            .ForMember(dest => dest.ImageName, opt => opt.Ignore()); 

        CreateMap<CourseUpdateDto, Course>()
            .ForMember(dest => dest.ImageName, opt => opt.Ignore())
            // The instructor of a course is not changed through the edit form.
            .ForMember(dest => dest.InstructorId, opt => opt.Ignore());


        // Lesson
        CreateMap<Lesson, LessonDto>();
        CreateMap<LessonCreateDto, Lesson>();
        CreateMap<LessonUpdateDto, Lesson>();

        // Enrollment
        CreateMap<Enrollment, EnrollmentDto>();
        CreateMap<EnrollRequestDto, Enrollment>();

        // Rating
        CreateMap<Rating, RatingDto>();
        CreateMap<RatingCreateDto, Rating>();

        // Comment
        CreateMap<Comment, CommentDto>();
        CreateMap<CommentCreateDto, Comment>();

        // Quiz
        CreateMap<Quiz, QuizDto>();
        CreateMap<QuizCreateDto, Quiz>();

        // QuizQuestion
        CreateMap<QuizQuestionCreateDto, QuizQuestion>()
            .ForMember(dest => dest.CorrectAnswer,
                        opt => opt.MapFrom(src => src.CorrectAnswer));

        CreateMap<QuizQuestion, QuizQuestionDto>();


        // QuizAnswer
        CreateMap<QuizAnswer, QuizAnswerDto>();
        CreateMap<QuizAnswerCreateDto, QuizAnswer>();

        // QuizResult
        CreateMap<QuizResult, QuizResultDto>();

        //Material
        CreateMap<CourseMaterial, CourseMaterialDto>();
        CreateMap<CourseMaterialDto, CourseMaterial>();
    }
}
