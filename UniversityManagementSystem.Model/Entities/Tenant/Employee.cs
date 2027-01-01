using System.ComponentModel.DataAnnotations.Schema;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Model.Enums;

namespace UniversityManagementSystem.Model.Entities.Tenant
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string NationalID { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Address { get; set; } = null!;
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }

        // Navigation property for the related ApplicationUser
        public Guid UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [NotMapped]
        public int Age => DateTime.UtcNow.Year - BirthDate.Year;
    }
}
