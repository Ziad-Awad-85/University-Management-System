using Microsoft.AspNetCore.Identity;


namespace UniversityManagementSystem.Model.Entities.Tenant.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
