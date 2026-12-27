using UniversityManagementSystem.DataAccess.Repositories.Central.Interfaces;
using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class CollegeService(ICollegeRepository _collegeRepository) : ICollegeService
    {

        public async Task<College?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            code = code.Trim().ToUpperInvariant();

            return await _collegeRepository.GetByCodeAsNoTrackingAsync(code, cancellationToken);
        }
        public Task<College?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => _collegeRepository.GetByIdAsNoTrackingAsync(id, cancellationToken);
    }
}
