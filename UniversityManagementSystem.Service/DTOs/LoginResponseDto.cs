namespace UniversityManagementSystem.Service.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public ICollection<string> Roles { get; set; } = new List<string>();
    }
}
