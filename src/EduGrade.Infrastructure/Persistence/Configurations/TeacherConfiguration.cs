using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduGrade.Domain.Entities;

namespace EduGrade.Infrastructure.Persistence.Configurations
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            // Teacher → ApplicationUser (one-to-one, nullable)
            builder.HasOne(x => x.ApplicationUser)
                .WithOne(x => x.Teacher)
                .HasForeignKey<Teacher>(x => x.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        }
    }
}