using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class AuthService(ITenantResolver resolver, IServiceProvider services) : IAuthService
    {
        public async Task<ApplicationUser?> ValidateAsync(string code, string password, CancellationToken cancellationToken = default)
        {
            if (await resolver.ResolveAsync(code, cancellationToken) is null) return null;

            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await users.FindByNameAsync(code.Trim());
            if (user is null || await users.IsLockedOutAsync(user)) return null;

            if (!await users.CheckPasswordAsync(user, password))
            {
                await users.AccessFailedAsync(user);
                return null;
            }

            await users.ResetAccessFailedCountAsync(user);
            return user;
        }
    }
}
