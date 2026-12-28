namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface ICurrentUserService
    {
        Guid? MemberId { get; }
    }
}
