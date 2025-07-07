using EDUQuest.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Infrastructure.Persistence
{
    public class EDUQuestDbContext : DbContext
    {
        public EDUQuestDbContext()
        { }

        public EDUQuestDbContext(DbContextOptions<EDUQuestDbContext> options) : base(options)
        { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
        public DbSet<QuizResult> QuizResults => Set<QuizResult>();
        public DbSet<Rating> Ratings => Set<Rating>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<CourseMaterial> CourseMaterials => Set<CourseMaterial>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<QuizAnswer>()
                        .HasIndex(q => new { q.QuestionId, q.StudentId })
                        .IsUnique(false);


            // 1. Course  ↔ Instructor (User)
            modelBuilder.Entity<Course>()
                        .HasOne(c => c.Instructor)
                        .WithMany(u => u.CoursesTaught)
                        .HasForeignKey(c => c.InstructorId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 2. Enrollment ↔ Student / Course
            modelBuilder.Entity<Enrollment>()
                        .HasOne(e => e.Student)
                        .WithMany()
                        .HasForeignKey(e => e.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Enrollment>()
                        .HasOne(e => e.Course)
                        .WithMany(c => c.Enrollments)
                        .HasForeignKey(e => e.CourseId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 3. Rating ↔ Student / Course
            modelBuilder.Entity<Rating>()
                        .HasOne(r => r.Student)
                        .WithMany()
                        .HasForeignKey(r => r.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                        .HasOne(r => r.Course)
                        .WithMany(c => c.Ratings)
                        .HasForeignKey(r => r.CourseId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 4. Comment ↔ User / Lesson
            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.User)
                        .WithMany()
                        .HasForeignKey(c => c.UserId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.Lesson)
                        .WithMany(l => l.Comments)
                        .HasForeignKey(c => c.LessonId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 5. QuizAnswer ↔ Student
            modelBuilder.Entity<QuizAnswer>()
                        .HasOne(a => a.Student)
                        .WithMany()
                        .HasForeignKey(a => a.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 6. QuizResult ↔ Student
            modelBuilder.Entity<QuizResult>()
                        .HasOne(r => r.Student)
                        .WithMany(u => u.QuizResults)
                        .HasForeignKey(r => r.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            // material 
            modelBuilder.Entity<CourseMaterial>()
                .HasOne(cm => cm.Course)
                .WithMany() // or .WithMany(c => c.CourseMaterials) if you have navigation
                .HasForeignKey(cm => cm.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CourseMaterial>()
                .HasOne(cm => cm.Lesson)
                .WithMany()
                .HasForeignKey(cm => cm.LessonId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
