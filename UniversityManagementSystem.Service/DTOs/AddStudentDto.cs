using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using UniversityManagementSystem.Model.Enums;

namespace UniversityManagementSystem.Service.DTOs
{
    public class AddStudentDto
    {
        [Required] public required string FullName { get; set; }
        [Required] public required Gender Gender { get; set; }
        [Required] public required DateTime BirthDate { get; set; }
        [Required] public required string NationalID { get; set; }
        [Required] public required string Nationality { get; set; }
        [Required] public required string PhoneNumber { get; set; }
        [Required] public required string Address { get; set; }
        [Required] public required string StudentCode { get; set; }
        [Required] public required string Religion { get; set; }
        [Required] [EmailAddress] public required string Email { get; set; }
        [Required] public required string GuardianName { get; set; }
        [Required] public required string GuardianPhone { get; set; }
        [Required] public required string Password { get; set; }
    }
}
