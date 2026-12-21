using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.DataAccess.Contexts
{
    public class CentralDbContext(DbContextOptions<CentralDbContext> options) : DbContext(options)
    {
        public DbSet<College> Colleges => Set<College>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<College>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Code)
                    .IsRequired()
                    .HasMaxLength(6);

                entity.HasIndex(c => c.Code)
                    .IsUnique();

                entity.Property(c => c.ConnectionStringKey)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.IsActive)
                    .IsRequired();

                entity.Property(c => c.CreatedAt)
                    .IsRequired();
            });
        }

    }
}
