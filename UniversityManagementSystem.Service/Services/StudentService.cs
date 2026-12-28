using UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class StudentService(IStudentRepository studentRepository, ICurrentUserService currentUserService) : IStudentService
    {
        public async Task<Result<GetStudentDto>> GetStudentAsync(CancellationToken cancellationToken)
        {
            var studentId = currentUserService.MemberId;

            if (studentId is null)
                return Result<GetStudentDto>.Failure("Invalid student ID.", ErrorType.Unauthorized);

            var student = await studentRepository.GetStudentByIdAsync(studentId.Value, tracking: false, cancellationToken);

            if (student is null)
                return Result<GetStudentDto>.Failure("Student not found.", ErrorType.NotFound);

            var studentDto = new GetStudentDto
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

            return Result<GetStudentDto>.Success(studentDto);
        }
    }
}
