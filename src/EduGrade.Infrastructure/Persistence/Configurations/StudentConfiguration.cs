using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduGrade.Domain.Entities;

namespace EduGrade.Infrastructure.Persistence.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(x => x.Number)
                .HasColumnType("numeric(5,0)")
                .IsRequired();

            builder.HasOne(x => x.ApplicationUser)
                .WithOne(x => x.Student)
                .HasForeignKey<Student>(x => x.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        }
    }
}