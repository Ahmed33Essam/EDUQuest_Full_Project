
using AutoMapper;
using EDUQuest.API.Middleware;
using EDUQuest.API.Services;
using EDUQuest.Application.Mappings;
using EDUQuest.Application.Services;
using EDUQuest.Infrastructure.Persistence;
using EDUQuest.Infrastructure.Services;
using EDUQuest.Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace EDUQuest.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            var useSqlite = string.Equals(builder.Configuration["Database:Provider"], "Sqlite",
                                          StringComparison.OrdinalIgnoreCase);

            builder.Services.AddDbContext<EDUQuestDbContext>(options =>
            {
                if (useSqlite)
                {
                    // Only for running the API on a machine without SQL Server (see README).
                    options.UseSqlite(connectionString ?? "Data Source=eduquest.db");
                }
                else
                {
                    options.UseSqlServer(connectionString);
                }
            });

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<EDUQuest.Application.Mappings.MappingProfile>();
            });

            IMapper mapper = mapperConfig.CreateMapper();
            builder.Services.AddSingleton(mapper);

            // The signing key is a secret: it is not stored in appsettings.json.
            // Set it with `dotnet user-secrets set "Jwt:Secret" "..."` or the
            // Jwt__Secret environment variable (see README).
            var secretKey = builder.Configuration["Jwt:Secret"];
            if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Secret is missing or shorter than 32 bytes. Configure it with user-secrets " +
                    "(dotnet user-secrets set \"Jwt:Secret\" \"<at least 32 characters>\") or the " +
                    "Jwt__Secret environment variable. See README.md.");
            }

            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

                        NameClaimType = ClaimTypes.Email,
                        RoleClaimType = ClaimTypes.Role
                    };
                });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
                options.AddPolicy("InstructorOnly", p => p.RequireRole("Instructor"));
                options.AddPolicy("InstructorOrAdmin", p => p.RequireRole("Instructor", "Admin"));
            });

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and your token"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });
            });



            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<CourseAccessService>();

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ICommentService, CommentService>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
            builder.Services.AddScoped<ILessonService, LessonService>();
            builder.Services.AddScoped<IQuizService, QuizService>();
            builder.Services.AddScoped<IRatingService, RatingService>();
            builder.Services.AddScoped<ICourseMaterialService, CourseMaterialService>();
            builder.Services.AddScoped<IUserService, UserService>();

            // One limit for the whole request path: form options and Kestrel use the same number.
            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = UploadStorage.MaxUploadBytes;
            });

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = UploadStorage.MaxUploadBytes;
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy",
                    builder => builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .WithExposedHeaders("Content-Disposition"));
            });


            var app = builder.Build();

            // One place that turns exceptions into status codes; no stack trace ever leaves the API.
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            if (useSqlite)
            {
                // The migrations target SQL Server, so the test database is created from the model.
                using var scope = app.Services.CreateScope();
                scope.ServiceProvider.GetRequiredService<EDUQuestDbContext>().Database.EnsureCreated();
            }

            app.UseCors("MyPolicy");
            app.UseAuthentication();
            app.UseAuthorization();

            // No app.UseStaticFiles(): uploaded files live outside wwwroot and are only
            // reachable through the actions that check who is asking (materials, images).

            app.MapControllers();

            app.Run();
        }
    }
}
