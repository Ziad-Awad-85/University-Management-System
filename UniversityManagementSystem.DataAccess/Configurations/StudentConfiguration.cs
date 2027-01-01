using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagementSystem.Model.Entities.Tenant;

namespace UniversityManagementSystem.DataAccess.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.Gender)
                .IsRequired();

            builder.Property(s => s.BirthDate)
                .IsRequired();

            builder.Property(s => s.NationalID)
                .IsRequired()
                .HasMaxLength(14);

            builder.Property(s => s.Nationality)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(s => s.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(s => s.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.StudentCode)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(s => s.StudentCode)
                .IsUnique();

            builder.Property(s => s.Religion)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.GuardianName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.GuardianPhone)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Student>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
