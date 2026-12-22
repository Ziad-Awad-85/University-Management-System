using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.DataAccess.Repositories.Central.Interfaces;
using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.DataAccess.Repositories.Central
{
    public class CollegeRepository(CentralDbContext _centralDbContext) : ICollegeRepository
    {
        public async Task<College?> GetByCodeAsNoTrackingAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _centralDbContext.Colleges
                .AsNoTracking()
                .FirstOrDefaultAsync(C => C.Code == code, cancellationToken);
        }

        public async Task<College?> GetByIdAsNoTrackingAsync(Guid collegeId, CancellationToken cancellationToken = default)
        {
            return await _centralDbContext.Colleges
                .AsNoTracking()
                .FirstOrDefaultAsync(C => C.Id == collegeId, cancellationToken);
        }
    }
}
