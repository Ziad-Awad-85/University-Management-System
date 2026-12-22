using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface ITenantProvider
    {
        College? CurrentCollege { get; }
        void SetCurrentCollege(College college);
    }
}
