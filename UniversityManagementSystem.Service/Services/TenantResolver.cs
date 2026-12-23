using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class TenantResolver(ITenantProvider _tenantProvider, ICollegeService _collegeService) : ITenantResolver
    {
        public async Task<College?> ResolveAsync(string studentCode, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(studentCode))
                return null;
            var parts = studentCode.Split('-', StringSplitOptions.TrimEntries);

            if (parts.Length != 3 ||
                string.IsNullOrWhiteSpace(parts[0]) ||
                string.IsNullOrWhiteSpace(parts[1]) ||
                !parts[1].All(char.IsDigit) ||
                string.IsNullOrWhiteSpace(parts[2]) ||
                !parts[2].All(char.IsDigit)
                )
            {
                return null;
            }

            var college = await _collegeService.GetByCodeAsync(parts[0], cancellationToken);

            if (college is null || !college.IsActive)
                return null;

            _tenantProvider.SetCurrentCollege(college);

            return college;
        }
    }
}
