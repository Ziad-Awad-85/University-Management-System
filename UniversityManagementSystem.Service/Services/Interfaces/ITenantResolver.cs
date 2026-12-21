using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface ITenantResolver
    {
        Task<College?> ResolveAsync(string studentCode, CancellationToken cancellationToken = default);
    }
}
