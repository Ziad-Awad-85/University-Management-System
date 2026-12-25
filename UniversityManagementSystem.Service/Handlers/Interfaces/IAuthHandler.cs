using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Model.DTOs;
using UniversityManagementSystem.Model.Responses;

namespace UniversityManagementSystem.Service.Handlers.Interfaces
{
    public interface IAuthHandler
    {
        Task<ResponseModel<string>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken);
    }
}
