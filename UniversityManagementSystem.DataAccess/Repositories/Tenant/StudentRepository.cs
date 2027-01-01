using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces;
using UniversityManagementSystem.Model.Entities.Tenant;

namespace UniversityManagementSystem.DataAccess.Repositories.Tenant
{
    public class StudentRepository(TenantDbContext _tenantDbContext) : IStudentRepository
    {
        public Task<bool> AddStudentAsync(Student student, CancellationToken cancellationToken)
        {
            _tenantDbContext.Students.Add(student);
            return _tenantDbContext.SaveChangesAsync(cancellationToken).ContinueWith(t => t.Result > 0);
        }

        public async Task<Student?> GetStudentByCodeAsync(string studentCode, CancellationToken cancellationToken, bool tracking = false)
        {
            return tracking ?
                await _tenantDbContext.Students.FirstOrDefaultAsync(s => s.StudentCode == studentCode, cancellationToken)
                : await _tenantDbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentCode == studentCode, cancellationToken);
        }

        public async Task<Student?> GetStudentByIdAsync(Guid studentId, CancellationToken cancellationToken, bool tracking = false)
        {
            return tracking ?
                await _tenantDbContext.Students.FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken)
                : await _tenantDbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        }

        public async Task<List<Student>?> GetAllStudentsAsync(CancellationToken cancellationToken)
        {
            return await _tenantDbContext.Students.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
