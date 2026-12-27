using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Model.DTOs;
using UniversityManagementSystem.Model.Responses;

namespace UniversityManagementSystem.Service.Handlers.Interfaces
{
    public interface IStudentHandler
    {
        Task<ResponseModel<GetStudentDto?>> GetStudentAsync(CancellationToken cancellationToken);
    }
}
