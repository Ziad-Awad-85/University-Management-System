using UniversityManagementSystem.Model.Entities.Tenant;

namespace UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces
{
    public interface IStudentRepository
    {
        Task<Student?> GetStudentByIdAsync(Guid studentId, CancellationToken cancellationToken, bool tracking);
        Task<Student?> GetStudentByCodeAsync(string studentCode, CancellationToken cancellationToken, bool tracking);
        Task<List<Student>?> GetAllStudentsAsync(CancellationToken cancellationToken);
        Task<bool> AddStudentAsync(Student student, CancellationToken cancellationToken);
    }
}
