using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class CollegeService(CentralDbContext _centralDbContext) : ICollegeService
    {

        public async Task<College?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            code = code.Trim().ToUpperInvariant();

            return await _centralDbContext.Colleges
                .AsNoTracking()
                .FirstOrDefaultAsync(C => C.Code == code, cancellationToken);
        }
    }
}
