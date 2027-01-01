using Microsoft.AspNetCore.Identity;
using UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces;
using UniversityManagementSystem.Model.Entities.Tenant;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Results;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.Service.Services
{
    public class StudentService(UserManager<ApplicationUser> _userManager, IStudentRepository _studentRepository) : IStudentService
    {
        public async Task<Result<Student>> AddStudentAsync(AddStudentDto addStudentDto, CancellationToken cancellationToken)
        {
            var parts = addStudentDto.StudentCode.Split('-');
            if (parts.Length != 3 ||
                string.IsNullOrWhiteSpace(parts[0]) ||
                string.IsNullOrWhiteSpace(parts[1]) ||
                !parts[1].All(char.IsDigit) ||
                string.IsNullOrWhiteSpace(parts[2]) ||
                !parts[2].All(char.IsDigit)
                )
                return Result<Student>.Failure("Invalid student code format.", ErrorType.Validation);

            var user = await _userManager.FindByNameAsync(addStudentDto.StudentCode);
            var student = await _studentRepository.GetStudentByCodeAsync(addStudentDto.StudentCode, cancellationToken, tracking: false);
            if (user is not null || student is not null)
                return Result<Student>.Failure("Student already exists.", ErrorType.Conflict);
            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = addStudentDto.StudentCode,
                Email = addStudentDto.Email,
                PhoneNumber = addStudentDto.PhoneNumber,
            };
            var result = await _userManager.CreateAsync(newUser, addStudentDto.Password);
            if (!result.Succeeded)
                return Result<Student>.Failure("Failed to create student.", ErrorType.Failure);

            result = await _userManager.AddToRoleAsync(newUser, "Student");
            if (!result.Succeeded)
            {
                await _userManager.DeleteAsync(newUser);
                return Result<Student>.Failure("Failed to add student to role.", ErrorType.Failure);
            }

            var newStudent = new Student
            {
                Id = Guid.NewGuid(),
                UserId = newUser.Id,
                StudentCode = newUser.NormalizedUserName!,
                Gender = addStudentDto.Gender,
                BirthDate = addStudentDto.BirthDate,
                PhoneNumber = addStudentDto.PhoneNumber,
                Address = addStudentDto.Address,
                FullName = addStudentDto.FullName,
                Email = addStudentDto.Email,
                NationalID = addStudentDto.NationalID,
                Nationality = addStudentDto.Nationality,
                Religion = addStudentDto.Religion,
                GuardianName = addStudentDto.GuardianName,
                GuardianPhone = addStudentDto.GuardianPhone,
            };
            await _studentRepository.AddStudentAsync(newStudent, cancellationToken);

            return Result<Student>.Success(newStudent);
        }

        public async Task<Result<GetStudentDto>> GetStudentAsync(string id, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(id, out var studentId))
                return Result<GetStudentDto>.Failure("Invalid student ID.", ErrorType.Unauthorized);

            var student = await _studentRepository.GetStudentByIdAsync(studentId, cancellationToken, tracking: false);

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

        public async Task<Result<List<GetStudentsDto>>> GetStudents(CancellationToken cancellationToken)
        {
            var students = await _studentRepository.GetAllStudentsAsync(cancellationToken);
            if (students is null || !students.Any())
                return Result<List<GetStudentsDto>>.Failure("No students found.", ErrorType.NotFound);

            var studentsDtos = students.Select(student => new GetStudentsDto
            {
                Id = student.Id.ToString(),
                FullName = student.FullName
            }).ToList();

            return Result<List<GetStudentsDto>>.Success(studentsDtos);
        }
    }
}
