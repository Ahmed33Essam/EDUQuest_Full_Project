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
            //    Deleting an instructor never deletes their courses; the service refuses that delete instead.
            modelBuilder.Entity<Course>()
                        .HasOne(c => c.Instructor)
                        .WithMany(u => u.CoursesTaught)
                        .HasForeignKey(c => c.InstructorId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 2. Course content belongs to its course, so it goes away with the course.
            modelBuilder.Entity<Lesson>()
                        .HasOne(l => l.Course)
                        .WithMany(c => c.Lessons)
                        .HasForeignKey(l => l.CourseId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Quiz>()
                        .HasOne(q => q.Course)
                        .WithMany(c => c.Quizzes)
                        .HasForeignKey(q => q.CourseId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuizQuestion>()
                        .HasOne(q => q.Quiz)
                        .WithMany(z => z.Questions)
                        .HasForeignKey(q => q.QuizId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuizAnswer>()
                        .HasOne(a => a.Question)
                        .WithMany(q => q.Answers)
                        .HasForeignKey(a => a.QuestionId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuizResult>()
                        .HasOne(r => r.Quiz)
                        .WithMany(z => z.Results)
                        .HasForeignKey(r => r.QuizId)
                        .OnDelete(DeleteBehavior.Cascade);

            // 3. Enrollment ↔ Student / Course
            //    One enrollment per student per course, and it disappears with the course.
            modelBuilder.Entity<Enrollment>()
                        .HasOne(e => e.Student)
                        .WithMany(u => u.Enrollments)
                        .HasForeignKey(e => e.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Enrollment>()
                        .HasOne(e => e.Course)
                        .WithMany(c => c.Enrollments)
                        .HasForeignKey(e => e.CourseId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                        .HasIndex(e => new { e.StudentId, e.CourseId })
                        .IsUnique();

            // 4. Rating ↔ Student / Course
            //    One rating per student per course.
            modelBuilder.Entity<Rating>()
                        .HasOne(r => r.Student)
                        .WithMany(u => u.Ratings)
                        .HasForeignKey(r => r.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                        .HasOne(r => r.Course)
                        .WithMany(c => c.Ratings)
                        .HasForeignKey(r => r.CourseId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Rating>()
                        .HasIndex(r => new { r.StudentId, r.CourseId })
                        .IsUnique();

            // 5. Comment ↔ User / Lesson
            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.User)
                        .WithMany(u => u.Comments)
                        .HasForeignKey(c => c.UserId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.Lesson)
                        .WithMany(l => l.Comments)
                        .HasForeignKey(c => c.LessonId)
                        .OnDelete(DeleteBehavior.Cascade);

            // 6. QuizAnswer ↔ Student, QuizResult ↔ Student
            modelBuilder.Entity<QuizAnswer>()
                        .HasOne(a => a.Student)
                        .WithMany()
                        .HasForeignKey(a => a.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<QuizResult>()
                        .HasOne(r => r.Student)
                        .WithMany(u => u.QuizResults)
                        .HasForeignKey(r => r.StudentId)
                        .OnDelete(DeleteBehavior.NoAction);

            // 7. Materials
            //    Deleted with their course. A lesson that is deleted keeps the files attached
            //    to the course (LessonService clears LessonId first), so nothing is lost.
            modelBuilder.Entity<CourseMaterial>()
                .HasOne(cm => cm.Course)
                .WithMany()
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
