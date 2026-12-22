using Microsoft.Extensions.Configuration;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class TenantConnectionResolver(ITenantProvider _tenantProvider, IConfiguration _configuration) : ITenantConnectionResolver
    {
        public string? GetConnectionString()
        {
            var college = _tenantProvider.CurrentCollege;

            if (college is null || !college.IsActive)
                return null;

            return _configuration.GetConnectionString(
                college.ConnectionStringKey);
        }
    }
}
