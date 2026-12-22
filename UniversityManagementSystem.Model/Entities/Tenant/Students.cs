using UniversityManagementSystem.Model.Entities.Tenant.Identity;

namespace UniversityManagementSystem.Model.Entities.Tenant
{
    public class Student
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public string FullName { get; set; } = string.Empty;

        public string StudentCode { get; set; } = string.Empty;
    }
}
