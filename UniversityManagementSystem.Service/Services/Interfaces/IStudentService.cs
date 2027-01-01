using UniversityManagementSystem.Model.Entities.Tenant;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface IStudentService
    {
        Task<Result<GetStudentDto>> GetStudentAsync(string id, CancellationToken cancellationToken);
        Task<Result<Student>> AddStudentAsync(AddStudentDto addStudentDto, CancellationToken cancellationToken);
        Task<Result<List<GetStudentsDto>>> GetStudents(CancellationToken cancellationToken);

    }
}
