using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduGrade.Domain.Entities;

namespace EduGrade.Infrastructure.Persistence.Configurations
{
    public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.Property(x => x.Score)
                .HasColumnType("numeric(1,0)")
                .IsRequired(false);

            // Aynı sınav oturumunda bir öğrenci yalnızca bir kayıt alabilir
            builder.HasIndex(x => new { x.ExamSessionId, x.StudentId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasOne(x => x.ExamSession)
                .WithMany(x => x.Results)
                .HasForeignKey(x => x.ExamSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                .WithMany(x => x.ExamResults)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
