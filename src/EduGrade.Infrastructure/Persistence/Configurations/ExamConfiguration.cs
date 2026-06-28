using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduGrade.Domain.Entities;

namespace EduGrade.Infrastructure.Persistence.Configurations
{
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.Property(x => x.ExamDate)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(x => x.Score)
                .HasColumnType("numeric(1,0)")
                .IsRequired();

            // Relationships
            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.Exams)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete since we soft delete

            builder.HasOne(x => x.Student)
                .WithMany(x => x.Exams)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
