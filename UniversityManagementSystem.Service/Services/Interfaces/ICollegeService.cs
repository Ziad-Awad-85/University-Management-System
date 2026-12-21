using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface ICollegeService
    {
        Task<College?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    }
}
