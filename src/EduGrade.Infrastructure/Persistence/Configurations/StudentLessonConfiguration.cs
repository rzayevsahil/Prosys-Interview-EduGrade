using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduGrade.Domain.Entities;

namespace EduGrade.Infrastructure.Persistence.Configurations
{
    public class StudentLessonConfiguration : IEntityTypeConfiguration<StudentLesson>
    {
        public void Configure(EntityTypeBuilder<StudentLesson> builder)
        {
            builder.HasIndex(x => new { x.StudentId, x.LessonId })
                .IsUnique();

            builder.HasOne(x => x.Student)
                .WithMany(x => x.StudentLessons)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade deletes for soft deletes

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.StudentLessons)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
