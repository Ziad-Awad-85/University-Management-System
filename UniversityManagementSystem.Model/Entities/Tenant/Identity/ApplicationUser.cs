using Microsoft.AspNetCore.Identity;


namespace UniversityManagementSystem.Model.Entities.Tenant.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public Guid MemberId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
