using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using UniversityManagementSystem.DataAccess.Contexts;

namespace UniversityManagementSystem.DataAccess.Factories
{
    public class TenantDbContextDesignTimeFactory
    : IDesignTimeDbContextFactory<TenantDbContext>
    {
        // EF Core Tools are what call this method during the execution of migration
        public TenantDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration
                .GetConnectionString("ScienceDB");

            var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new TenantDbContext(optionsBuilder.Options);
        }
    }
}
