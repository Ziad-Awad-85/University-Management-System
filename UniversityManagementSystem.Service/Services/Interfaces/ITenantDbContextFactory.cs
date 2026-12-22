using UniversityManagementSystem.DataAccess.Contexts;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface ITenantDbContextFactory
    {
        TenantDbContext CreateDbContext();
    }
}