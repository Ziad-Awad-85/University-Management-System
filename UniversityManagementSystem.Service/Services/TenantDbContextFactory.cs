using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class TenantDbContextFactory(ITenantConnectionResolver _connectionResolver) : ITenantDbContextFactory
    {
        public TenantDbContext CreateDbContext()
        {
            var connectionString = _connectionResolver.GetConnectionString();

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Tenant connection string was not found.");

            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new TenantDbContext(options);
        }
    }
}