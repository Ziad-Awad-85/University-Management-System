using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class AuthService(
        ITenantResolver resolver,
        ITenantProvider tenantProvider,
        JwtTokenService jwtTokenService,
        IServiceProvider serviceProvider) : IAuthService
    {
        public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await ValidateAsync(loginRequestDto.Code, loginRequestDto.Password, cancellationToken);

            if (user is null)
                return Result<LoginResponseDto>.Failure("Invalid code or password.", ErrorType.Unauthorized);

            cancellationToken.ThrowIfCancellationRequested();

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var roles = await userManager.GetRolesAsync(user);

            var college = tenantProvider.CurrentCollege;

            if (college is null || !college.IsActive)
                return Result<LoginResponseDto>.Failure("College not found or inactive.", ErrorType.Failure);

            var token = jwtTokenService.Create(user, college.Id, roles);

            var loginResponse = new LoginResponseDto
            {
                Token = token,
                Roles = roles
            };

            return Result<LoginResponseDto>.Success(loginResponse);
        }

        private async Task<ApplicationUser?> ValidateAsync(string code, string password, CancellationToken cancellationToken)
        {
            var college = await resolver.ResolveAsync(code, cancellationToken);

            if (college is null)
                return null;

            cancellationToken.ThrowIfCancellationRequested();

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var user = await userManager.FindByNameAsync(code.Trim());

            if (user is null || await userManager.IsLockedOutAsync(user))
                return null;

            cancellationToken.ThrowIfCancellationRequested();

            if (!await userManager.CheckPasswordAsync(user, password))
            {
                await userManager.AccessFailedAsync(user);
                return null;
            }

            await userManager.ResetAccessFailedCountAsync(user);

            return user;
        }
    }
}