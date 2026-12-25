using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using UniversityManagementSystem.Model.DTOs;
using UniversityManagementSystem.Model.Responses;
using UniversityManagementSystem.Service.Constants;
using UniversityManagementSystem.Service.Handlers.Interfaces;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Handlers
{
    public class StudentHandler(
        IStudentService _studentService,
        IHttpContextAccessor _httpContextAccessor) : IStudentHandler
    {
        public async Task<ResponseModel<GetStudentDto?>> GetStudentAsync(CancellationToken cancellationToken)
        {
            var studentId = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == StaticNames.MemberId)?.Value;
            if (string.IsNullOrEmpty(studentId) || !Guid.TryParse(studentId, out var studentGuid))
            {
                return new ResponseModel<GetStudentDto?>
                {
                    IsSuccess = false,
                    Message = "Invalid student ID.",
                };
            }
            var studentDto = await _studentService.GetStudentByIdAsync(studentGuid, cancellationToken);
            if (studentDto is null)
            {
                return new ResponseModel<GetStudentDto?>
                {
                    IsSuccess = false,
                    Message = "Student not found.",
                };
            }
            return new ResponseModel<GetStudentDto?>
            {
                IsSuccess = true,
                Message = "Student found.",
                Data = studentDto
            };
        }
    }
}
