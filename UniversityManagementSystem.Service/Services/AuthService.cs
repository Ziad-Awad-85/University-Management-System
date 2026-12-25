using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class AuthService(
        ITenantResolver _resolver,
        IServiceProvider _serviceProvider) : IAuthService
    {
        public async Task<ApplicationUser?> ValidateAsync(string code, string password, CancellationToken cancellationToken = default)
        {
            var college = await _resolver.ResolveAsync(code, cancellationToken);
            if (college is null) return null;

            var userManager = _serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByNameAsync(code.Trim());
            if (user is null || await userManager.IsLockedOutAsync(user)) return null;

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
