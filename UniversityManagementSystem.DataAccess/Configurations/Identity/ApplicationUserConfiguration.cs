using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagementSystem.Model.Entities.Tenant;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;

namespace UniversityManagementSystem.DataAccess.Configurations.Identity
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasOne<Student>()
                .WithOne()
                .HasForeignKey<ApplicationUser>(u => u.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(u => u.MemberId)
                .IsRequired();
        }
    }
}
