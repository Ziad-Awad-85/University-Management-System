using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class TenantProvider : ITenantProvider
    {
        public College? CurrentCollege { get; private set; }

        public void SetCurrentCollege(College college)
        {
            CurrentCollege = college;
        }
    }
}
