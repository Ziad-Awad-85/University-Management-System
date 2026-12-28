using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface IStudentService
    {
        Task<Result<GetStudentDto>> GetStudentAsync(CancellationToken cancellationToken);
    }
}
