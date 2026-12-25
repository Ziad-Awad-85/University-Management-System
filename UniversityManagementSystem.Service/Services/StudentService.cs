using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces;
using UniversityManagementSystem.Model.DTOs;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class StudentService(IStudentRepository _studentRepository) : IStudentService
    {
        public async Task<GetStudentDto?> GetStudentByIdAsync(Guid studentId, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetStudentByIdAsync(studentId, tracking: false, cancellationToken);
            if (student == null)
            {
                return null; 
            }

            return new GetStudentDto
            {
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Age = student.Age,
                Email = student.Email,
                Gender = student.Gender.ToString(),
                NationalID = student.NationalID,
                Nationality = student.Nationality,
                Religion = student.Religion
            };
        }
    }
}
