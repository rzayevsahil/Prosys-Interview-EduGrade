using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduGrade.Domain.Entities;

namespace EduGrade.Infrastructure.Persistence.Configurations
{
    public class ExamSessionConfiguration : IEntityTypeConfiguration<ExamSession>
    {
        public void Configure(EntityTypeBuilder<ExamSession> builder)
        {
            builder.Property(x => x.ExamDate)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(x => x.Title)
                .HasMaxLength(200);

            // Unique constraint: aynı ders için aynı tarihte yalnızca bir sınav oturumu olabilir
            builder.HasIndex(x => new { x.LessonId, x.ExamDate })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.ExamSessions)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
