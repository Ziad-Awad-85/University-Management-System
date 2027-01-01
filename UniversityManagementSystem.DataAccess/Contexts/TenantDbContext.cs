using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Model.Entities.Tenant;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;

namespace UniversityManagementSystem.DataAccess.Contexts
{
    public class TenantDbContext(DbContextOptions<TenantDbContext> options)
        : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TenantDbContext).Assembly);
        }
    }
}
