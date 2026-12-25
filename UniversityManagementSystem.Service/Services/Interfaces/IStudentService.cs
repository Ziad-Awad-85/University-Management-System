using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Model.DTOs;

namespace UniversityManagementSystem.Service.Services.Interfaces
{
    public interface IStudentService
    {
        Task<GetStudentDto?> GetStudentByIdAsync(Guid studentId, CancellationToken cancellationToken);
    }
}
