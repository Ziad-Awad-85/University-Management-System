using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces;
using UniversityManagementSystem.Model.Entities.Tenant;

namespace UniversityManagementSystem.DataAccess.Repositories.Tenant
{
    public class StudentRepository(TenantDbContext _tenantDbContext) : IStudentRepository
    {
        public async Task<Student?> GetStudentByIdAsync(Guid studentId, bool tracking = false, CancellationToken cancellationToken = default)
        {
            return tracking? 
                await _tenantDbContext.Students.FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken) 
                : await _tenantDbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        }
    }
}
