using System.ComponentModel.DataAnnotations.Schema;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Model.Enums;

namespace UniversityManagementSystem.Model.Entities.Tenant
{
    public class Student
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string NationalID { get; set; } = null!;
        public string Nationality { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string StudentCode { get; set; } = string.Empty;
        public string Religion { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string GuardianName { get; set; } = null!;
        public string GuardianPhone { get; set; } = null!;

        // Navigation property for the related ApplicationUser
        public Guid UserId { get; set; }
        public ApplicationUser? User { get; set; }


        [NotMapped]
        public int Age => DateTime.UtcNow.Year - BirthDate.Year;
    }
}