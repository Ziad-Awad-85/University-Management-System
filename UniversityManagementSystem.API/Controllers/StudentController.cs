using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.API.Extensions;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentController(IStudentService _studentService) : ControllerBase
    {
        //[Authorize(Roles = "Admin,Student")]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
        {
            var response = await _studentService.GetStudentAsync(id, cancellationToken);
            return this.ToActionResult(response);
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var response = await _studentService.GetStudents(cancellationToken);
            return this.ToActionResult(response);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(AddStudentDto addStudentDto, CancellationToken cancellationToken)
        {
            var result = await _studentService.AddStudentAsync(addStudentDto, cancellationToken);
            return this.ToActionResult(result, StatusCodes.Status201Created);
        }
    }
}
