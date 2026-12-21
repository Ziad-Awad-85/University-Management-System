namespace UniversityManagementSystem.Model.Entities.Central
{
    public class College
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = null!;

        public string Code { get; set; } = null!;

        public string ConnectionStringKey { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
