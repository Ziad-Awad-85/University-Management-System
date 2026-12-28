using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Service.DTOs
{
    public class LoginRequestDto
    {
        [Required]
        public required string Code { get; set; }
        [Required]
        public required string Password { get; set; }

    }
}
