using UniversityManagementSystem.Model.Entities.Tenant.Identity;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApplicationUser?> ValidateAsync(string code, string password, CancellationToken cancellationToken = default);
    }
}
