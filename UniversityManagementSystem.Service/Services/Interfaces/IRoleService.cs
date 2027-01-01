using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface IRoleService
    {
        Task<Result<List<ApplicationRole>>> GetAllRolesAsync(CancellationToken cancellationToken);
        Task<Result<ApplicationRole>> AddRoleAsync(AddRoleDto roleDto);
        Task<Result<ApplicationRole>> UpdateRoleAsync(string id, UpdateRoleDto roleDto);
        Task<Result<bool>> DeleteRoleAsync(string roleId);
    }
}
