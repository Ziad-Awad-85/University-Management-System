using Microsoft.AspNetCore.Identity;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class RoleService(RoleManager<ApplicationRole> _roleManager) : IRoleService
    {

        public async Task<Result<List<ApplicationRole>>> GetAllRolesAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var roles = _roleManager.Roles.ToList();

            return Result<List<ApplicationRole>>.Success(roles);
        }

        public async Task<Result<ApplicationRole>> AddRoleAsync(AddRoleDto roleDto)
        {
            if (string.IsNullOrWhiteSpace(roleDto.RoleName))
                return Result<ApplicationRole>.Failure("Role name is required.", ErrorType.Validation);

            var roleName = roleDto.RoleName.Trim();
            var description = roleDto.Description?.Trim();

            var existingRole = await _roleManager.FindByNameAsync(roleName);

            if (existingRole is not null)
                return Result<ApplicationRole>.Failure("Role already exists.", ErrorType.Conflict);

            var role = new ApplicationRole
            {
                Name = roleName,
                Description = description
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<ApplicationRole>.Failure(errors, ErrorType.Validation);
            }

            return Result<ApplicationRole>.Success(role);
        }

        public async Task<Result<ApplicationRole>> UpdateRoleAsync(string id, UpdateRoleDto roleDto)
        {
            if (!Guid.TryParse(id, out var roleGuid))
                return Result<ApplicationRole>.Failure("Invalid role ID.", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(roleDto.RoleName))
                return Result<ApplicationRole>.Failure("Role name is required.", ErrorType.Validation);

            var newRoleName = roleDto.RoleName.Trim();
            var description = roleDto.Description?.Trim();

            var role = await _roleManager.FindByIdAsync(id);

            if (role is null)
                return Result<ApplicationRole>.Failure("Role not found.", ErrorType.NotFound);

            var existingRole = await _roleManager.FindByNameAsync(newRoleName);

            if (existingRole is not null && existingRole.Id != role.Id)
                return Result<ApplicationRole>.Failure("Role name already exists.", ErrorType.Conflict);

            role.Name = newRoleName;
            role.Description = description;

            var result = await _roleManager.UpdateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<ApplicationRole>.Failure(errors, ErrorType.Validation);
            }

            return Result<ApplicationRole>.Success(role);
        }

        public async Task<Result<bool>> DeleteRoleAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);

            if (role is null)
                return Result<bool>.Failure("Role not found.", ErrorType.NotFound);

            var result = await _roleManager.DeleteAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<bool>.Failure(errors, ErrorType.Failure);
            }

            return Result<bool>.Success(true);
        }
    }
}
