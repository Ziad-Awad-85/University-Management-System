using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Model.Entities.Tenant;

namespace UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces
{
    public interface IStudentRepository
    {
        Task<Student?> GetStudentByIdAsync(Guid studentId, bool tracking, CancellationToken cancellationToken);
    }
}
