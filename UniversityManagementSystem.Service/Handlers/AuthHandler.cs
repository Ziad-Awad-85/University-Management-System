using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using UniversityManagementSystem.Model.DTOs;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Model.Responses;
using UniversityManagementSystem.Service.Handlers.Interfaces;
using UniversityManagementSystem.Service.Services;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Handlers
{
    public class AuthHandler(
        IAuthService _authService,
        ITenantProvider _tenantProvider,
        JwtTokenService _jwtTokenService,
        IServiceProvider _serviceProvider) : IAuthHandler
    {
        public async Task<ResponseModel<string>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken)
        {
            var user = await _authService.ValidateAsync(loginRequestDto.Code, loginRequestDto.Password, cancellationToken);
            if (user is null)
                return new ResponseModel<string>
                    { IsSuccess = false, Message = "Code or password wrong!" };

            var userManager = _serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roles = await userManager.GetRolesAsync(user);

            var token = _jwtTokenService.Create(user, _tenantProvider.CurrentCollege!.Id, roles);
            return new ResponseModel<string> { IsSuccess = true, Message = "Login Successful", Data = token };
        }
    }
}
