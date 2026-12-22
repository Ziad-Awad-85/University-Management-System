using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.DataAccess.Repositories.Central.Interfaces
{
    public interface ICollegeRepository
    {
        Task<College?> GetByCodeAsNoTrackingAsync(string code, CancellationToken cancellationToken = default);
        Task<College?> GetByIdAsNoTrackingAsync(Guid collegeId, CancellationToken cancellationToken = default);
    }
}
