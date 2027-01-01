using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken);
    }
}
